using Godot;
using System;

public partial class Label : Godot.Label
{
	private PackedScene mainScene;

	float maxTime = 30;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		mainScene = ResourceLoader.Load<PackedScene>("res://MainMenu.tscn"); //Have to manually load otherwise
																			//Godot thinks its a cyclically load
		GD.Print(mainScene);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		maxTime -= (float)delta;
		Text = String.Format("Survive for {0} seconds", Mathf.RoundToInt(maxTime));
		if (maxTime < 0) {
			var scene = mainScene.Instantiate();
			GetNode("../..").QueueFree();
			GetTree().Root.AddChild(scene);
		}
	}
}
