using Godot;
using System;

public enum Interactions { Normal, Alternative }
public enum EquipmentItemTypes { MeleeItem, RangeItem, MagicItem, AccessoryItem, ArmourItem }

public abstract partial class EquipmentItem
{
    [Export] public Sprite2D weaponSpriteInHand;
    [Export] public EquipmentItemTypes equipmentType { get; private set; }
    [Export] public string ItemName;
    [Export(PropertyHint.MultilineText)] public string ItemDescription;
    [Export] public Texture2D ItemSlotTexture;

    public virtual void onEquip() { /*...*/ }
    public virtual void onUnequip() { /*...*/ }
}
