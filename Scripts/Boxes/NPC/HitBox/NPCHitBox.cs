using Godot;
using System;

public partial class NPCHitBox : Area2D
{
	public NPC ParentNPC;

	public override void _Ready()
	{
		ParentNPC = GetNode<NPC>("..");
	}
}
