using Godot;
using System;

public abstract partial class MeleeItemBase : WeaponBase
{
    [Export] public MeleeItemHurtBox hurtBox;
    [Export] public bool Swinginging;
}
