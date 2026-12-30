using Godot;
using System;
using System.Collections.Generic;

public enum sceneNames
{
	Menu = 10,
	Flappy = 20,
	Snake = 30
}

public partial class SceneManager : Node
{
	public static SceneManager instance;

	//Dictionary saves which scene name corresponds to which actual scene in the files, and a pretty name for it. Store three fields in one dictionary
	public Dictionary<sceneNames, SceneData> sceneDictionary = new Dictionary<sceneNames, SceneData>()
	{
		{sceneNames.Menu, new SceneData("res://Scenes/Menu.tscn", "Main Menu")},
		{sceneNames.Flappy, new SceneData("res://Scenes/Flappy/Flappy.tscn", "Flappy Bird")},
		{sceneNames.Snake, new SceneData("res://Scenes/Snake/Snake.tscn", "Snake")},
	};

    public override void _Ready()
    {
        instance = this; // make var instance equal to this gameobject, because otherwise we couldn't call ChangeScene()
    }

	public void ChangeScene(sceneNames sceneName)
	{
		GD.Print("Loading Scene: " + sceneDictionary[sceneName].niceName);

		string path = sceneDictionary[sceneName].path;
		GetTree().ChangeSceneToFile(path);
	}

}
