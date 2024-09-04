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
}
