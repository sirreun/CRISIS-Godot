using Godot;
using System;

public partial class CutScene : Node2D
{
	[Export]
	public string _Name;
	[Export]
	private Section[] sections;

	private bool isPlaying = false;

	public void Play()
	{
		isPlaying = true;
		foreach (Section section in sections)
		{
			if (section.FollowsASection)
			{
				continue;
			}
			section.Play();
		}
	}

	public override void _Process(double delta)
	{
		if (isPlaying)
		{
			foreach (Section section in sections)
			{
				if (section.IsPlaying)
				{
					//GD.Print("CutScebe: scene is playign");
					return;
				}
			}

			CutSceneManager.instance.StopCutScene();
			isPlaying = false;
		}
		
	}
}
