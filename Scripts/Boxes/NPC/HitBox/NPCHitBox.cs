using Godot;
using System;

public partial class NPCHitBox : Area2D
{
	public Enemy ParentNPC;

	public override void _Ready()
	{
		ParentNPC = GetParent<Enemy>();
	}
}
