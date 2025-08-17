using Godot;
using System;

public partial class OtherPlayerControls : CharacterBody2D
{

	[Export]
	public int MovementSpeed = 400; // 120 for moveandslide
	[Export]
	private float bounceModifier = 2f; // modifies the velocity for the bounce function
	[Export]
	private float bounceTime = 0.3f;
	[Export]
	private float RotationSpeed = 1.5f;
	[Export]
	private float rotationAfterBounce = 8f;
	[Export]
	private float friction = 4.5f;
	[Export]
	private AnimatedSprite2D _animatedSprite2D;

	private string[] animationNames = {
		"east",      // 0
		"ese",       // 1 (East-Southeast)
		"se", // 2
		"sse",       // 3 (South-Southeast)
		"south",     // 4
		"ssw",       // 5 (South-Southwest)
		"sw", // 6
		"wsw",       // 7 (West-Southwest)
		"west",      // 8
		"wnw",       // 9 (West-Northwest)
		"nw", // 10
		"nnw",       // 11 (North-Northwest)
		"north",     // 12
		"nne",       // 13 (North-Northeast)
		"ne", // 14
		"ene"        // 15 (East-Northeast)
	};
	[Export]
	private float startingRotation = 0f;
	private float _rotationDirection = 0;
	private bool isBouncing = false;
	private bool waitingForMovementKeysToReset = false;


	/// Audio
	[Export]
	private AudioStreamPlayer2D bumpingIntoThingsAudio;
	[Export]
	private AudioStreamPlayer2D moveAudio;

	[Export]
	private AudioStreamPlayer2D rotateAudio;

	

	public override void _Ready()
	{
		
		Rotation = startingRotation;
		_animatedSprite2D.Animation = "east";
	}

	public override void _PhysicsProcess(double delta)
	{
		/// Player can't move during cutscenes
		if (CutSceneManager.instance.InACutScene() && LevelLoader.instance.currentLevel != 2)
		{
			moveAudio.Stop();
			rotateAudio.Stop();
			return;
		}
		else if (CompletionManager.instance.loadingLevel)
		{
			moveAudio.Stop();
			rotateAudio.Stop();
			return;
		}

		SplitRotationMovement(delta);

		UpdateAnimation();
		Vector2 newVelocity = new Vector2(Velocity.X * (float)delta, Velocity.Y * (float)delta);

		if (_rotationDirection == 0)
		{
			if (newVelocity == Vector2.Zero)
			{
				moveAudio.Stop();
			}
			rotateAudio.Stop();
		}
		else if (!moveAudio.Playing && !rotateAudio.Playing)
		{
			//moveAudio.Stop();
			//GD.Print(_rotationDirection);
			rotateAudio.Play();
		}


		if (newVelocity != Vector2.Zero)
		{
			if (!moveAudio.Playing && !rotateAudio.Playing)
			{
				moveAudio.Play();
			}
			else if (rotateAudio.Playing)
			{
				moveAudio.Stop();
			}
		}
		else
		{
			moveAudio.Stop();
		}


		KinematicCollision2D collided = MoveAndCollide(new Vector2(Velocity.X * (float)delta, Velocity.Y * (float)delta));
		RespondToCollision(collided, delta);

		if (waitingForMovementKeysToReset || isBouncing)
		{
			if (isBouncing)
			{
				Rotation += 1 * RotationSpeed * (float)delta;
			}

			/// Deccelerate
			if (Velocity != Vector2.Zero)
			{
				//GD.Print("Deccelerating");

				float velocityWeight = (float)delta * friction;
				Velocity = new Vector2(Single.Lerp(Velocity.X, 0, velocityWeight), 
										Single.Lerp(Velocity.Y, 0, velocityWeight));
			}

			/// Movement keys reset
			if (!Input.IsActionPressed("turn_backward") && !Input.IsActionPressed("turn_forward"))
			{
				waitingForMovementKeysToReset = false;
			}
		}
	}

	private void SplitRotationMovement(double delta)
	{
		if (!isBouncing && !waitingForMovementKeysToReset)
		{
			
			_rotationDirection = Input.GetAxis("turn_left", "turn_right");
			Velocity = Transform.X * Input.GetAxis("turn_backward", "turn_forward") * MovementSpeed;
			Rotation += _rotationDirection * RotationSpeed * (float)delta;
		}
		else
		{
			moveAudio.Stop();
			rotateAudio.Stop();
		}
	}

	private async void RespondToCollision(KinematicCollision2D collision, double delta)
	{

		if ((collision != null) && !isBouncing)
			{
				bumpingIntoThingsAudio.Play();
				
				//GD.Print("collision");
				Rotation += 1 * RotationSpeed * (float)delta;
				Velocity = Velocity.Bounce(collision.GetNormal()) * bounceModifier;

				waitingForMovementKeysToReset = true;
				isBouncing = true;
				RotationSpeed *= rotationAfterBounce;

				await ToSignal(GetTree().CreateTimer(bounceTime), "timeout");

				/// reset
				isBouncing = false;
				RotationSpeed /= rotationAfterBounce;
			}
	}

	private string GetAnimationPrefix()
	{
		if (isBouncing)
		{
			return "b_";
		}
		return "";
	}

	private void UpdateAnimation()
	{
		float degrees = Rotation * 180f / (float)Math.PI;

		/// Normalize to 0-360 range so it's not fucky

		while (degrees < 0) degrees += 360;
		while (degrees >= 360) degrees -= 360;

		/// Each direction covers 22.5 degrees (360/16)
		/// Add 11.25 degrees offset so directions are centered
		float adjustedDegrees = degrees + 11.25f;

		int directionIndex = ((int)(adjustedDegrees / 22.5f)) % 16;

		_animatedSprite2D.Animation = GetAnimationPrefix() + animationNames[directionIndex];

		//GD.Print(" Chosen Direction " + animationNames[index]);
	}
}
