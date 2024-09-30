using Godot;
using System;

public partial class LongswordBase : MeleeItemBase
{
    public static readonly String LONGSWORD_PARRY = "parameters/conditions/Parry";
    public static readonly String LONGSWORD_PARRYSUCCESS = "parameters/conditions/ParrySuccess";

    public bool parryAttempt = false;
    public bool parried = false;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float ParryDamageMultiplier = 5f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float ParryXKBMultiplier = 5f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float ParryYKBMultiplier = 5f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float ParryYUpKBMultiplier = 5f;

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
            parryAttempt = true;
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, parryAttempt);
        }
    }

    public override void ToggleAttacking()
    {
        base.ToggleAttacking();
        if (!Attacking)
        {
            parryAttempt = false;
            parried = false;
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, parryAttempt);
            MeleeHandle.Tree.Set(LONGSWORD_PARRYSUCCESS, parried);
        }
    }

    public override void onHitboxHit(NPCHitBox hitBox, MeleeItemHurtBox hurtBox)
    {
        if (Attacking && !parried)
        {
            hitBox.ParentNPC.Damage(XKB, YKB, YKBUp, ReturnDamageValue(hurtBox.BoxDamageMultiplier), false);
        }
        else if (parryAttempt)
        {
            parried = true;
            parryAttempt = false;
            MeleeHandle.Tree.Set(LONGSWORD_PARRYSUCCESS, parried);
        }

        if (Attacking && parried)
        {
            hitBox.ParentNPC.Damage(XKB * ParryXKBMultiplier, YKB * ParryYKBMultiplier, YKBUp * ParryYUpKBMultiplier,
                Mathf.FloorToInt(ReturnDamageValue(hurtBox.BoxDamageMultiplier) * ParryDamageMultiplier), true);
        }
    }
}
