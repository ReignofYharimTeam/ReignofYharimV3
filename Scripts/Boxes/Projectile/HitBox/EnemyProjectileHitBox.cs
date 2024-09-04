using Godot;
using Godot.Collections;
using System;

public partial class EnemyProjectileHitBox : Area2D
{
	public EnemyProjectile parentProj;

    public override void _Ready()
    {
        parentProj = GetNode<EnemyProjectile>("..");
    }

    public override void _PhysicsProcess(double delta)
    {
        Array<Node2D> collisions = GetOverlappingBodies();

        foreach (var collided in collisions)
        {
            // TODO: Collision detection for destroying projectile
        }
    }
}
