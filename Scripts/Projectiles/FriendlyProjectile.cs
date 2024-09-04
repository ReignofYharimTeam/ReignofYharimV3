using Godot;
using System;

public partial class FriendlyProjectile : ProjectileBase
{
    [Export] public int damage { get; set; }
    [Export] public float KnockbackX { get; set; }
    [Export] public float KnockbackY { get; set; }
    [Export] public float KnockbackYJump { get; set; }
    [Export] public bool pierces = false;

    //TODO: i need NPC port done before i can manage any of this shit
    public virtual void onNPCHit() { /*...*/ }
}
