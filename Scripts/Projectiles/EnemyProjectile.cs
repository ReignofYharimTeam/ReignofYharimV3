using Godot;
using System;

public partial class EnemyProjectile : ProjectileBase
{
	[Export] public float damage { get; set; }

	public virtual void OnDestruction() { /*...*/ }
    public virtual void OnPlayerHit() { /*...*/ }
}
