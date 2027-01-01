using Godot;
using System;
using System.ComponentModel;
using System.Linq;

public partial class SnakeManager : Node2D
{

	int score;
	bool gameStarted;

	int cells = 20;
	int cellSize = 30;

	[Export] PackedScene snakeScene;
	[Export] Node2D food;
	[Export] Label scoreLabel;
	[Export] Timer moveTimer;

	Godot.Collections.Array snake;
	Godot.Collections.Array snakeData;
	Godot.Collections.Array oldData;

	[Export]Vector2 startPos = new Vector2(0,0);
	Vector2 up = new Vector2(0,-1);
	Vector2 down = new Vector2(0,1);
	Vector2 left = new Vector2(-1,0);
	Vector2 right = new Vector2(1,0);
	Vector2 moveDirection;

	Vector2 headLocation;
	bool canMove;

	Vector2 foodPos;
	bool regenFood = true;


    public override void _Ready()
    {
        base._Ready();
		NewGame();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);
		if (Input.IsActionJustPressed("Esc"))
		{
			SceneManager.instance.ChangeScene(sceneNames.Menu);
		}
		
		MoveSnake();
    }


	void NewGame()
	{
		score = 0;
		scoreLabel.Text = "Score\n" + score;
		moveDirection = up;
		canMove = true;

		snakeData = new(); //i need to actually create the arrays, otherwise i'll get a nullreferenceexception
		snake = new();
		oldData = new();


		MoveFood();
		GenerateSnake();
	}

	void GenerateSnake()
	{
		snakeData.Clear();
		snake.Clear();
		oldData.Clear();

		//Create tail segments vertically down
		for (int i = 0; i < 3; i++)
		{
			AddSegment(startPos + new Vector2(0,i));
			GD.Print("Adding segment " + i);
		}
	}

	void AddSegment(Vector2 pos)
	{
		snakeData.Add(pos);

		Node2D snakeSegment = snakeScene.Instantiate<Node2D>();

		GetTree().CurrentScene.CallDeferred("add_child", snakeSegment);

		snakeSegment.Position = pos * cellSize;
		snake.Add(snakeSegment);
	}

	void MoveSnake()
	{
		if(canMove)
		{
			if(Input.IsActionJustPressed("Down") && moveDirection != up) 
			{
				GD.Print("Move down");
				moveDirection = down;
				canMove = false;
				if(!gameStarted) StartGame();
			}
			else if(Input.IsActionJustPressed("Up") && moveDirection != down) 
			{
				GD.Print("Move up");
				moveDirection = up;
				canMove = false;
				if(!gameStarted) StartGame();
			}
			else if(Input.IsActionJustPressed("Left") && moveDirection != right) 
			{
				GD.Print("Move left");
				moveDirection = left;
				canMove = false;
				if(!gameStarted) StartGame();
			}
			else if(Input.IsActionJustPressed("Right") && moveDirection != left) 
			{
				GD.Print("Move right");
				moveDirection = right;
				canMove = false;
				if(!gameStarted) StartGame();
			}
		}
	}

	void StartGame()
	{
		GD.Print("Start Game");
		gameStarted = true;
		moveTimer.Start();
	}

	void _on_move_timer_timeout()
	{
		//GD.Print("Move");
		canMove = true;
		
		oldData = [] + snakeData;

		
		//GD.Print("1 " + snakeData, oldData);
		snakeData[0] = (Vector2)snakeData[0] + moveDirection;
		//GD.Print("2 " + snakeData, oldData);

		
		for (int i = 0; i < snakeData.Count; i++)
		{
			
			if(i > 0) snakeData[i] = oldData[i-1];
			Node2D snakeSegment = (Node2D)snake[i];
			snakeSegment.Position = (Vector2)snakeData[i] * cellSize;

			//GD.Print(i + ": " + snakeSegment.Position);
			//GD.Print(i + ": " + (Vector2)snakeData[i]);
		}
		//GD.Print(snakeData);
		headLocation = (Vector2)snakeData[0];

		CheckOutOfBounds();
		CheckSelfEaten();
		CheckFoodEaten();

	}

	void MoveFood()
	{
		while(regenFood)
		{
			regenFood = false;
			foodPos = new Vector2(GD.RandRange(-cells/2, (cells/2)-1), GD.RandRange(-cells/2, (cells/2)-1));
			for (int i = 0; i < snakeData.Count; i++)
			{
				if(foodPos == (Vector2)snakeData[i])
				{
					regenFood = true;
				}
			}
		}
		food.Position = foodPos * cellSize;
		regenFood = true;
	}

	void CheckOutOfBounds()
	{
		if(headLocation.X < -cells / 2 || headLocation.X >= cells / 2 || headLocation.Y < -cells / 2 || headLocation.Y >= cells / 2)
		{
			GameOver();
		}
	}

	void CheckSelfEaten()
	{
		for (int i = 1; i < snakeData.Count; i++)
		{
			if(headLocation == (Vector2)snakeData[i])
			{
				GameOver();
			}
		}
	}

	void CheckFoodEaten()
	{
		if(headLocation == foodPos)
		{
			MoveFood();
			score++;
			scoreLabel.Text = "Score\n" + score;

			AddSegment((Vector2)oldData[oldData.Count - 1]);			
		}
	}

	void GameOver()
	{
		GD.Print("Game over");
		GetTree().ReloadCurrentScene();
	}

	//https://www.youtube.com/watch?v=DlRP-UBR-2A 5:50
}
