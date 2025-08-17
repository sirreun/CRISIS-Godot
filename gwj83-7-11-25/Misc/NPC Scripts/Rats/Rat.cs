using Godot;
using System;
using Godot.Collections;

public partial class Rat : CharacterBody2D
{
	[Export]
	private AnimatedSprite2D sprite;
	
	private AnimatedSprite2D stunAnim;
	[Export]
	private float speed = 60f;
	[Export]
	private float arrivalThreshold = 5f; // Distance to consider "arrived at point"

	[Export]
	private float stunDuration = 3f;

	[Export]
	private float timeToStun = 0.2f; // how long the player needs to spray the rat to stun it. 

	//[Export] // for debugging
	private Node2D currentTarget;

	[Export]
	public ShapeCast2D hoseDetectionScript; // Assign hosedetection script in editor.


    private int targetIndex = 0;
	private Array<Node2D> currentTargetList;
	private bool timerOff = true;

	private uint originalCollisionLayer;
	private uint originalColllisionMask;

	public enum RatState { Moving, Stunned, Collected }

	private RatState currentState = RatState.Moving;

	private bool detectedByHose = false;
	private float spacebarTimer = 0f;
	private bool isSpacePressed = false;
	private float stunTimer = 0f;

	private bool randomRatNoise;
	[Export]
	private AudioStreamPlayer2D randomRatAudio;

	public bool IsStunned()
	{
		if (currentState == RatState.Stunned)
		{
			return true;
		}
		return false;
	}

	public override void _Ready()
	{

		sprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		stunAnim = GetNode<AnimatedSprite2D>("Dazed");
		currentTargetList = new Array<Node2D>(RatManager.instance.Targets);
		currentTargetList.Shuffle();
		GetNewTarget();
		GD.Randomize();

		//Store original collision layers
		originalCollisionLayer = CollisionLayer;
		originalColllisionMask = CollisionMask;
		// Start the move animation
		if (sprite != null)
		{
			sprite.Play("move");
			stunAnim.Play("empty");
		}
	}

	public override void _Process(double delta)
	{
		isSpacePressed = Input.IsActionPressed("use_tool");

		HandleHoseDetection((float)delta);

		if (currentState == RatState.Stunned)
		{
			stunTimer -= (float)delta;
			if (stunTimer <= 0f)
			{
				currentState = RatState.Moving;
				stunAnim.Stop();

				CollisionLayer = originalCollisionLayer;
				CollisionMask = originalColllisionMask;
				if (sprite != null)
				{
					sprite.Play("move");
					sprite.Modulate = Colors.White; // Reset color
				}
				GD.Print("rat no longer stunned");
			}
		}

		if (randomRatNoise == false && !randomRatAudio.Playing)
		{
            //RandomRatNoise();
        }
	}

	public async void RandomRatNoise()
	{
        randomRatNoise = true;

        float randomTime = (float)GD.RandRange(12f, 20f);
        await ToSignal(GetTree().CreateTimer(randomTime), "timeout");
		randomRatAudio.Play();
		randomRatNoise = false;
    }

	public override void _PhysicsProcess(double delta)
	{
		if (currentState != RatState.Stunned)
		{
			HandleMovement(delta);
		}
		else
		{
			// When stunned, check for player collision
			Velocity = Vector2.Zero;
			var collision = MoveAndCollide(Vector2.Zero);
			if (collision != null)
			{
				CheckPlayerCollision(collision);
			}
		}
	}

	private void HandleMovement(double delta)
	{
		if (CutSceneManager.instance.InACutScene())
		{
			return;
		}

		if (currentTarget == null) return;

		Vector2 direction = (currentTarget.GlobalPosition - GlobalPosition).Normalized();
		Velocity = direction * speed;
		
		MoveAndSlide();
		

		// Ensure animation is playing when moving
		if (sprite != null && !sprite.IsPlaying())
		{
			sprite.Play("move");
		}

		// Check if we've arrived at the target
		if (GlobalPosition.DistanceTo(currentTarget.GlobalPosition) < arrivalThreshold)
		{
			GetNewTarget();
		}
		// Start timer for random target changes
		if (timerOff)
		{
			CallTimerToUpdate();
		}

		// Handle sprite flipping based on movement direction
		if (Velocity.X != 0 && sprite != null)
		{
			sprite.FlipH = Velocity.X > 0;
		}
	}

	private void CheckPlayerCollision(KinematicCollision2D collision)
	{
		var collider = collision.GetCollider();
		
		// Make sure the collider is the player
		if (collider is CharacterBody2D playerBody && (playerBody.CollisionLayer & (2 << 0)) != 0)
		{
			if (ResourceManager.instance.UpdateResource(ResourceManager.Resource.Trash, '+', 1))
			{
				PickUpRat();
				//GD.Print(ResourceManager.instance.TrashCount() + " rats picked up.");
			}
			else
			{
				//GD.Print("Rat Capacity Max");
			}
			return;
		}
	}

	private void HandleHoseDetection(float delta)
	{
		detectedByHose = false;

		CheckForHoseDetection();

		if (InventoryManager.instance.HasHose && detectedByHose && isSpacePressed && currentState == RatState.Moving)
		{
			spacebarTimer += delta;
			if (spacebarTimer >= timeToStun)
			{
				StunRat();
			}
		}
		else
		{
			spacebarTimer = 0f;
		}
	}

	private void CheckForHoseDetection()
	{
		if (hoseDetectionScript != null && hoseDetectionScript.IsColliding())
		{
			if (isRatClosestToHose(hoseDetectionScript))
			{
				detectedByHose = true;
			}
		}
	}

	private bool isRatClosestToHose(ShapeCast2D shapeCast)
	{
		var detections = new System.Collections.Generic.List<(float distance, GodotObject obj)>();

		for (int i = 0; i < shapeCast.GetCollisionCount(); i++)
		{
			var obj = shapeCast.GetCollider(i);
			var point = shapeCast.GetCollisionPoint(i);
			var distance = shapeCast.GlobalPosition.DistanceTo(point);
			detections.Add((distance, obj));
		}

		// Sort by distance (closest first)
		detections.Sort((a, b) => a.distance.CompareTo(b.distance));

		if (detections.Count > 0)
		{
			var closest = detections[0];

			// Check if the closest object is this rat and it's in layer 6
			if (closest.obj == this && IsInCollisionLayer6())
			{
				return true;
			}
		}

		return false;
	}

	private bool IsInCollisionLayer6()
	{
		// Check if this rat is in collision layer 6 (bit 5)
		return (CollisionLayer & (1 << 5)) != 0;
	}

	private void StunRat()
	{
		currentState = RatState.Stunned;
		stunTimer = stunDuration;
		spacebarTimer = 0f;

		// Change collision layer to a "pickup" layer
   		CollisionLayer = 16; // Layer 5 (bit 4) for pickups
		CollisionMask = 2;   // Only detect player
		GD.Print("Rat has been stunned!");

		// Stop movement immediately
		Velocity = Vector2.Zero;

		// Stop animation and set to frame 1
		if (sprite != null)
		{
			stunAnim.Play("dazed");
			sprite.Stop();
			sprite.Frame = 1; // Set to frame 1 (0-indexed, so this is the second frame)
			sprite.Modulate = Colors.Yellow; // Tint yellow when stunned
		}
	}

	private void PickUpRat()
	{
		//GD.Print("Stunned rat removed by player!");
		currentState = RatState.Collected;
		RatManager.instance.RatDeathAudio.Play();
        QueueFree();
	}

	private async void CallTimerToUpdate()
	{
		// Don't start new timer if stunned
		if (currentState == RatState.Stunned) return;

		float randomTime = (float)GD.RandRange(1f, 3f);
		timerOff = false;
		await ToSignal(GetTree().CreateTimer(randomTime), "timeout");

		timerOff = true;

		// Only get new target if still moving
		if (currentState == RatState.Moving)
		{
			GetNewTarget();
		}
	}

	/// <summary>
	/// Gets a new target for the rat by getting the next position in the list. 
	/// If at the end of the list, reshuffles the list and starts from the beginning.
	/// Ensures we don't pick the same target we're currently going to.
	/// </summary>
	private void GetNewTarget()
	{
		if (currentTargetList == null || currentTargetList.Count == 0)
		{
			GD.PrintErr("No targets available for rat!");
			return;
		}

		// If we only have one target, just keep using it
		if (currentTargetList.Count == 1)
		{
			currentTarget = currentTargetList[0];
			GD.Print("Only one target available: " + currentTarget.GlobalPosition);
			return;
		}

		Node2D previousTarget = currentTarget;

		// If we've gone through all targets, reshuffle
		if (targetIndex >= currentTargetList.Count)
		{
			currentTargetList.Shuffle();
			targetIndex = 0;
			GD.Print("Reshuffled target list");
		}

		// Get next target, ensuring it's different from current
		currentTarget = currentTargetList[targetIndex];
		targetIndex++;

		// If we picked the same target, try the next one
		// (This handles the edge case where shuffle puts the same target first)
		if (currentTarget == previousTarget && targetIndex < currentTargetList.Count)
		{
			currentTarget = currentTargetList[targetIndex];
			targetIndex++;
		}

		//GD.Print("New target: " + currentTarget.GlobalPosition);
	}
}
