using Godot;
using System;

public abstract partial class MeleeItemBase : WeaponBase
{
    public static readonly String SWINGING = "parameters/conditions/Swinging";
    public static readonly String LONGSWORD_PARRY = "parameters/conditions/Parry";
    public static readonly String LONGSWORD_PARRYSUCCESS = "parameters/conditions/ParrySuccess";
    public static readonly String GREATSWORD_PARRY = "parameters/conditions/Parrying";
    public static readonly String GREATSWORD_PARRYHOLD = "parameters/conditions/Parried";
    public static readonly String SPEARSWORD_SPINNING = "parameters/conditions/Spinning";


    [Export] public bool Swinginging;
}
