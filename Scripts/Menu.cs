using Godot;
using System;
using System.ComponentModel;

public partial class Menu : Node2D
{
	[Export] public Label label;

    public override void _Ready()
    {
        base._Ready();

		label.Text = "BIG GODOT GAMING"; //change text from c#
    }

	public void _on_flappy_button_button_up()
	{
		SceneManager.instance.ChangeScene(sceneNames.Flappy);
	}

	public void _on_snake_button_button_up()
	{
		SceneManager.instance.ChangeScene(sceneNames.Snake);
	}

}
