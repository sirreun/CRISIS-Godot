using Godot;
using System;

public partial class InventoryManager : Node2D
{
    public static InventoryManager instance { get; private set; }


    //Inventory:
    [Export]
    public bool HasVacuum = true;
    [Export]
    public bool HasMop = true;
    [Export]
    public bool HasHose = true; // this true?

    public override void _Ready()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            GD.Print("Warning: Already one InventoryManager in the scecne.");
        }
    }

    public void AddItem(string name)
    {
        switch (name)
        {
            case "vacuum":
                HasVacuum = true;
                break;
            case "mop":
                HasMop = true;
                break;
            case "hose":
                HasHose = true;
                break;
            default:
                GD.Print("InventoryManager.cs: Warning: item not recognized.");
                break;
        }
    }

    public void Unload()
    {
        instance = null;
    }
}
