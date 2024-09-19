using Godot;
using System;

public abstract partial class EquipmentItem : Node
{
    [Export] public Sprite2D weaponSpriteInHand;
    [Export] ItemBase itemBase;

    public virtual void onInteraction(bool Success) { /*...*/ }
    public virtual void onAltInteraction(bool Success) { /*...*/ }
    public virtual void onEnemyHit(NPCHitBox hitBox) { /*...*/ }
}
