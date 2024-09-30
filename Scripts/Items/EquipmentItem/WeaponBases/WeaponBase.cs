using Godot;
using System;

public abstract partial class WeaponBase : EquipmentItem
{
    [Export] public float Damage;
    [Export] public float XKB;
    [Export] public float YKB;
    [Export] public float YKBUp;
    [Export] public bool HasAltInteraction;
    [Export] public bool HoldToUse;
    public bool Attacking = false;
    
    public virtual void onInteractionJustPressed() { /*...*/ }
    public virtual void onAltInteractionJustPressed() { /*...*/ }
    public virtual void onInteractionKeyDown() { /*...*/ }
    public virtual void onAltInteractionKeyDown() { /*...*/ }
    public virtual void onInteractionKeyRelease() { /*...*/ }
    public virtual void onAltInteractionKeyRelease() { /*...*/ }

    public int ReturnDamageValue(float Multiplier)
    {
        return Mathf.FloorToInt(Mathf.FloorToInt(Damage * Multiplier * GameManager.playerScript.damageMultiplier));
    }
}
