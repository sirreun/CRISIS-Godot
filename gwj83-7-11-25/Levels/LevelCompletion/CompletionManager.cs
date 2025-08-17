using Godot;
using System;
using System.Collections.Generic;


//TODO: humans need to be accounted for in compeltion percent (OPTIONAL)
public partial class CompletionManager : Node2D
{
	[Export]
	private float requiredScrubbingPercent = 0.98f;
	[Export]
	private Node2D dirtyFloor;
	public int TotalTrashItems;

	public static CompletionManager instance { get; private set; }

	private bool isTrashPickedUp = false;
	private bool isFloorScrubbed = false;
	

	public float CleanerLineWidth;
	public List<Vector2> allDirtCoordinates = new List<Vector2>();
	private int dirtCountRequirement;
	private int currentLevelDirt;
	[Export]
	private int totalHumansInLevel = 0;
	private int numberOfBloodCoordinates = 809;
	//private int numberOfDirtCoordinates = 0;

	private bool completionCutSceneNotPlayed = true;

	public bool loadingLevel = false;

	[Export]
	private AudioStreamPlayer2D levelCompleteAudio;

	[Export]
	private bool debugOverride;

	public override void _Ready()
	{
		if (instance == null)
		{
			instance = this;
		}
		else
		{
			GD.Print("Warning: Already one CompletionManager in the scecne.");
		}


		dirtyFloor.Visible = true;
	}


	/// <summary>
	/// Checks if the current level is complete given new trash collected.
	/// </summary>
	/// <param name="trashCollected"></param>
	/// <returns></returns>
	public bool CheckLevelCompletion(int trashCollected)
	{
		if (trashCollected == TotalTrashItems)
		{
			isTrashPickedUp = true;
		}

		if (isFloorScrubbed && isTrashPickedUp)
		{
			//GD.Print("CheckLevelCompletion1: Level Complete");
			return true;
		}

		return false;
	}

	public bool CheckLevelCompletion()
	{   
		if (debugOverride)
		{
			isFloorScrubbed = true;
			isTrashPickedUp = true;

		}
		if (allDirtCoordinates.Count <= dirtCountRequirement)
		{
			//GD.Print("CheckLevelCompletion2: Level Complete, left less than " + dirtCountRequirement + " pixels of dirt.");

			dirtyFloor.Visible = false;
			isFloorScrubbed = true;
		}

		//GD.Print("floor scrubbed : " + isFloorScrubbed + " trahs picekd up ; " + isTrashPickedUp);

		if (isFloorScrubbed && isTrashPickedUp)
		{
			if (completionCutSceneNotPlayed)
			{
				levelCompleteAudio.Play();
				CutSceneManager.instance.QueueCutScene(Level.information.cutscenes[0]); // NOTE: this only works if the first cutscenen is the completion cutscene
				completionCutSceneNotPlayed = false;
			}
			//GD.Print("CheckLevelCompletion2: Level Complete");
			return true;
		}

		return false;
	}

	/// <summary>
	/// Determines the newly drawn path has cleaned any dirt and if so, removes that 
	/// dirt from the list.
	/// </summary>
	/// <param name="startPoint"></param>
	/// <param name="endPoint"></param>
	public void StoreLineData(Vector2 startPoint, Vector2 endPoint)
	{
		Vector2 newStartPoint = new Vector2(startPoint.X - (CleanerLineWidth / 2),
											startPoint.Y - (CleanerLineWidth / 2));

		Vector2 newEndPoint = new Vector2(endPoint.X + (CleanerLineWidth / 2),
											endPoint.Y + (CleanerLineWidth / 2));
		
		RemoveOverlappingPoints(newStartPoint, newEndPoint);

		CheckLevelCompletion();
	}

	private void RemoveOverlappingPoints(Vector2 startPoint, Vector2 endPoint)
	{
		//GD.Print(allDirtCoordinates.Count);
		int listLength = allDirtCoordinates.Count;
		for (int i = 0; i < listLength; i++)
		{
			if (allDirtCoordinates[i].X >= startPoint.X && allDirtCoordinates[i].X <= endPoint.X)
			{
				if (allDirtCoordinates[i].Y >= startPoint.Y && allDirtCoordinates[i].Y <= endPoint.Y)
				{
					//GD.Print("deleting a dirt coord");
					allDirtCoordinates.RemoveAt(i);
					i--;
					listLength = allDirtCoordinates.Count;

					ResourceManager.instance.UpdateResource(ResourceManager.Resource.CleaningFluid, '-', 1);
				}
			}

		}
	}

	public void AddDirtCoordinate(Vector2 coord)
	{
		//GD.Print("adding coord: " + coord);
		allDirtCoordinates.Add(coord);
		currentLevelDirt++;
	}

	public void SetDirtCoordinates(List<Vector2> dirtCoords)
	{
		allDirtCoordinates = dirtCoords;
	}

	/// <summary>
	///  Called by DirtyFloorTileLayer.cs
	/// </summary>
	/// <param name="count"></param>
	public void CalculateRequiredDirtCleaned(int count)
	{
		currentLevelDirt = count;
		int totalLevelDirt = count + (totalHumansInLevel * numberOfBloodCoordinates);
		dirtCountRequirement = (int)Mathf.Floor(totalLevelDirt * (1 - requiredScrubbingPercent));
	}

	public float CalculateLevelCleanedPercent()
	{
		float dirtCleaned = currentLevelDirt - allDirtCoordinates.Count;
		//GD.Print(dirtCleaned + " of " + currentLevelDirt + " cleaned.");
		dirtCleaned = dirtCleaned / (currentLevelDirt * requiredScrubbingPercent);

		float totalTrashCollected = ( ResourceManager.instance.TotalTrashCount() + ResourceManager.instance.TotalWallStainCount() )
									/ (float)TotalTrashItems;

		//GD.Print(totalTrashCollected + " of " + TotalTrashItems + " trash collected");

		CheckLevelCompletion();

		return (dirtCleaned + totalTrashCollected) / 2f;
	}

	public void Unload()
	{
		instance = null;
	}
}
