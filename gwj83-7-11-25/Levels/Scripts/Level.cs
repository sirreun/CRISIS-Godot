using Godot;
using System;

public partial class Level : Node2D
{
	[Export]
	public int Number;
	[Export]
	public CutScene[] cutscenes;

	[Export]
	private Node2D trashItemsParent;


	public static Level information { get; private set; }

	public override void _Ready()
	{
		if (information == null)
		{
			information = this;
		}
		else
		{
			GD.Print("Warning: Already one LevelInfo in the scecne.");
		}

		
		CompletionManager.instance.TotalTrashItems = trashItemsParent.GetChildCount();
	}

	public void Unload()
	{
		information = null;
	}
}
