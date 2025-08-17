using Godot;
using System;
using System.Collections.Generic;

public partial class Cleaner : Node2D
{
	[Export]
	private CharacterBody2D _player;
	[Export]
	private Node2D cleanTileFloor;
	[Export]
	public float lineWidth = 17f;

	private Vector2 previousPosition;
	private List<(Vector2, Vector2)> lines = new List<(Vector2, Vector2)>();
	private List<(Vector2, Vector2)> tempLines = new List<(Vector2, Vector2)>();

	private bool linesDrawn = false;

	[Export]
	private AudioStreamPlayer2D outOfCleanerAudio;


	public override void _Ready()
	{
		previousPosition = _player.Position;
		cleanTileFloor.Visible = false;
		CompletionManager.instance.CleanerLineWidth = lineWidth;
	}

	public override void _Process(double delta)
	{
		if (previousPosition != _player.Position)
		{
			QueueRedraw(); /// Queues the _Draw function to be called

			if (linesDrawn)
			{
				cleanTileFloor.Visible = true;
			}
		}

		previousPosition = _player.Position;
	}

	/// <summary>
	/// Draws a clean trail behind the player.
	/// </summary>
	public override void _Draw()
	{
		/// Can't clean if robot has no cleaning fluid
		if (ResourceManager.instance.HasCleaningFluid())
		{
			lines.Add((previousPosition, _player.Position)); //TODO: check, there might be an error here.. maybe has to do with having 
																// rectangle with past three points...
		}
		else
		{
			tempLines.Add((previousPosition, _player.Position));

			if (tempLines.Count > 3)
			{
				for (int i = 0; i < tempLines.Count - 3; i++)
				{
					//GD.Print("sudio playing: " + outOfCleanerAudio.Playing + "woudl clena: " + WouldClean(tempLines[i].Item1, tempLines[i + 3].Item2));
					if (!outOfCleanerAudio.Playing && WouldClean(tempLines[i].Item1, tempLines[i + 3].Item2))
					{
						UserInterfaceManager.instance.cleaningFluidUI.FluidUIWiggle();
						outOfCleanerAudio.Play();
						//GD.Print("Cleaner.cs: You have no cleaning fluid!");
					}
				}

			}

			if (tempLines.Count > 20)
			{
				tempLines.RemoveAt(0);
			}
			//GD.Print("Cleaner.cs: You have no cleaning fluid!");
		}


		if (lines.Count > 3)
		{
			for (int i = 0; i < lines.Count - 3; i++)
			{
				linesDrawn = true;
				DrawLine(lines[i].Item1, lines[i + 3].Item2, new Color(0, 0, 0, 1), lineWidth);

				if (i == lines.Count - 4)
				{
					/// Sends the most recently drawn line to update the completion manager
					CompletionManager.instance.StoreLineData(lines[i].Item1, lines[i + 3].Item2);
				}
			}

		}
	}
	public bool WouldClean(Vector2 startPoint, Vector2 endPoint)
	{

		float CleanerLineWidth = lineWidth;
		Vector2 newStartPoint = new Vector2(startPoint.X - (CleanerLineWidth / 2),
											startPoint.Y - (CleanerLineWidth / 2));

		Vector2 newEndPoint = new Vector2(endPoint.X + (CleanerLineWidth / 2),
											endPoint.Y + (CleanerLineWidth / 2));

		int listLength = CompletionManager.instance.allDirtCoordinates.Count;
		List<Vector2> allDirtCoordinates = CompletionManager.instance.allDirtCoordinates;
		for (int i = 0; i < listLength; i++)
		{
			if (allDirtCoordinates[i].X >= startPoint.X && allDirtCoordinates[i].X <= endPoint.X)
			{
				if (allDirtCoordinates[i].Y >= startPoint.Y && allDirtCoordinates[i].Y <= endPoint.Y)
				{
					//GD.Print("would clean this");
					return true;
				}
			}

		}

		return false;
	}
}
