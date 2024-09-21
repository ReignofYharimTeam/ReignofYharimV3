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

    public virtual void onInteractionJustPressed() { /*...*/ }
    public virtual void onAltInteractionJustPressed() { /*...*/ }
    public virtual void onInteractionKeyDown() { /*...*/ }
    public virtual void onAltInteractionKeyDown() { /*...*/ }
    public virtual void onInteractionKeyRelease() { /*...*/ }
    public virtual void onAltInteractionKeyRelease() { /*...*/ }
    public virtual void onEnemyHit(NPCHitBox hitBox) { /*...*/ }
}
