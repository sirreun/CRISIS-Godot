using Godot;
using System;

public partial class FirstTutorial : Node2D
{
    private bool tutorialTextNOtShown = true;
    public override void _Process(double delta)
    {
        if (tutorialTextNOtShown)
        {
            tutorialTextNOtShown = false;

            SHowText();
        }
    }

    private async void SHowText()
    {
        await ToSignal(GetTree().CreateTimer(4f), "timeout");
        UserInterfaceManager.instance.ShowUIHints("Use W and S  or  arrow up and down  to move");


        await ToSignal(GetTree().CreateTimer(6f), "timeout");

        UserInterfaceManager.instance.ShowUIHints("Use A and D  or  arrow left and right  to rotate");
    }
}
