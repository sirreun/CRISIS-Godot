using Godot;
using System;

public partial class RatManager : Node2D
{

	[Export]
	public Node2D[] Targets;

	[Export]
	public AudioStreamPlayer2D RatDeathAudio;

    public static RatManager instance { get; private set; }

	public override void _Ready()
	{
		if (instance == null)
		{
			instance = this;
		}
		else
		{
			GD.Print("Warning: Already one RatManager in the scecne.");
		}

		if (Targets == null)
		{
			GD.Print("RatManager: Warning: no target list set");
		}
	}

	public void Unload()
	{
		instance = null;
	}

}
