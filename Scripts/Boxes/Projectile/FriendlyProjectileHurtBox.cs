using Godot;
using Godot.Collections;
using System;

public partial class FriendlyProjectileHurtBox : Area2D
{
	public FriendlyProjectile parentProj;

	public override void _Ready()
	{
        parentProj = GetNode<FriendlyProjectile>("..");
    }

    public override void _PhysicsProcess(double delta)
    {
        Array<Node2D> collisions = GetOverlappingBodies();

        foreach (var collided in collisions)
        {
            // TODO: Collision detection and damage enemy
        }
    }
}
