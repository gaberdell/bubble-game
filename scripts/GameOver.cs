using Godot;
using System;

public partial class GameOver : ColorRect
{
	private MySprite2d myPlayer;
	private string playerName = "Player";
	public GameOver()
	{
		GD.Print("AMOGUS AMOGUS AMOGUSSS");
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		base._Ready();
		myPlayer = GetNode<MySprite2d>("../Node2D/Player");
		GD.Print(myPlayer == null);
		myPlayer.Died += AcivateGameOver;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	private void AcivateGameOver() {
		Visible = true;
	}
}
