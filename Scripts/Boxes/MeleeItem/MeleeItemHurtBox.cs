using Godot;
using System;

public partial class MeleeItemHurtBox : Area2D
{
	public EquipmentItem parentWeapon;
	
	public override void _Ready()
	{
		parentWeapon = GetParent<EquipmentItem>();
	}
}
