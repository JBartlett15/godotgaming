using Godot;
using System;

public partial class PipeSpawner : Node2D
{
	[Export]
	PackedScene pipesScene;

	[Export]
	float height;

	[Export]
	Timer timer;

    public override void _Ready()
    {
        base._Ready();

		SpawnPipe();

		if(timer != null)
		{
			timer.Timeout += SpawnPipe; //add spawnpipe, to the timer's timeout (whenever the time runs out, call SpawnPipe)
		}
		else
		{
			GD.Print("timer = null in PipeSpawner.cs");
		}

		//Timer timer = GetNode<Timer>("SpawnerTimer"); //find component in the child of the pipespawner with the name SpawnerTimer of type Timer
		//if a node 2D was a child of the pipe spawner, and the timer a child of that:
		//Timer timer = GetNode<Timer>("Node2D/SpawnerTimer");

		//With the scene open in the GD tools on left, I can drag in the timer to get GetNode<Timer>("SpawnerTimer")
    }

	private void SpawnPipe()
	{
		//GD.Print("spawning pipe");

		//Node2D node = scene.Instantiate<Pipes>(); //variable node, is an instantiated scene of type Pipes. we do this so we can access pipes script
		Node2D node = pipesScene.Instantiate<Node2D>(); //Doing this way because we don't need the Pipes script, this is more efficient

		//GetTree().CurrentScene.AddChild(node); //Get the very top scene and then actually add the node as a child of that

		GetTree().CurrentScene.CallDeferred("add_child", node); // Call Deferred means only do this when the engine is idle/set up or 'only do this when we can'

		node.Position = Position; //Put our spawned pipe at this position

		float offset = (float)GD.RandRange(-height, height); //like unity random range but outputs doubles


		node.Position += new Vector2(0,offset); //move it up or down according to our random offset
	}
}
