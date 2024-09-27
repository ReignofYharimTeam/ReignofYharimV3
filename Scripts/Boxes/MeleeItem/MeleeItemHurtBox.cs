using Godot;
using System;

public partial class MeleeItemHurtBox : Area2D
{
	public EquipmentItem parentWeapon;
	[Export(PropertyHint.Range, "0,1,0.01,or_greater")] public float BoxDamageMultiplier = 1;
	
	public override void _Ready()
	{
		parentWeapon = GetParent<EquipmentItem>();
	}
}
