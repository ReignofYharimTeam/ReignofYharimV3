using Godot;
using System;

public partial class EnemyProjectile : ProjectileBase
{
	[Export] public int damage { get; set; }
    [Export] public float KnockbackX { get; set; }
    [Export] public float KnockbackY { get; set; }
    [Export] public float KnockbackYJump { get; set; }
    public Enemy ParentNPC { get; set; } = null;

    public virtual void OnDestruction() { /*...*/ }
    public virtual void OnPlayerHit() { /*...*/ }
}
