using Godot;
using System;

public partial class GreatswordBase : MeleeItemBase
{
    public static readonly String GREATSWORD_PARRY = "parameters/conditions/Parrying";
    public static readonly String GREATSWORD_PARRYHOLD = "parameters/conditions/Parried";

    public bool parryAttempting = false;
    public bool parrying = false;
    private bool catchParryAttemptDisable = true;

    public override void onInteractionJustPressed()
    {
        if (stateSwitchable)
        {
            Swinginging = true;
            MeleeHandle.Tree.Set(SWINGING, Swinginging);
        }
    }

    public override void onInteractionKeyRelease()
    {
        Swinginging = false;
        MeleeHandle.Tree.Set(SWINGING, Swinginging);
    }

    public override void onAltInteractionJustPressed()
    {
        if (stateSwitchable)
        {
            parryAttempting = true;
            MeleeHandle.Tree.Set(GREATSWORD_PARRY, parryAttempting);
        }
    }

    public override void ToggleAttacking()
    {
        base.ToggleAttacking();

        if (catchParryAttemptDisable)
        {
            Attacking = false;
            MeleeHandle.Tree.Set(GREATSWORD_PARRYHOLD, false);
        }
    }

    public override void ToggleStateSwitchable()
    {
        base.ToggleStateSwitchable();

        if (catchParryAttemptDisable)
        {
            catchParryAttemptDisable = false;
            parrying = false;
            MeleeHandle.Tree.Set(GREATSWORD_PARRYHOLD, parrying);
        }
    }

    public override void onHitboxHit(NPCHitBox hitBox, MeleeItemHurtBox hurtBox)
    {
        if (Attacking && !parrying)
        {
            hitBox.ParentNPC.Damage(XKB, YKB, YKBUp, ReturnDamageValue(hurtBox.BoxDamageMultiplier), false);
        }
        else if (parryAttempting)
        {
            parryAttempting = false;
            parrying = true;
            catchParryAttemptDisable = true;
            MeleeHandle.Tree.Set(GREATSWORD_PARRYHOLD, parrying);
        }

        if (catchParryAttemptDisable)
        {
            MeleeHandle.Tree.Set(GREATSWORD_PARRYHOLD, parrying);
        }
    }
}
