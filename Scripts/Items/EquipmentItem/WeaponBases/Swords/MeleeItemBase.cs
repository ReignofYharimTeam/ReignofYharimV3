using Godot;
using Godot.Collections;
using System;

public abstract partial class MeleeItemBase : WeaponBase
{
    public static readonly String SWINGING = "parameters/conditions/Swinging";
    public static readonly String SPEARSWORD_SPINNING = "parameters/conditions/Spinning";

    [Export] public PackedScene Handle;
    public bool Swinginging = false;
    public MeleeItemHandle MeleeHandle;
    public bool stateSwitchable = true;

    public virtual void onHitboxHit(NPCHitBox hitBox, MeleeItemHurtBox hurtBox) { /*...*/ }
    
    public virtual void InHandUpdate()
    {
        foreach (var box in MeleeHandle.hurtBox)
        {
            Array<Area2D> boxes = box.GetOverlappingAreas();

            foreach (var hitbox in boxes)
            {
                NPCHitBox potentialBox = hitbox.GetNodeOrNull<NPCHitBox>(".");
                if (potentialBox != null) onHitboxHit(potentialBox, box);
            }
        }
    }

    public virtual void ToggleAttacking()
    {
        Attacking = !Attacking;
    }
    public virtual void ToggleItemSwapping()
    {
        GameManager.CanSwapItem = !GameManager.CanSwapItem;
    }
    public virtual void ToggleStateSwitchable()
    {
        stateSwitchable = !stateSwitchable;
    }

    public override void onEquip()
    {
        MeleeHandle = Handle.Instantiate<MeleeItemHandle>();

        MeleeHandle.HitboxesToggled += ToggleAttacking;
        MeleeHandle.EquipmentSwappingEnableToggle += ToggleItemSwapping;
        MeleeHandle.StateSwitchableToggle += ToggleStateSwitchable;

        GameManager.playerScript.Hand.AddChild(MeleeHandle);
    }

    public override void onUnequip()
    {
        MeleeHandle.HitboxesToggled -= ToggleAttacking;
        MeleeHandle.EquipmentSwappingEnableToggle -= ToggleItemSwapping;
        MeleeHandle.StateSwitchableToggle -= ToggleStateSwitchable;

        GameManager.playerScript.Hand.RemoveChild(MeleeHandle);
    }
}
