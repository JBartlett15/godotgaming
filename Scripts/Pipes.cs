using Godot;
using System;

public partial class Pipes : Node2D
{
	[Export]
	float moveSpeed = 100;


	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		base._Process(delta);

		//our position is equal to our position minus a certain amount on the x every second
		Position -= new Vector2(moveSpeed * (float)delta, 0); //delta is a double, it needs to be converted to a float so it can be multiplied by our float and also be used in a Vector2

		if(Position.X < -500)
		{
			QueueFree(); //Tell the engine this node is ready to be deleted; (won't happen immediately but will be soon)
		}

	}
}
