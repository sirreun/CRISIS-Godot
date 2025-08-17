using Godot;
using System;
using System.Collections.Generic;

public partial class CutSceneManager : Node2D
{

	private bool inACutScene = false;

	private List<CutScene> queue = new List<CutScene>();

	public static CutSceneManager instance { get; private set; }

	public override void _Ready()
	{
		instance = this;
	}

	public override void _Process(double delta)
	{
		if (!inACutScene && queue.Count > 0)
		{
			PlayCutScene(queue[0]);
			queue.RemoveAt(0);
		}
	}

	/// <summary>
	/// Plays the given cutscene if no other cutscene is playing. If a cutscene is playing, it 
	/// returns true;
	/// </summary>
	/// <param name="cutscene"></param>
	/// <returns></returns>
	public void PlayCutScene(CutScene cutscene)
	{
		if (inACutScene)
		{
			GD.Print("CutSceneManager: warning: already playing a cutscene");
			return;
		}

		cutscene.Play();
		inACutScene = true;

		//StopCutScene(cutscene);
	}

	public void QueueCutScene(CutScene cutscene)
	{
		queue.Add(cutscene);
	}

	public void StopCutScene()
	{
		GD.Print(">>>>>>>>>>>>>>>>>>>>>Nolonger in a cutscne");
		inACutScene = false;
	}

	public bool InACutScene()
	{
		return inACutScene;
	}
}
