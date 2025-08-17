using Godot;

public partial class WallStain : Area2D
{
	private Sprite2D sprite;
	private bool isCleaning = false;
	private float cleaningTimer = 0.0f;
	
	[Export]
	private float CLEANING_INTERVAL = 1.0f; // Reduce alpha every 1 second
	[Export]
	private float ALPHA_REDUCTION = 0.5f; // Reduce by 50%
	private float originalAlpha;

	public override void _Ready()
	{
		// Get the sprite child node
		sprite = GetNode<Sprite2D>("Sprite2D"); // Adjust path if needed
		
		if (sprite == null)
		{
			GD.PrintErr("WallStain: No Sprite2D child found!");
			return;
		}

		// Store the original alpha value
		originalAlpha = sprite.Modulate.A;

		// Make sure this Area2D is in collision layer 5 (bit 4)
		CollisionLayer = 1 << 4; // Set to layer 5
		
		// CollisionMask = 0; // collision mask if needed
	}

	public override void _Process(double delta)
	{
		if (isCleaning)
		{
			HandleCleaning((float)delta);
		}
	}

	public void StartCleaning()
	{
		if (!isCleaning)
		{
			isCleaning = true;
			cleaningTimer = 0.0f;
			GD.Print($"Started cleaning {Name}");
		}
	}

	public void StopCleaning()
	{
		if (isCleaning)
		{
			isCleaning = false;
			cleaningTimer = 0.0f;
			//GD.Print($"Stopped cleaning {Name}");
		}
	}

	private void HandleCleaning(float delta)
	{
		cleaningTimer += delta;

		// Check if it's time to reduce alpha
		if (cleaningTimer >= CLEANING_INTERVAL)
		{
			ReduceAlpha();
			cleaningTimer = 0.0f; // Reset timer for next reduction
		}
	}

	private void ReduceAlpha()
	{
		if (sprite == null) return;

		// Get current modulate color
		Color currentColor = sprite.Modulate;
		
		// Reduce alpha by 50%
		currentColor.A *= ALPHA_REDUCTION;
		
		// Make sure alpha doesn't go below 0
		currentColor.A = Mathf.Max(0f, currentColor.A);
		
		// Apply the new color
		sprite.Modulate = currentColor;

		GD.Print($"Reduced alpha of {Name} to {currentColor.A}");

		if (currentColor.A <= .2f) // Small threshold to account for floating point precision
		{
			OnStainCompletelyClean();
		}
	}

	private void OnStainCompletelyClean()
	{
		GD.Print($"Stain {Name} is completely clean!");
		ResourceManager.instance.UpdateResource(ResourceManager.Resource.WallStain, '+', 1);
		StopCleaning();
		QueueFree();

		// Example: Disable the area so it can't be detected anymore
		// SetDeferred("monitoring", false);
		// SetDeferred("monitorable", false);
	}

	// Optional: Method to reset the stain to its original state
	public void ResetStain()
	{
		if (sprite != null)
		{
			Color resetColor = sprite.Modulate;
			resetColor.A = originalAlpha;
			sprite.Modulate = resetColor;
		}
		StopCleaning();
		
		// Re-enable detection if it was disabled
		Monitoring = true;
		Monitorable = true;
	}
}
