using Godot;
using System;

public partial class SpeedPad : Area2D
{
	[Export]
	private float speedValue = 500f; 


	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		BodyEntered += newAreaEntered;
	}

	private void newAreaEntered(Node2D area) {
		if (area.IsClass("CharacterBody2D")) {
			BubblePlayer bubblePlayer = (BubblePlayer)area;
			bubblePlayer.Velocity = new Vector2(Mathf.Sin(Rotation), -Mathf.Cos(Rotation)) * speedValue;
		}
	}
}
