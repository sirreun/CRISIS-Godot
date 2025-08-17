using Godot;
using System;

public partial class LorbAnimate : AnimatedSprite2D
{
	public void AnimationFinished()
	{
		Play("idle");
	}
}
