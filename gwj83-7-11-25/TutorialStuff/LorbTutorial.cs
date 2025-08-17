using Godot;
using System;

public partial class LorbTutorial : Node2D
{
    private bool tutorialHasPlayed = false;
    [Export]
    private CutScene cutscene;

    public override void _Process(double delta)
    {
        //GD.Print("tutoriAL PLAYED: " + tutorialHasPlayed + 
        //", resouirce signal: " + ResourceManager.instance.TutorialSignal);
        //GD.Print(CutSceneManager.instance.InACutScene());

        if (!tutorialHasPlayed && ResourceManager.instance.TutorialSignal == true) 
        {
            UserInterfaceManager.instance.ShowUIHints("Go to LORB to empty trash and refill on cleaning fluid");
            CutSceneManager.instance.PlayCutScene(cutscene);
            tutorialHasPlayed = true;
        }
    }
}