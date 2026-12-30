using Godot;
using System;

public partial class FlappyPlayer : RigidBody2D
{
	[Export]
	float jumpForce = 100;

	[Export] Label scoreLabel;

	int score;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready(); // calls the Ready that Rigidbody2D already has, rather than our override
		score = 0;
		scoreLabel.Text = "SCORE: " + score;
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		base._Process(delta);
		
		if(Input.IsActionJustPressed("Jump"))
		{
			Vector2 force = new Vector2(0,-jumpForce);
			
			ApplyImpulse(force);
		}
		else if (Input.IsActionJustPressed("Esc"))
		{
			SceneManager.instance.ChangeScene(sceneNames.Menu);
		}
	}

	public void Scored()
	{		
		score++;
		GD.Print("Player: scored " + score);
		scoreLabel.Text = "SCORE: " + score;
	}
}
