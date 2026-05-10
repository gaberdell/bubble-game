using Godot;
using System;

public partial class MainMenuButton : Button
{
	private PackedScene playScene;


	void LoadIntoScene() {
		playScene = ResourceLoader.Load<PackedScene>("res://my_based_scene.tscn");
		var scene = playScene.Instantiate();
		GetNode("..").QueueFree();
		GetTree().Root.AddChild(scene);
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Pressed += LoadIntoScene;
	}
}
