using Godot;
using System;

public partial class HoseParticles : GpuParticles2D
{
	[Export]
	private float fluidConsumptionRate = 10.0f; // Units of fluid consumed per second

	[Export]
	private AudioStreamPlayer2D hoseAudio;
    [Export]
    private AudioStreamPlayer2D outOfFluidAudio;

    private float timeSinceLastConsumption = 0.0f;
	private float consumptionInterval = 0.1f; // Consume fluid every 0.1 seconds
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Emitting = false;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (Input.IsActionPressed("use_tool") == true && InventoryManager.instance.HasHose)
		{
			// Check if we have cleaning fluid available
			if (ResourceManager.instance != null && ResourceManager.instance.HasCleaningFluid())
			{
				Emitting = true;

				if (!hoseAudio.Playing)
				{
					hoseAudio.Play();
				}
				
				// Consume fluid over time while emitting
				timeSinceLastConsumption += (float)delta;
				
				if (timeSinceLastConsumption >= consumptionInterval)
				{
					// Calculate how much fluid to consume based on time elapsed
					int fluidToConsume = Mathf.RoundToInt(fluidConsumptionRate * timeSinceLastConsumption);
					
					// Try to consume the fluid
					bool success = ResourceManager.instance.UpdateResource(
						ResourceManager.Resource.CleaningFluid, 
						'-', 
						fluidToConsume
					);
					
					// If we successfully consumed fluid, reset the timer
					if (success)
					{
						timeSinceLastConsumption = 0.0f;
					}
					else
					{
						// No more fluid available, stop emitting
						Emitting = false;
                        hoseAudio.Stop();
                        if (!outOfFluidAudio.Playing)
                        {
                            outOfFluidAudio.Play();
                        }
                    }
				}
			}
			else if (!ResourceManager.instance.HasCleaningFluid())
			{
                if (!outOfFluidAudio.Playing)
                {
                    outOfFluidAudio.Play();
                }

                hoseAudio.Stop();
                Emitting = false;
            }
			else
			{
				// No fluid available, stop emitting
				if (!outOfFluidAudio.Playing)
				{
                    outOfFluidAudio.Play();
                }

                hoseAudio.Stop();
                Emitting = false;
			}
		}
		else
		{
            hoseAudio.Stop();
            outOfFluidAudio.Stop();
            Emitting = false;
			timeSinceLastConsumption = 0.0f; // Reset timer when not using tool
		}
	}
}
