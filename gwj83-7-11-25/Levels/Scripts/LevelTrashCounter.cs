using Godot;
using System;

public partial class LevelTrashCounter : Node2D
{
    public override void _Ready()
    {
        CompletionManager.instance.TotalTrashItems = GetChildCount();
        //GD.Print(GetChildCount());
    }
}
