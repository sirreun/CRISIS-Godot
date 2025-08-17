using Godot;
using System;

public partial class DoorAnimation : AnimatedScript
{
	[Export]
	private CollisionShape2D collider;
	[Export]
	private AudioStreamPlayer2D doorOpenAudio;

	public override void _Ready()
	{
		Play("close");
	}

	public override void PlayAnimationScript()
	{
		collider.QueueFree();
	}

	public override void PlayAnimation(string animationName)
	{
		Play(animationName);
		doorOpenAudio.Play();
	}
}
