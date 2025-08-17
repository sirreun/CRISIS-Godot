using Godot;
using System;

public partial class LevelLoader : Node2D
{
	[Export]
	private PackedScene[] levels;
	[Export]
	public int currentLevel = 0;
	[Export]
	public CutScene FadeIn;
	[Export]
	public CutScene FadeOut;
	[Export]
	private float sceneLoadTimer = 1f;
	private bool firstFrame = true;
	private bool managersUnloaded = false;

	[Export]
	private AudioStreamPlayer2D mainMenuAudio;
	[Export]
	private AudioStreamPlayer2D levelOneAudio;
	[Export]
	private AudioStreamPlayer2D levelRatAudio;
	[Export]
	private AudioStreamPlayer2D levelTwoAudio;
	[Export]
	private AudioStreamPlayer2D LevelThreeAudio;
	[Export]
	private AudioStreamPlayer2D endAudio;
	[Export]
	private AudioStreamPlayer2D ambienceAudio;


	public static LevelLoader instance { get; private set; }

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

		/// Put in first scene as main scene or something
		/// GetTree().ChangeSceneToPacked(levels[currentLevel]);
		GD.Print("loading scene " + currentLevel);
		SwitchLevelAudio();
	}


	public void SwitchLevelAudio()
	{
		switch (currentLevel)
		{
			case 0:
				// Main Menu
				endAudio.Stop();
				mainMenuAudio.Play();
				ambienceAudio.Play();
				break;
			case 1:
				// Level 1
				mainMenuAudio.Stop();
				levelOneAudio.Play();

				break;
			case 2:
				// Level 1.5
				levelOneAudio.Stop();
				PlayLevelRatAudio();

				break;
			case 3:
				// Level 2
				levelRatAudio.Stop();
				levelTwoAudio.Play();

				break;
			case 4:
				// Level 3
				levelTwoAudio.Stop();
				LevelThreeAudio.Play();
				
				break;
			case 5:
				// Level End Scene and Credit
				ambienceAudio.Stop();
				LevelThreeAudio.Stop();
				endAudio.Play();

				break;
		}
	}

	public async void PlayLevelRatAudio()
	{
		await ToSignal(GetTree().CreateTimer(4.2f), "timeout");
		GD.Print("playing level rat audio");
		levelRatAudio.Play();
	}

	public override void _Process(double delta)
	{
		if (firstFrame)
		{
			//GD.Print("fading in");
			CutSceneManager.instance.QueueCutScene(FadeIn);
			firstFrame = false;
		}
	}

	public void ChangeLevel()
	{
		// call fade in fade out...
		//GD.Print("Fade Out");
		FadeOut.Play(); // this will not stop the player from moving
		currentLevel++;

		UnloadLevel();
		
	}

	/// <summary>
	/// Determines the load times, and lines up the fade out to when the level is
	/// loaded so there isn't a sneak peak of the next level before the
	/// fade in.
	/// </summary>
	private async void UnloadLevel()
	{
		// delete all the managers so they don't override the new ones for the next level
		//ResourceManager.instance.Unload();
		//CompletionManager.instance.Unload();
		//InventoryManager.instance.Unload();
		//RatManager.instance.Unload();
		//Level.information.Unload();

		ResourceManager.instance.QueueFree();
		CompletionManager.instance.QueueFree();
		InventoryManager.instance.QueueFree();
		RatManager.instance.QueueFree();
		Level.information.QueueFree();


		if (currentLevel < levels.Length)
		{
			GD.Print("loading scene " + currentLevel);
			ResourceManager.instance.Unload();
			CompletionManager.instance.Unload();
			InventoryManager.instance.Unload();
			RatManager.instance.Unload();
			Level.information.Unload();

			await ToSignal(GetTree().CreateTimer(1f), "timeout");
			GetTree().ChangeSceneToPacked(levels[currentLevel]);
			SwitchLevelAudio();
		}
		else
		{
			GD.Print("LevelLoader.cs: last level");
			// fade to black and thats it, end of the game, may change later
		}
	}
}
