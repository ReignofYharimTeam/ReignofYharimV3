using Godot;
using Godot.Collections;
using System;

// TODO: this is for projectile's that can be destroyed,
// this needs to be done after MeleeSystem and
// ItemSystem is done.

public partial class EnemyProjectileHurtBox : Area2D
{
	public EnemyProjectile parentProj;

	public override void _Ready()
	{
        parentProj = GetNode<EnemyProjectile>("..");
    }
}
