using Godot;
using System;
using System.Threading.Tasks;

public partial class EndScene : Node2D
{
	
	[Export] public float FirstHintDelay = .5f;
	[Export] public float HintInterval = 1.0f;
	[Export] public float HintDisplayDuration = 3.5f;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		InitializeEndScene();
	}
	
	private void InitializeEndScene()
	{
		UserInterfaceManager.instance.HideHUD();
		ShowHintsSequence();
	}
	
	private async void ShowHintsSequence()
	{
		// First hint: "Thanks for playing!" with initial delay
		await ToSignal(GetTree().CreateTimer(FirstHintDelay), SceneTreeTimer.SignalName.Timeout);
		await ShowHintWithFadeOut("Thanks for playing!");
		
		// Second hint: "made by"
		await ToSignal(GetTree().CreateTimer(HintInterval), SceneTreeTimer.SignalName.Timeout);
		await ShowHintWithFadeOut("made by");
		
		// Third hint: First editable credit
		await ToSignal(GetTree().CreateTimer(HintInterval), SceneTreeTimer.SignalName.Timeout);
		await ShowHintWithFadeOut("Programmers:\n\tSirreun\n\tExtendoWeasel");
		
		// Fourth hint: Second editable credit
		await ToSignal(GetTree().CreateTimer(HintInterval), SceneTreeTimer.SignalName.Timeout);
		await ShowHintWithFadeOut("Art Direction/Assets:\n\tAcedotspade\n\tExtendoWeasel");
		
		await ToSignal(GetTree().CreateTimer(HintInterval), SceneTreeTimer.SignalName.Timeout);
		GD.Print("LoadLastLevel");
		LevelLoader.instance.ChangeLevel();
		
	}
	
	private async Task ShowHintWithFadeOut(string text)
	{
		// Show the hint (fade in)
		UserInterfaceManager.instance.ShowUIHints(text);
		
		// Display for the specified duration
		await ToSignal(GetTree().CreateTimer(HintDisplayDuration), SceneTreeTimer.SignalName.Timeout);
		
		// Hide the hint (fade out)
		// Option 1: If your UserInterfaceManager has a HideUIHints method
		UserInterfaceManager.instance.HideUIHints();
		
		// Option 2: If you need to show empty text to clear
		// UserInterfaceManager.instance.ShowUIHints("");
	}
}
