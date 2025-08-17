using Godot;
using System;

public partial class HoseItem : Area2D
{

    private Vector2 currentPosition;
    [Export]
    private float offset = 2f;
    [Export]
    private float animationSpeed = 1.0f;

    private Vector2 endPosition;

    private void PickUpItem()
    {
        QueueFree();
    }

    public void OnBodyEntered(Node2D body)
    {
        InventoryManager.instance.AddItem("hose");
        PickUpItem();
        UserInterfaceManager.instance.ShowUIHints(
            "Press [Space] to use the hose");
    }
}
