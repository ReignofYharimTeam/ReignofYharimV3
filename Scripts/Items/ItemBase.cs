using Godot;
using System;

public partial class ItemBase
{
    [Export] public string ID;
    [Export] public string ItemName;
    [Export] public string ItemDescription;
    [Export] public bool DespawnAtDistance;
    [Export] public bool AffectedByWorldGravity;
    [Export] public bool SingleStack;
}