using Godot;
using System;

public partial class DebugKillHumanInteraction : Area2D
{
    [Export]
    private Human[] humans; 
    private bool isInteractable = false;
    private bool hasKilled = false;

    public void OnBodyEntered(Node2D body)
    {
        if (body.GetClass() == "CharacterBody2D")
        {
            if (!hasKilled)
            {
                isInteractable = true;
                hasKilled = false;
            }
            //UserInterfaceManager.instance.ShowInteractionText("[E]  interact");
        }
    }

    public void OnBodyExited(Node2D body)
    {
        if (body.GetClass() == "CharacterBody2D")
        {
            //isInteractable = false;
            //UserInterfaceManager.instance.HideInteractionText();
        }
    }

    public override void _Process(double delta)
    {
        if (isInteractable)
        {
            foreach (Human human in humans)
            {

                human.Kill();
            }
            isInteractable = false;
        }
    }
}
