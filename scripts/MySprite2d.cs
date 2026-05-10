using Godot;
using System;
using System.Runtime.CompilerServices;

public partial class MySprite2d : Sprite2D
{
	[Signal]
	public delegate void DiedEventHandler();

	private float superSpeedMax = 400.0f;
	private float superSpeedMin = 200.0f;
	private float superSpeedDrainTime = 50.0f;
	private float superSpeed = 200.0f;
	private float angularSpeed = 3f * Mathf.Pi;

	private Vector2 baseScale;
	private float scaleSize = 1f;

	private Timer ourTimer;
	string timerName = "Timer";

	public MySprite2d()
	{
		GD.Print("AMOGUS AMOGUS AMOGUSSS");
	}

	public override void _Ready()
	{
		base._Ready();
		GD.Print("I have entered the tree lol");
		baseScale = Scale;
		ourTimer = GetNode<Timer>(timerName);
		ourTimer.Timeout += OnTimerTimeOut;

	}

	public override void _Process(double delta)
	{
		base._Process(delta);
		/*float fdelta = (float)delta;
		Rotation += angularSpeed * fdelta;
		Vector2 velocity = Vector2.Up.Rotated(Rotation) * superSpeed;
		Position += velocity * fdelta;*/
		Vector2 direction = Vector2.Zero;
		bool directionPressed = false;

		if (Input.IsActionPressed("MoveUp")) {
			direction += Vector2.Up;
			directionPressed = true;
		}
		if (Input.IsActionPressed("MoveDown")) {
			direction += Vector2.Down;
			directionPressed = true;
		}
		if (Input.IsActionPressed("MoveLeft")) {
			direction += Vector2.Left;
			directionPressed = true;
		}
		if (Input.IsActionPressed("MoveRight")) {
			direction += Vector2.Right;
			directionPressed = true;
		}

		direction = direction.Normalized();
		superSpeed = Mathf.Max(superSpeed - superSpeedDrainTime*(float)delta, superSpeedMin);
		scaleSize = Mathf.Max(scaleSize - (float)delta, 1f);

		Position += direction * superSpeed * (float)delta;
		Rotation = directionPressed ? Mathf.Atan2(direction.Y, direction.X)+Mathf.Pi/2f : Rotation;
		Scale = baseScale * scaleSize;
	}

	private void OnButtonPressed() {
		superSpeed = superSpeedMax;
		GD.Print("Amogus");
		scaleSize++;
		EmitSignal(SignalName.Died);
	}

	private void OnTimerTimeOut() {
		GD.Print("Amogus68");
		scaleSize++;
	}
}
