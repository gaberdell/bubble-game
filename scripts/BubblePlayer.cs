using Godot;
using System;
using System.ComponentModel;
using System.Net.NetworkInformation;

public partial class BubblePlayer : CharacterBody2D
{
	[Signal]
	public delegate void HitWallEventHandler(float amount);

	[Signal]
	public delegate void SpeedEffectsEventHandler(float amount);

	[Export]
	private PackedScene emitterScene;

	public const float Speed = 600.0f;
	public const float Accel = 900.0f;
	public const float JumpVelocity = -400.0f;

	private const string MOVE_LEFT_NAME = "MoveLeft", MOVE_RIGHT_NAME = "MoveRight", 
						MOVE_UP_NAME = "MoveUp", MOVE_DOWN_NAME = "MoveDown";

	
	private AnimationPlayer playerAnimationPlayer;

	private Node parent;

	private Sprite2D visualElement;

	private float animTime = 0;

	private float intensity = 1f;
	private float itensityDecreaseAmount = 0.15f;
	private float nextIntensity;

	private bool isMoving = false;

	private bool isStickingTo = false;
	private Vector2 stickingToOldNormal;
	private Vector2 stickingToNewNormal;
	private Vector2 stickingToNormal;

	//Value that ranges from 0-1 lerps from sticking to old normal form sticking to new normal
	//based on the speed of the object
	private float transitionToNewNormal;

	//Value that determines how long it takes for the object to transition from the old normal to the new
	private float lengthOfTransition = 100f;

	private float dotDifference = 0;

	//Threshold of the dot product so they can actually stick to each other
	private float normalDotThreshold = 0.8f;

	float toSlowToSticktoVelocity = 20.0f;

	float bubbleSize = 50;
	float arbitraryBonusCheckAmount = 20;

	bool updatingNormal = false;

	public BubblePlayer() {
		nextIntensity = Mathf.Max(nextIntensity-itensityDecreaseAmount, isMoving ? 1.05f : 1f);
	}

	public override void _Ready() {
		visualElement = GetNode<Sprite2D>("Sprite2D");
		playerAnimationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		parent = GetNode("..");
		stickingToNormal = Vector2.Zero;
	}

    //Procedural animation stuff
    public override void _Process(double delta)
    {
		if (animTime%1f > (animTime += 3*(float)delta)%1f) {
			intensity = nextIntensity;
			nextIntensity = Mathf.Max(nextIntensity-itensityDecreaseAmount, isMoving ? 1.05f : 1f);
		}

		Vector2 lerpBigX = new Vector2(intensity*intensity,1/(intensity*intensity));
		Vector2 lerpBigY = new Vector2(1/(intensity*intensity),intensity*intensity);

		if (animTime % 1f < 0.5f) {
			float animProper = 1f-animTime%1f*2;
			animProper = 1f-animProper*animProper;
			visualElement.Scale = lerpBigX.Lerp(lerpBigY, animProper);
		}
		else {
			float animProper = 1f-(animTime%1f-0.5f)*2;
			animProper = 1f-animProper*animProper;
			visualElement.Scale = lerpBigY.Lerp(new Vector2(nextIntensity*nextIntensity,1/(nextIntensity*nextIntensity)), animProper);
		}
        
    }


	public override void _PhysicsProcess(double delta) {
		GD.Print("TtN : " + transitionToNewNormal + ", isStickingTo : " + isStickingTo + ", isUpdatingNormal : " + updatingNormal);

		float fdelta = (float)delta;

		Vector2 moveDirection = Input.GetVector(MOVE_LEFT_NAME, MOVE_RIGHT_NAME, MOVE_UP_NAME, MOVE_DOWN_NAME);
		moveDirection = moveDirection.Normalized(); //normalize the vector or get abducted by freddy fazbear


		Velocity += fdelta * Accel * moveDirection;

		if (moveDirection.Length() > .1) {
			isMoving = true;
			if (Mathf.Abs(intensity-1f) < .1f) {
				intensity = 1.05f;
				nextIntensity = 1.05f;
			}
		}
		else {
			isMoving = false;
		}

		Velocity -= fdelta * Accel*Mathf.Min(Mathf.Max(0.1f,Velocity.LengthSquared()/(Speed*Speed)),1f) * Velocity.Normalized();


		if (isStickingTo) {

			PhysicsDirectSpaceState2D spaceState = GetWorld2D().DirectSpaceState;
			// use global coordinates, not local to node
			PhysicsRayQueryParameters2D query = PhysicsRayQueryParameters2D.Create(Position, 
												Position-stickingToNormal*(arbitraryBonusCheckAmount+bubbleSize)/2);
			query.Exclude = [GetRid()];
			Godot.Collections.Dictionary result = spaceState.IntersectRay(query);
			
			if (result.Count > 0 && ((Node2D)result["collider"]).IsInGroup("sticky_object")) {
				if (!stickingToNewNormal.IsEqualApprox((Vector2)result["normal"])) {
					stickingToOldNormal = stickingToNormal;
					stickingToNewNormal = (Vector2)result["normal"];
					transitionToNewNormal = 0;
					dotDifference = 1f - stickingToOldNormal.Dot(stickingToNewNormal);
					updatingNormal = true;
					lengthOfTransition = Mathf.Abs(stickingToOldNormal.AngleTo(stickingToNewNormal));
					lengthOfTransition = bubbleSize/2 * lengthOfTransition;
				}

				if (updatingNormal) {
					transitionToNewNormal = Mathf.Min(transitionToNewNormal + fdelta * Velocity.Length() / lengthOfTransition,1f);

					if (transitionToNewNormal >= 1f) {
						updatingNormal = false;
					}
				}
				
				stickingToNormal = stickingToOldNormal.Lerp((Vector2)result["normal"], transitionToNewNormal).Normalized();
				//Figure out some way to not just jankily do this
				Position = (Vector2)result["position"] + (bubbleSize+.001f)/2 * stickingToNormal;
			}
			else {
				isStickingTo = false;
				updatingNormal = false;
			}
		}
		if (isStickingTo) {	

			Vector2 velocityNormalized = Velocity.Normalized();
			Vector2 stickingToLeft = new Vector2(-stickingToNormal.Y, stickingToNormal.X);
			Vector2 stickingToRight = new Vector2(stickingToNormal.Y, -stickingToNormal.X);
			
			float stickingToLeftDot = velocityNormalized.Dot(stickingToLeft);
			float stickingToRightDot = velocityNormalized.Dot(stickingToRight);

			Vector2 actualUsedNormal = stickingToLeftDot > stickingToRightDot ? stickingToLeft : stickingToRight;

			Velocity = actualUsedNormal * Velocity.Length();
			if (Velocity.LengthSquared() < toSlowToSticktoVelocity*toSlowToSticktoVelocity) {
				isStickingTo = false;
				updatingNormal = false;
			}

		}
		


		EmitSignal(SignalName.SpeedEffects, Mathf.Max((Velocity.Length()-Speed*2)/(Speed*2), 0f));

		if (!updatingNormal) {
			KinematicCollision2D collision = MoveAndCollide(Velocity * fdelta);

			if (collision != null) {

				Node2D node2dCollision = (Node2D)collision.GetCollider();

				GD.Print(Velocity.Normalized().Dot(collision.GetNormal()));

				if (node2dCollision != null && node2dCollision.IsInGroup("sticky_object") && Velocity.Normalized().Dot(collision.GetNormal()) >= -0.6f) {
					isStickingTo = true;
					stickingToNormal = collision.GetNormal();
				}
				else {
					Vector2 normal = collision.GetNormal(), velocityNormal = Velocity.Normalized();
					float normalRotation = Mathf.Atan2(normal.Y, normal.X);
					float velocityRotation = Mathf.Atan2(velocityNormal.Y, velocityNormal.X)+Mathf.Pi;

					float finalRotation = 2*normalRotation-velocityRotation;

					Vector2 prevVelocity = Velocity;

					Velocity = new Vector2(Mathf.Cos(finalRotation), Mathf.Sin(finalRotation)) * Velocity.Length();
					Rotation = finalRotation;

					//playerAnimationPlayer.Play("hitWall");

					float powerVal = (prevVelocity-Velocity).Length()/(Speed*2f);

					EmitSignal(SignalName.HitWall, powerVal);

					intensity += itensityDecreaseAmount*2*powerVal;
					animTime = 0;

					DestroyOnFinishEmitter ourEmitter = emitterScene.Instantiate<DestroyOnFinishEmitter>();
					parent.AddChild(ourEmitter);
					ourEmitter.Position = Position;
					GD.Print(ourEmitter.Name);
				}
			}
		}

		visualElement.SetInstanceShaderParameter("rotationOfObject", Rotation);
	}
}
