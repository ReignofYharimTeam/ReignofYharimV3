using Godot;
using System;

public partial class GreatswordBase : MeleeItemBase
{
    public static readonly String GREATSWORD_PARRY = "parameters/conditions/Parrying";
    public static readonly String GREATSWORD_PARRYSUCCESS = "parameters/conditions/Parried";

    public bool parryAttempting = false;
    public bool parrying = false;
    [Export] public float SuccessfulCounterMultiplier;
    [Export] public float ParryXKB;
    [Export] public float ParryYKB;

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

        if (parrying && !Attacking)
        {
            parrying = false;
            MeleeHandle.Tree.Set(GREATSWORD_PARRYSUCCESS, parrying);
            parryAttempting = false;
            MeleeHandle.Tree.Set(GREATSWORD_PARRY, parryAttempting);
        }
    }

    public override void ToggleStateSwitchable()
    {
        base.ToggleStateSwitchable();
        
        if (parryAttempting)
        {
            parryAttempting = false;
            MeleeHandle.Tree.Set(GREATSWORD_PARRY, parryAttempting);
        }
    }

    public override void onHitboxHit(NPCHitBox hitBox, MeleeItemHurtBox hurtBox)
    {
        if (Attacking && !parrying)
        {
            hitBox.ParentNPC.Damage(ReturnDamageValue(hurtBox.BoxDamageMultiplier), false, Vector2.Zero);
        }
        else if (Attacking && parrying)
        {
            hitBox.ParentNPC.Damage(Mathf.FloorToInt(ReturnDamageValue(hurtBox.BoxDamageMultiplier) * SuccessfulCounterMultiplier),
                true, new Vector2(ParryXKB, ParryYKB));
        }
        else if (parryAttempting)
        {
            parryAttempting = false;
            parrying = true;
            MeleeHandle.Tree.Set(GREATSWORD_PARRYSUCCESS, parrying);
            MeleeHandle.Tree.Set(GREATSWORD_PARRY, parryAttempting);
        }
    }
}
