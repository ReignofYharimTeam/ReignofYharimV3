using Godot;
using System;

public abstract partial class MeleeItemBase : WeaponBase
{
    public static readonly String SWINGING = "parameters/conditions/Swinging";
    public static readonly String GREATSWORD_PARRY = "parameters/conditions/Parrying";
    public static readonly String GREATSWORD_PARRYHOLD = "parameters/conditions/Parried";
    public static readonly String SPEARSWORD_SPINNING = "parameters/conditions/Spinning";

    [Export] public PackedScene Handle;
    [Export] public bool Swinginging;
    public MeleeItemHandle MeleeHandle;

    private void ToggleAttacking()
    {
        Attacking = !Attacking;
    }
    private void ToggleItemSwapping()
    {
        GameManager.CanSwapItem = !GameManager.CanSwapItem;
    }

    public override void onEquip()
    {
        MeleeHandle = Handle.Instantiate<MeleeItemHandle>();

        MeleeHandle.HitboxesToggled += ToggleAttacking;
        MeleeHandle.EquipmentSwappingEnableToggle += ToggleItemSwapping;

        GameManager.playerScript.Hand.AddChild(MeleeHandle);
    }

    public override void onUnequip()
    {
        MeleeHandle.HitboxesToggled -= ToggleAttacking;
        MeleeHandle.EquipmentSwappingEnableToggle -= ToggleItemSwapping;

        GameManager.playerScript.Hand.RemoveChild(MeleeHandle);
    }
}
