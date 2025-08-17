using Godot;
using System;

public partial class TrashItem : Area2D
{
	private void PickUpItem()
	{
		//GD.Print("Deleting this object");
		QueueFree();
	}

	public void OnBodyEntered(Node2D body)
	{
		if (ResourceManager.instance.UpdateResource(ResourceManager.Resource.Trash, '+', 1))
		{
			PickUpItem();
			//GD.Print(ResourceManager.instance.TrashCount() + " trash items picked up.");
		}
		else
		{
			//GD.Print("Trash Capacity Max");
		}
	}
}
