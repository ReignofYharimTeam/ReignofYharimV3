using Godot;
using System;

public enum MouseButton { Left, Right }
public enum EquipmentItemType { MeleeItem, RangeItem, MagicItem, AccessoryItem, ArmourItem }

public abstract partial class EquipmentItem : Node
{
    [Export] public Sprite2D weaponSpriteInHand;
    [Export] public EquipmentItemType itemBase;
    [Export] public string ItemName;
    [Export(PropertyHint.MultilineText)] public string ItemDescription;
    [Export] public Texture2D ItemSlotTexture;

    public virtual void onEquip() { /*...*/ }
    public virtual void onUnequip() { /*...*/ }
    public virtual void onUpdate(double Delta) { /*...*/ }
}
