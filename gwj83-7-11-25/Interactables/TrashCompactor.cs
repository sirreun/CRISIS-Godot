using Godot;
using System;

public partial class TrashCompactor : Node2D
{
	[Export]
	private AnimatedSprite2D sprite;
	private bool isInteractable = false;

	[Export]
	private AudioStreamPlayer2D lorbAudio;

	public void OnBodyEntered(Node2D body)
	{
		if (body.GetClass() == "CharacterBody2D")
		{
			isInteractable = true;
			UserInterfaceManager.instance.ShowInteractionText("[E]  interact");
		}
	}

	public void OnBodyExited(Node2D body)
	{
		if (body.GetClass() == "CharacterBody2D")
		{
			isInteractable = false;
			UserInterfaceManager.instance.HideInteractionText();
		}
	}

	public override void _Process(double delta)
	{
		if (isInteractable)
		{
			if (Input.IsActionPressed("interact"))
			{
				if (sprite != null)
				{
					sprite.Play("interact");
				}
				/// Empty Trash
				ResourceManager.instance.UpdateResource(ResourceManager.Resource.Trash, 0);
				//GD.Print("You have " + ResourceManager.instance.TrashCount() + " trash items.");

				/// Refill Cleaning Fluid
				ResourceManager.instance.UpdateResource(ResourceManager.Resource.CleaningFluid, ResourceManager.instance.maxFluidCapacity);

				isInteractable = false; // This should be fine since a trash item shouldn't be placed on a trash compactor tile
				UserInterfaceManager.instance.HideInteractionText();

				if (!lorbAudio.Playing)
				{
					lorbAudio.Play();
				}

			}
		}
	}
}
