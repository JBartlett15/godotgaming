using Godot;
using System;
using System.ComponentModel;
using System.Linq;

public partial class SnakeManager : Node2D
{

	int score;
	bool gameStarted;

	//[Export]int cells = 20;
	[Export]int cellSize = 50;

	[Export] PackedScene snakeScene;
	[Export] Label scoreLabel;

	Godot.Collections.Array snake;
	Godot.Collections.Array snakeData;
	//Godot.Collections.Array oldData;

	[Export]Vector2 startPos = new Vector2(0,0);
	Vector2 up = new Vector2(0,1);
	Vector2 down = new Vector2(0,-1);
	Vector2 left = new Vector2(-1,0);
	Vector2 right = new Vector2(1,0);
	Vector2 moveDirection;
	bool canMove;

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
    }


	void NewGame()
	{
		score = 0;
		scoreLabel.Text = "Score\n" + score;
		moveDirection = up;
		canMove = true;

		snakeData = new(); //i need to actually create the arrays, otherwise i'll get a nullreferenceexception
		snake = new();

		GenerateSnake();
	}

	void GenerateSnake()
	{
		snakeData.Clear();
		snake.Clear();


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

	//https://www.youtube.com/watch?v=DlRP-UBR-2A 4:22
}
