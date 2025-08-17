using Godot;
using System;

public partial class UserInterfaceManager : Control
{
	[Export]
	public ColorRect FadeInOutRect;

	[Export]
	private Label interactionText;

	[Export]
	private Label uiHintsText;

	[Export]
	public UICounter cleaningFluidUI;

	[Export]
	private Control BottomRightUI;

	[Export]
	private Control BottomLeftUI;

	[Export]
	private Control TopRightUI;

	[Export]
	private Control TopLeftUI;


	private bool uiHintIsVisible = false;

	public static UserInterfaceManager instance { get; private set; }

	public override void _Ready()
	{
		if (instance == null)
		{
			instance = this;
		}
		else
		{
			GD.Print("Warning: Already one UserInterfaceManager in the scecne.");
		}

		interactionText.Visible = false;
		uiHintsText.Visible = false;
	}

	public void ShowInteractionText(string text)
	{
		interactionText.Text = text;
		interactionText.Visible = true;
	}

	public void HideInteractionText()
	{
		interactionText.Visible = false;
	}

	public void ShowUIHints(string text)
	{
		uiHintsText.Text = text;
		uiHintsText.Visible = true;
		HideUIHint();
		uiHintIsVisible = true;
	}

	private async void HideUIHint()
	{
		await ToSignal(GetTree().CreateTimer(3f), "timeout");
		uiHintsText.Visible = false;
		uiHintIsVisible = false;
	}

	public async void HideUIHints()
	{
		await ToSignal(GetTree().CreateTimer(3f), "timeout");
		uiHintsText.Visible = false;
		uiHintIsVisible = false;
	}

	public bool UIHintIsVisible()
	{
		//GD.Print(uiHintIsVisible);
		return uiHintIsVisible;
	}

	public void HideHUD()
	{

		BottomRightUI.Visible = false;

		BottomLeftUI.Visible = false;

		TopRightUI.Visible = false;

		TopLeftUI.Visible = false;
	}

}
