using Godot;
using System;

public partial class ResourceManager : Node2D
{
	[Export]
	private int maxTrashCapacity = 5;
	[Export]
	public int maxFluidCapacity = 3000;
	
	private int pixelCleanedPerUnitFluid = 1;

	public bool UITrashSignal = false;
	public bool UIFluidSignal = false;

	public bool TutorialSignal = false; // only used in level 1


	private ResourceCounter trashCounter;
	private ResourceCounter fluidCounter;
	private ResourceCounter wallStainCounter;

	private int totalTrashCollected = 0;

	[Export]
	private AudioStreamPlayer2D[] pickUpTrashAudio;


	public static ResourceManager instance {  get; private set; }

	public enum Resource 
	{
		Trash,
		CleaningFluid,
		WallStain
	}

	public override void _Ready()
	{
		if (instance == null)
		{
			instance = this;
		}
		else
		{
			GD.Print("Warning: Already one ResourceManager in the scecne.");
		}

		InitializeCounters();
		//GD.Randomize();
	}

	private void InitializeCounters()
	{
		trashCounter = new ResourceCounter(0, maxTrashCapacity);
		fluidCounter = new ResourceCounter(maxFluidCapacity, maxFluidCapacity);
		wallStainCounter = new ResourceCounter(0, 1000); 
	}

	private void PlayTrashAudio()
	{
		float randomInt = (int)GD.RandRange(0f, 119f);
		if (randomInt % 2 == 0)
		{
			pickUpTrashAudio[0].Play();
		}
		else
		{
			pickUpTrashAudio[1].Play();
		}
	}

	/// <summary>
	/// Updates the resource counter in the ResourceManager. Add a sign (+ or -) to increment the resource, 
	/// otherwise the resource amount will be overridden.
	/// </summary>
	/// <param name="resource"></param>
	/// <param name="sign"></param>
	/// <param name="amount"></param>
	public bool UpdateResource(Resource resource, char sign, int amount)
	{
		if (amount < 0)
		{
			GD.Print("ERROR UpdateResource: amount can't be less than zero.");
			return false;
		}

		switch (sign)
		{
			case '+':
				break;
			case '-':
				amount *= -1;
				break;
			default:
				GD.Print("ERROR UpdateResource: Only + and - can be input for sign");
				return false;
		}

		switch (resource)
		{
			case Resource.Trash:
				if (VerifyResourceUpdate(trashCounter, amount))
				{
					//if (!pickUpTrashAudio.Playing)
					//{
					//pickUpTrashAudio.Play();
					//}
					PlayTrashAudio();

					trashCounter.Count += amount;
					totalTrashCollected += amount; // check for level completion
					CompletionManager.instance.CheckLevelCompletion(totalTrashCollected);

					return true;
				}
				else
				{
					// Signal UI
					//GD.Print("signaling trash ui");
					TutorialSignal = true;
					UITrashSignal = true;
				}
				return false;

			case Resource.CleaningFluid:
				if (VerifyResourceUpdate(fluidCounter, amount))
				{
					fluidCounter.Count += amount * pixelCleanedPerUnitFluid;
					//GD.Print("UpdateResource: You have " + fluidCounter.Count + " cleaning fluid");
					return true;
				}
				else
				{
					//GD.Print("signaling lfuid UI");
					//Signal UI
					TutorialSignal = true;
					UIFluidSignal = true;
				}

				return false;

			case Resource.WallStain:
				totalTrashCollected += amount;
				wallStainCounter.Count += amount;
				CompletionManager.instance.CheckLevelCompletion(totalTrashCollected);
				return true;
		}

		return false;
	}

	public bool UpdateResource(Resource resource, int amount)
	{
		if (amount < 0)
		{
			GD.Print("ERROR UpdateResource: amount can't be less than zero.");
			return false;
		}

		switch (resource)
		{
			case Resource.Trash:
				if (trashCounter.Capacity >= amount)
				{
					trashCounter.Count = amount;
					return true;
				}
				return false;

			case Resource.CleaningFluid:
				if (fluidCounter.Capacity >= amount)
				{
					fluidCounter.Count = amount;
					return true;
				}
				return false;

			case Resource.WallStain:
				if (wallStainCounter.Capacity >= amount)
				{
					wallStainCounter.Count = amount;
					return true;
				}
				return false;
		}

		return false;
	}

	/// <summary>
	/// If the new resource count goes over the max count, returns false. Otherwise,
	/// returns true;
	/// </summary>
	/// <returns></returns>
	private bool VerifyResourceUpdate(ResourceCounter resource, int amount)
	{
		if (resource.Count + amount > resource.Capacity)
		{
			return false;
		}
		else if (resource.Count + amount < 0)
		{
			return false;
		}

		return true;
	}

	/// <summary>
	/// Sends a signal to the UI when there is a resource that is overused.
	/// Ex. Trash meter is full or out of cleaning liquid.
	/// Once the signal is read, resets the signal.
	/// </summary>
	/// <param name="resource"></param>
	/// <returns></returns>
	public bool ResourceOverUsed(Resource resource)
	{
		switch (resource)
		{
			case Resource.Trash:
				if (UITrashSignal)
				{
					UITrashSignal = false;
					return true;
				}
				break;
			case Resource.CleaningFluid:
				if (UIFluidSignal)
				{
					//GD.Print("sending lfuid signal");
					UIFluidSignal = false;
					return true;
				}
				break;
		}

		return false;
	}
	
	/// <summary>
	/// Number of trash the player has
	/// </summary>
	/// <returns></returns>
	public int TrashCount()
	{
		return trashCounter.Count;
	}

	/// <summary>
	/// Total number of trash the player has picked up
	/// </summary>
	/// <returns></returns>
	public int TotalTrashCount()
	{
		return totalTrashCollected;
	}

	public int TotalTrashCapacity()
	{
		return trashCounter.Capacity;
	}

	public int FluidCount()
	{
		return fluidCounter.Count;
	}

	public int TotalFluidCapacity()
	{
		return fluidCounter.Capacity;
	}

	public int TotalWallStainCount()
	{
		return wallStainCounter.Count;
	}

	public bool HasCleaningFluid()
	{
		if (fluidCounter.Count > 0)
		{
			return true;
		}
		return false;
	}

	public void Unload()
	{
		instance = null;
	}
}

public class ResourceCounter 
{
	public int Count;
	public int Capacity;

	public ResourceCounter(int count, int capacity)
	{
		Count = count;
		Capacity = capacity;
	}
}
