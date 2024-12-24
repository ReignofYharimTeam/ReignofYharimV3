using Godot;
using System;

public partial class EnemyHealthbar : TextureProgressBar
{
	private Enemy parentNPC;
	public override void _Ready()
	{
		parentNPC = GetNode<Enemy>("..");
		MaxValue = parentNPC.MaxHealth;
		Value = parentNPC.health;
	}

    public override void _PhysicsProcess(double delta)
    {
        Value = parentNPC.health;
    }
}
