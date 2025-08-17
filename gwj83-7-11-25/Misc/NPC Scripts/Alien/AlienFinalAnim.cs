using Godot;
using System;

public partial class AlienFinalAnim : AnimatedSprite2D
{
	private int idleLoopsCompleted = 0;
	private int monchLoopsCompleted = 0;
	private bool Monch = false;
	private int loopNumber;
	private int monchNumber;
	private int idleLoopsBeforeMonch;
	private int monchLoopsToPlay;

	public override void _Ready()
	{
		Visible = true;
		
		// Connect to the animation finished signal
		AnimationFinished += OnAnimationFinished;
		
		
		// Start with idle animation
		Play("idle");
		Monch = false;
	}

	private void OnAnimationFinished()
	{

		loopNumber = (int)GD.RandRange(1, 2);
		monchNumber = (int)GD.RandRange(1, 2);
		idleLoopsBeforeMonch = loopNumber;
		monchLoopsToPlay = monchNumber;
		if (Monch)
		{
	
			monchLoopsCompleted++;
			
			if (monchLoopsCompleted >= monchLoopsToPlay)
			{
				Monch = false;
				monchLoopsCompleted = 0;
				idleLoopsCompleted = 0;
				Play("idle");
			}
			else
			{
				Play("monch");
			}
		}
		else
		{
			// We're in idle mode
			idleLoopsCompleted++;
			
			if (idleLoopsCompleted >= idleLoopsBeforeMonch)
			{
				Monch = true;
				monchLoopsCompleted = 0;
				Play("monch");
			}
			else
			{
				Play("idle");
			}
		}
	}
}
