using Godot;
using System;

public enum ItemType
{
    Material,
    Ingredient,
    KeyItem
}

public partial class ItemBase : Resource
{
    [Export] public string ItemName;
    [Export] public ItemType itemType;
    [Export(PropertyHint.MultilineText)] public string ItemDescription;
    [Export] public bool DespawnAtDistance;
    [Export] public bool AffectedByWorldGravity;
    [Export] public bool SingleStack;
    [Export] public Texture2D ItemSlotTexture;
}