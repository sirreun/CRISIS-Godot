using Godot;
using System;
using Godot.Collections;

//[Tool]
public partial class Section : Node2D
{
	[Export]
	public string _Name;
	[Export]
	private _Type type;
	[Export]
	public float TimeStart;
	[Export]
	public bool FollowsASection;
	[Export]
	public Section sectionThatFollows;

	[ExportGroup("Move Camera Properties")]
	private bool moveCamera = false;
	[Export]
	private Camera2D mainCamera;
	[Export]
	private Camera2D cutsceneCamera;
	[Export]
	private Node2D startNode;
	[Export]
	private Node2D cameraEndNode;
	[Export]
	private float cameraSpeed = 1f;

	[ExportGroup("Play Animation Properties")]
	private bool playAnimation = false;
	[Export]
	private AnimatedScript _animatedSprite2D;
	[Export]
	private string animationName;
	[Export]
	private float animationLength = 0f;

	/// Fade In and Out
	//[ExportGroup("Fade In and Out Properties")]
	//[Export]
	private float fadeSpeed = 8f;
	private bool isFading = false;
	private float currentAlpha;
	private float endAlpha;

	public enum _Type
	{
		MoveCamera,
		PlayAnimation,
		FadeIn,
		FadeOut
	}

	public bool IsPlaying = false;

	// change this to optihnally wait not for timer, but end of a section
	public async void Play()
	{
		if (TimeStart > 0)
		{
			await ToSignal(GetTree().CreateTimer(TimeStart), "timeout");
		}
		IsPlaying = true;

		switch (type)
		{
			case _Type.MoveCamera:
				cutsceneCamera.Position = startNode.Position;
				cutsceneCamera.MakeCurrent();
				moveCamera = true;
				break;
			case _Type.PlayAnimation:
				playAnimation = true;
				break;
			case _Type.FadeIn:
				currentAlpha = 1f;
				isFading = true;
				break;
			case _Type.FadeOut:
				currentAlpha = 0f;
				endAlpha = 1f;
				isFading = true;
				break;
		}
	}

	public override void _Process(double delta)
	{
		if (moveCamera)
		{
			MoveCamera(delta);
		}
		else if (playAnimation)
		{
			PlayAnimation();
		}
		else if (isFading)
		{
			Fade(delta);
		}
	}

	
	/// <summary>
	/// Camera is a child to player, so the points need to in coords relative to the player
	/// </summary>
	/// <param name="delta"></param>
	private void MoveCamera(double delta)
	{
		cutsceneCamera.Position = new Vector2(Single.Lerp(cutsceneCamera.Position.X, cameraEndNode.Position.X, (float)delta * cameraSpeed),
											  Single.Lerp(cutsceneCamera.Position.Y, cameraEndNode.Position.Y, (float)delta * cameraSpeed) );
		//GD.Print("set cam pos to " + cutsceneCamera.Position);
		float errorMargin = 2f;

		Vector2 startPoint = new Vector2(cameraEndNode.Position.X - errorMargin,
										 cameraEndNode.Position.Y - errorMargin);
		Vector2 endPoint = new Vector2(cameraEndNode.Position.X + errorMargin,
									   cameraEndNode.Position.Y + errorMargin);

		if (cutsceneCamera.Position.X >= startPoint.X && cutsceneCamera.Position.X <= endPoint.X)
		{
			if (cutsceneCamera.Position.Y >= startPoint.Y && cutsceneCamera.Position.Y <= endPoint.Y)
			{
				//GD.Print(">>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>Camera has stopped moving");
				moveCamera = false;

				PlayFollowingSection();
				IsPlaying = false;
			}
		}
	}

	private async void PlayAnimation()
	{
		//Play animaiton
		playAnimation = false;

		_animatedSprite2D.PlayAnimation(animationName);
		_animatedSprite2D.PlayAnimationScript();

		await ToSignal(GetTree().CreateTimer(animationLength), "timeout");

		PlayFollowingSection();
		IsPlaying = false;
	}

	private void Fade(double delta)
	{
		currentAlpha = Single.Lerp(currentAlpha, endAlpha, (float)delta * fadeSpeed);
		UserInterfaceManager.instance.FadeInOutRect.SetColor(new Color(0, 0, 0, currentAlpha));

		//GD.Print((float)Math.Round((decimal)currentAlpha, 3));

		if ((float)Math.Round((decimal)currentAlpha, 3) == endAlpha)
		{
			isFading = false;

			PlayFollowingSection();
			IsPlaying = false;
		}
	}

	private void PlayFollowingSection()
	{
		if (sectionThatFollows != null)
		{
			sectionThatFollows.Play();
		}
		else
		{
			if (type == _Type.MoveCamera)
			{
				mainCamera.MakeCurrent();
			}
		}
	}
}
