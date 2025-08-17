using Godot;
using System;
using System.Threading.Tasks;

public partial class EndScene : Node2D
{
	
	[Export] public float _FirstHintDelay = .5f;
	[Export] public float _HintInterval = 1.0f;
	[Export] public float _HintDisplayDuration = 3.5f;
	
	

	private async void ShowTipsSequence()
	{
		// First hint: "Q and E to turn" with initial delay
		await ToSignal(GetTree().CreateTimer(_FirstHintDelay), SceneTreeTimer.SignalName.Timeout);
		await ShowTipWithFadeOut("Q and E to turn, W and S to Move.\nyou can also use arrow keys");
		
		// Second hint: "made by"
		await ToSignal(GetTree().CreateTimer(_HintInterval), SceneTreeTimer.SignalName.Timeout);
		await ShowTipWithFadeOut("(Drive over dirt or trash to clean it\nthis uses trash storage and cleaning fluid)");
		
		
	}
	
	private async Task ShowTipWithFadeOut(string text)
	{
		// Show the hint (fade in)
		UserInterfaceManager.instance.ShowUIHints(text);
		
		// Display for the specified duration
		await ToSignal(GetTree().CreateTimer(_HintDisplayDuration), SceneTreeTimer.SignalName.Timeout);
		
		// Hide the hint (fade out)
		// Option 1: If your UserInterfaceManager has a HideUIHints method
		UserInterfaceManager.instance.HideUIHints();
		
	 UserInterfaceManager.instance.ShowUIHints("");
	}
}
