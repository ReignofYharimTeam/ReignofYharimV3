using Godot;
using System;

public enum ItemType
{
    Material,
    Ingredient,
    KeyItem
}

public abstract class ItemBase
{
    [Export] public string ID;
    [Export] public string ItemName;
    [Export] public ItemType itemType;
    [Export(PropertyHint.MultilineText)] public string ItemDescription;
    [Export] public bool DespawnAtDistance;
    [Export] public bool AffectedByWorldGravity;
    [Export] public bool SingleStack;
    [Export] public TextureRect ItemSlotTexture;
}