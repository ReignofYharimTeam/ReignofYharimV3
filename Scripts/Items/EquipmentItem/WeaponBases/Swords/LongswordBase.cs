using Godot;
using System;

public partial class LongswordBase : MeleeItemBase
{
    public static readonly String LONGSWORD_PARRY = "parameters/conditions/Parry";
    public static readonly String LONGSWORD_PARRYSUCCESS = "parameters/conditions/ParrySuccess";

    public bool parrying = false;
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
            parrying = true;
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, parrying);
        }
    }

    public override void onHitboxHit(NPCHitBox hitBox, MeleeItemHurtBox hurtBox)
    {
        if (Attacking)
        {
            hitBox.ParentNPC.Damage(XKB, YKB, YKBUp, ReturnDamageValue(hurtBox.BoxDamageMultiplier), false);
        }
        else if (parrying)
        {
            hitBox.ParentNPC.Damage(XKB * ParryXKBMultiplier, YKB * ParryYKBMultiplier, YKBUp * ParryYUpKBMultiplier,
                Mathf.FloorToInt(ReturnDamageValue(hurtBox.BoxDamageMultiplier) * ParryDamageMultiplier), true);
        }
    }
}
