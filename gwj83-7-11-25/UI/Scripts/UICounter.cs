using Godot;
using System;

public partial class UICounter : Panel
{
	[Export]
	private float animationSpeed = 36f;
	[Export]
	private int resourceStartValue = 0; // 3000 for fluid

	[Export]
	public bool IsResourceBar = true;

	[Export]
	private float offsetTopMax = 11f;
	[Export]
	private float offsetTopMin = 70f;
	[ExportGroup("Resource Bar Variables")]
	[Export]
	private ResourceManager.Resource resource;

	private float currentResourcePercent = 1f;
	private float previousResourcePercent = 1f; // for lerp!

	private float animationOffset;
	private float animationOffsetEnd;
	private bool isAnimating = false;

	[Export]
	private float rotationMax = 0.05f; // 10 degrees
	private float currentRotation = 0f;
	private float endRotation;
	[Export]
	public Panel UIBar;
	private int wiggleCount = 0;
	private int numberOfWiggles = 5;
	[Export]
	private float wiggleTime = 120f;
	private bool isWiggleAnimating = false;

	[Export]
	private AudioStreamPlayer2D uiWiggleAudio;

	public override void _Ready()
	{
		float denominator = resourceStartValue;
		if (resourceStartValue == 0)
		{
			denominator = 1f;
		}
		currentResourcePercent = (float)resourceStartValue / denominator;
		previousResourcePercent = (float)resourceStartValue / denominator;

		//Change offset to match currentResourcePercent
		//GD.Print(ResourcePercentToOffset(0));
		//GD.Print(OffsetToResourcePercent(70f));
		if (IsResourceBar)
		{
			OffsetTop = ResourcePercentToOffset(currentResourcePercent);
		}
		else
		{
			OffsetLeft = ResourcePercentToOffset(currentResourcePercent);
		}
		
	}

	public override void _Process(double delta)
	{
		if (IsResourceBar)
		{
			UpdateResourceBar(delta);
		}
		else
		{
			currentResourcePercent = CompletionManager.instance.CalculateLevelCleanedPercent();
			//GD.Print(currentResourcePercent + "% cleaned");

			if (currentResourcePercent != previousResourcePercent)
			{
				animationOffset = ResourcePercentToOffset(previousResourcePercent);
				animationOffsetEnd = ResourcePercentToOffset(currentResourcePercent);

				AnimateCompletionChange(delta);
				isAnimating = true;
			}
			else if (isAnimating)
			{
				AnimateCompletionChange(delta);
			}

			previousResourcePercent = currentResourcePercent;
		}
	}

	private void AnimateCompletionChange(double delta)
	{
		animationOffset = Single.Lerp(animationOffset, animationOffsetEnd, (float)delta * animationSpeed);
		OffsetLeft = animationOffset;

		if (animationOffset == animationOffsetEnd)
		{
			isAnimating = false;
		}
	}

	private void UpdateResourceBar(double delta)
	{
		UpdateCurrentResourcePercent();

		if (currentResourcePercent != previousResourcePercent)
		{
			animationOffset = ResourcePercentToOffset(previousResourcePercent);
			animationOffsetEnd = ResourcePercentToOffset(currentResourcePercent);

			AnimateResourceChange(delta);
			isAnimating = true;
		}
		else if (isAnimating)
		{
			AnimateResourceChange(delta);
		}

		previousResourcePercent = currentResourcePercent;

		if (ResourceManager.instance.ResourceOverUsed(resource) && !isWiggleAnimating)
		{
			currentRotation = 0f;
			endRotation = rotationMax;
			wiggleCount = 0;

			isWiggleAnimating = true;
			AnimateResourceOverUsed(delta);

			if (!uiWiggleAudio.Playing)
			{
				uiWiggleAudio.Play();
			}
		}
		else if (isWiggleAnimating)
		{
			AnimateResourceOverUsed(delta);

			if (!uiWiggleAudio.Playing)
			{
				uiWiggleAudio.Play();
			}
		}
		else
		{
			uiWiggleAudio.Stop();
		}
	}

	public void FluidUIWiggle()
	{
		currentRotation = 0f;
		endRotation = rotationMax;
		wiggleCount = 0;

		isWiggleAnimating = true;
		AnimateResourceOverUsed(0f);
	}

	private float ResourcePercentToOffset(float percent)
	{
		float mult = offsetTopMax - offsetTopMin;
		return (percent * mult) + offsetTopMin;
	}

	private float OffsetToResourcePercent(float offset)
	{
		float div = offsetTopMin - offsetTopMax;
		return (offset - offsetTopMin) / div;
	}

	private void UpdateCurrentResourcePercent()
	{
		int totalCapacity = 0;
		int count = 0;

		switch (resource)
		{
			case ResourceManager.Resource.Trash:
				totalCapacity = ResourceManager.instance.TotalTrashCapacity();
				count = ResourceManager.instance.TrashCount();

				break;
			case ResourceManager.Resource.CleaningFluid:
				totalCapacity = ResourceManager.instance.TotalFluidCapacity();
				count = ResourceManager.instance.FluidCount();

				break;
		}

		currentResourcePercent = (float)count / (float)totalCapacity;
	}

	private void AnimateResourceChange(double delta)
	{
		animationOffset = Single.Lerp(animationOffset, animationOffsetEnd, (float)delta * animationSpeed);
		OffsetTop = animationOffset;

		if (animationOffset == animationOffsetEnd)
		{
			isAnimating = false;
		}
	}

	private void AnimateResourceOverUsed(double delta)
	{
		currentRotation = Single.Lerp(currentRotation, endRotation, (float)delta * wiggleTime);
		UIBar.Rotation = currentRotation;

		if (currentRotation == endRotation)
		{
			if (wiggleCount == numberOfWiggles)
			{
				isWiggleAnimating = false;
			}
			else
			{
				//GD.Print("number of wiggle " + wiggleCount);
				wiggleCount++;

				ToggleEndRotation();
			}
		}
	}

	private void ToggleEndRotation()
	{
		if (wiggleCount + 1 == numberOfWiggles)
		{
			endRotation = 0;
		}
		else
		{
			endRotation *= -1;
		}
	}
}
