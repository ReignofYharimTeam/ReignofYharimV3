using Godot;
using Godot.Collections;
using System;

public abstract partial class MeleeItemBase : WeaponBase
{
    public static readonly String SWINGING = "parameters/conditions/Swinging";

    [Export] public PackedScene Handle;
    public bool Swinginging = false;
    public MeleeItemHandle MeleeHandle;
    public bool stateSwitchable = true;
    public bool ParryAttempt = false;
    public bool Parried = false;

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

    public virtual void ToggleAttacking(bool value)
    {
        Attacking = value;
    }
    public virtual void ToggleItemSwapping(bool value)
    {
        GameManager.CanSwapItem = value;
    }
    public virtual void ToggleStateSwitchable(bool value)
    {
        stateSwitchable = value;
    }
    public virtual void PlayerInputDebounce() { /*...*/ }

    public override void onEquip()
    {
        MeleeHandle = Handle.Instantiate<MeleeItemHandle>();

        MeleeHandle.HitboxesToggled += ToggleAttacking;
        MeleeHandle.EquipmentSwappingEnableToggle += ToggleItemSwapping;
        MeleeHandle.StateSwitchableToggle += ToggleStateSwitchable;
        MeleeHandle.PlayerInputDebounce += PlayerInputDebounce;

        GameManager.playerScript.Hand.AddChild(MeleeHandle);
    }

    public override void onUnequip()
    {
        MeleeHandle.HitboxesToggled -= ToggleAttacking;
        MeleeHandle.EquipmentSwappingEnableToggle -= ToggleItemSwapping;
        MeleeHandle.StateSwitchableToggle -= ToggleStateSwitchable;
        MeleeHandle.PlayerInputDebounce -= PlayerInputDebounce;

        GameManager.playerScript.Hand.RemoveChild(MeleeHandle);
    }
}
