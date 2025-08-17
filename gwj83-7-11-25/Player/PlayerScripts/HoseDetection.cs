using Godot;
using System.Collections.Generic;
using System.Linq;

public partial class HoseDetection : ShapeCast2D
{
	private float cleaningTimer = 0.0f;
	private const float CLEANING_DELAY = 0.5f;
	private bool isSpacePressed = false;
	private WallStain currentWallStainTarget = null;
	private Rat currentRatTarget = null;
	private bool canClean = false;
	private bool canStunRat = false;


	public override void _Ready()
	{
		Enabled = true;

		// Set collision mask to include mask 5 and others for detection
		CollisionMask = (1 << 4) | (1 << 5) | CollisionMask; // Add mask 5 for stains with 1<<4 and mask 6 for rat.  
		
	}

	public override void _Process(double delta)
	{
		isSpacePressed = Input.IsActionPressed("use_tool");
		
		ForceShapecastUpdate();
		
		CheckDetections();
		
		HandleCleaning((float)delta);
	}

	private void CheckDetections()
	{
		if (!IsColliding())
		{
			// Nothing detected, reset everything
			ResetCleaning();
			ResetRatStunning();
			return;
		}

		// Get all collision results sorted by distance
		var detections = new List<(float distance, GodotObject obj)>();
		
		for (int i = 0; i < GetCollisionCount(); i++)
		{
			var obj = GetCollider(i);
			var point = GetCollisionPoint(i);
			var distance = GlobalPosition.DistanceTo(point);
			detections.Add((distance, obj));
		}

		// Sort by distance (closest first)
		detections = detections.OrderBy(d => d.distance).ToList();

		// Check if the first (closest) detection is a valid target
		var firstDetection = detections.First();

		//Reset

		canClean = false;
		canStunRat = false;
		currentWallStainTarget = null;
		currentRatTarget = null;

		// Check if it's an Area2D in collision mask 5
		if (firstDetection.obj is Area2D area && IsInCollisionMask5(area))
		{
			// Check if this area has a WallStain script
			if (area is WallStain wallStain)
			{
				canClean = true;
				currentWallStainTarget = wallStain;
				return;
			}
		}

		if (firstDetection.obj is CharacterBody2D body2D && IsInCollisionMask6(body2D))
		{
			// Check if this area has a WallStain script
			if (body2D is Rat rat)
			{
				canStunRat = true;
				currentRatTarget = rat;
				return;
			}
		}

		// If we get here, either the closest object is not in mask 5, 
		// or it's not a valid cleaning target
		canClean = false;
		currentWallStainTarget = null;
		ResetCleaning();
	}

	private bool IsInCollisionMask5(Area2D area)
	{
		// Check if the area is in collision layer 5 (bit 4)
		return (area.CollisionLayer & (1 << 4)) != 0;
	}

	private bool IsInCollisionMask6(CharacterBody2D body)
	{
		return (body.CollisionLayer & (1 << 5)) != 0; 
	}
	//Checks if the player has been spraying long enough to start cleaning. 
	private void HandleCleaning(float delta)
	{
		if (!canClean || !isSpacePressed || currentWallStainTarget == null)
		{
			ResetCleaning();
			return;
		}

		cleaningTimer += delta;

		// Check if we've waited long enough to start cleaning
		if (cleaningTimer >= CLEANING_DELAY)
		{
			currentWallStainTarget.StartCleaning();
		}
	}

	private void ResetCleaning()
	{
		cleaningTimer = 0.0f;
		if (currentWallStainTarget != null)
		{
			currentWallStainTarget.StopCleaning();
			currentWallStainTarget = null;
		}
		canClean = false;
	}
	private void ResetRatStunning()
	{
		currentRatTarget = null;
		canStunRat = false;
	}
}
