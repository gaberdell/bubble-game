using Godot;
using System;

public partial class DestroyOnFinishEmitter : GpuParticles2D
{

	bool destroyMe = false;
	float timeToDestroy = 2f;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Restart();
		SetEmitting(true);
		//Emitting = true;
	}


    public override void _Process(double delta)
    {
		if ((timeToDestroy -= (float)delta) < 0)
			QueueFree();
    }

}
