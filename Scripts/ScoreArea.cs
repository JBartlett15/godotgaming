using Godot;
using System;

public partial class ScoreArea : Area2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
		
		BodyEntered += HandlePlayerOverlap;

	}
	
	private void HandlePlayerOverlap(Node2D body)
	{
		if(body is FlappyPlayer player) //Unreal's cast to player bp
		{
			GD.Print("Score area: score!!");
			player.Scored();
		}
	}
}
