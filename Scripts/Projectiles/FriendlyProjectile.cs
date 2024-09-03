using Godot;
using System;

public partial class FriendlyProjectile : ProjectileBase
{
    [Export] public float damage { get; set; }

	//TODO: i need NPC port done before i can manage any of this shit
    public virtual void onNPCHit() { /*...*/ }
}
