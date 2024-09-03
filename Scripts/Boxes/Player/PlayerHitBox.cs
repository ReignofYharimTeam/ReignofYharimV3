using Godot;
using Godot.Collections;
using System;

public partial class PlayerHitBox : Area2D
{
	public override void _Ready()
	{
	}

    public override void _PhysicsProcess(double delta)
    {
        Array<Node2D> collisions = GetOverlappingBodies();

        foreach (var collided in collisions)
        {
            // TODO: Collision detection and damage player
        }
    }
}
