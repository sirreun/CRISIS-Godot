using Godot;
using System;

public partial class Level1FIx : Node2D
{
    public override void _Ready()
    {
        UserInterfaceManager.instance.ShowUIHints("");
    }
}
