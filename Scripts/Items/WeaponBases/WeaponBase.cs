using Godot;
using System;

public abstract partial class WeaponBase : EquipmentItem
{
    [Export] public float Damage;
    [Export] public float XKB;
    [Export] public float YKB;
    [Export] public float YKBUp;
    [Export] public bool HasAltInteraction;
    [Export] public bool Attacking;
    [Export] public bool HoldToUse;
    
    [Export] public Node2D Handle;

    public virtual void onInteraction(bool Success) { /*...*/ }
    public virtual void onAltInteraction(bool Success) { /*...*/ }
    public virtual void onEnemyHit(NPCHitBox hitBox) { /*...*/ }
}
