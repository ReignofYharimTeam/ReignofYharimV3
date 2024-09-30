using Godot;
using System;

public partial class MeleeItemHurtBox : Area2D
{
	[Export(PropertyHint.Range, "0,1,0.01,or_greater")] public float BoxDamageMultiplier = 1;
}
