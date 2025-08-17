using Godot;
using System;

public partial class EndOfLevelInteraction : Area2D
{
	private bool isInteractable = false;
	private bool loading = false;

	public void OnBodyEntered(Node2D body)
	{
		if (body.GetClass() == "CharacterBody2D")
		{
			isInteractable = true;
		}
	}

	public void OnBodyExited(Node2D body)
	{
		if (body.GetClass() == "CharacterBody2D")
		{
			isInteractable = false;
		}
	}

	public override void _Process(double delta)
	{
		if (isInteractable)
		{
			//GD.Print("EOLInteract: cahngnign level");

			CompletionManager.instance.loadingLevel = true;

			LevelLoader.instance.ChangeLevel();

			isInteractable = false;
			loading = false;
		}
	}
}
