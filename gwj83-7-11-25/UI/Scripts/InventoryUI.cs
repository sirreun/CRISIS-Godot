using Godot;
using System;

public partial class InventoryUI : GridContainer
{
	[Export]
	private TextureRect hose;

	public override void _Process(double delta)
	{
		if (InventoryManager.instance.HasHose)
		{
			hose.Visible = true;
		}
		else
		{
			hose.Visible = false;
		}
	}
}
