using Godot;
using System;

public partial class RatTutorial : Node2D
{
    [Export]
    private Rat rat;
    [Export]
    private AudioStreamPlayer2D ratIntroAudio;
    [Export]
    private float waitUntilTimeToPlayIntroAudio = 0.8f;

    private bool cutscenePlayed = false;
    private int timesHintShown = 0;

    public override void _Process(double delta)
    {
        if (!cutscenePlayed)
        {
            //GD.Print("playerin cutscne");
            CutSceneManager.instance.QueueCutScene(Level.information.cutscenes[1]);
            PlayRatIntroAudio();
            cutscenePlayed = true;
        }

        if (rat.IsStunned() && !UserInterfaceManager.instance.UIHintIsVisible() && InventoryManager.instance.HasHose)
        {
            //GD.Print("show Ui");
            if (timesHintShown > 3)
            {
                timesHintShown++;
                return;
            }
            UserInterfaceManager.instance.ShowUIHints("Rat is stunned! Consume it!");
            timesHintShown++;
        }

    }

    private async void PlayRatIntroAudio()
    {
        await ToSignal(GetTree().CreateTimer(waitUntilTimeToPlayIntroAudio), "timeout");
        ratIntroAudio.Play();
    }

    public void OnBodyEntered(Node2D body)
    {
        UserInterfaceManager.instance.ShowUIHints("Use the hose to clean the wall stains");

    }


}
