using Godot;
using System;

public partial class CameraFollower : Camera2D
{
	[Export]
	private BubblePlayer followObject;

	private Vector2[] camShakeVectors;

	private double speedMultiplier = 25;
	private double currentTime = 0;

	private float camShakeMaxEffect = 7.5f;
	private float camShakeTime = 0;

	private float drainTimeMultiplier = 1;

	private float sizeMultiplier = 0.75f;

	private Vector2 originalZoom;

	public CameraFollower() {
		camShakeVectors = [new Vector2(0.53119975f,-0.8472466f),
				new Vector2(0.85468245f,-0.51915115f),
				new Vector2(-0.68680125f,0.7268452f),
				new Vector2(-0.49275023f,0.8701708f),
				new Vector2(0.8760449f,0.48222944f),
				new Vector2(0.99140656f,0.13081664f),
				new Vector2(0.1321613f,-0.9912282f),
				new Vector2(0.7268689f,-0.6867762f),
				new Vector2(-0.85433006f,-0.51973075f),
				new Vector2(-0.49786612f,0.8672539f),
				new Vector2(0.5439132f,-0.8391414f),
				new Vector2(0.8961293f,0.44379306f),
				new Vector2(0.6166244f,0.7872575f),
				new Vector2(-0.52507854f,-0.8510538f),
				new Vector2(0.70278454f,-0.7114028f),
				new Vector2(-0.90673304f,0.4217052f),
				new Vector2(0.1398721f,0.99016964f),
				new Vector2(0.99850756f,-0.054613426f),
				new Vector2(0.6969092f,-0.71715945f),
				new Vector2(0.98864394f,-0.1502769f),
				new Vector2(-0.9997684f,0.021520916f),
				new Vector2(0.5173594f,0.85576826f),
				new Vector2(-0.8761923f,0.48196176f),
				new Vector2(-0.30180767f,-0.9533689f),
				new Vector2(-0.5139489f,-0.8578208f),
				];
	}

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		originalZoom = Zoom;
		/* Random cam shake code
		for(int i = 0; i < 25; i++) {
			Vector2 vec2 = new Vector2(GD.Randf()*2 - 1,GD.Randf()*2 - 1);
			vec2 = vec2.Normalized();
			GD.Print(String.Format("new Vector2({0}f,{1}f),", vec2.X, vec2.Y));
		}*/
		
	}

	public void AddCamShake(float amount) {
		camShakeTime += amount < 0 ? 0 : amount;
		camShakeTime = camShakeTime > 1 ? 1 : camShakeTime;
	}

	public void CamSize(float amount) {
		Zoom = Mathf.Lerp(1f, sizeMultiplier, amount*amount) * originalZoom;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		camShakeTime = Mathf.Clamp(camShakeTime - drainTimeMultiplier*(float)delta, 0f, 1f);

		currentTime += speedMultiplier*delta;
		Position = followObject.Position + camShakeTime*camShakeTime*camShakeTime* camShakeMaxEffect * 
							camShakeVectors[Mathf.RoundToInt(currentTime) % camShakeVectors.Length];
	}
}
