using Godot;
using System;

[GlobalClass]
public partial class AnimatedScript : AnimatedSprite2D
{
    public virtual void PlayAnimationScript()
    {

    }

    public virtual void PlayAnimation(string animationName)
    {
        //GD.Print("playing animation");
        //Play(animationName);
    }
}
