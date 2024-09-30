using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public partial class SpearswordBase : MeleeItemBase
{
    public static readonly String SPEARSWORD_SPINNING = "parameters/conditions/Spinning";

    [Export(PropertyHint.Range, "0.01,1,0.01,or_greater")] public float SpinnerAttackMultiplier = 0.2f;
    [Export(PropertyHint.Range, "1,1,0.01,or_greater")] public float SpinnerXKBMultiplier = 0.2f;
    [Export(PropertyHint.Range, "1,1,0.01,or_greater")] public float SpinnerYKBMultiplier = 0.2f;
    [Export(PropertyHint.Range, "1,1,0.01,or_greater")] public float SpinnerYUpKBMultiplier = 0.2f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float SuperStabMultiplier = 5f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float SuperXKBMultiplier = 5f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float SuperYKBMultiplier = 5f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float SuperYUpKBMultiplier = 5f;

    public bool Spinner = false;
    public bool SuperStab = false;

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
            Spinner = true;
            MeleeHandle.Tree.Set(SPEARSWORD_SPINNING, Spinner);
        }
    }

    public override void onAltInteractionKeyRelease()
    {
        if (Spinner)
        {
            Spinner = false;
            SuperStab = true;
            MeleeHandle.Tree.Set(SPEARSWORD_SPINNING, false);
        }
    }

    public override void onHitboxHit(NPCHitBox hitBox, MeleeItemHurtBox hurtBox)
    {
        if (Attacking && !Spinner && !SuperStab)
        {
            hitBox.ParentNPC.Damage(XKB, YKB, YKBUp, ReturnDamageValue(hurtBox.BoxDamageMultiplier), false);
        }
        else if (Spinner)
        {
            hitBox.ParentNPC.Damage(XKB * SpinnerXKBMultiplier, YKB * SpinnerYKBMultiplier, YKBUp * SpinnerYUpKBMultiplier,
                Mathf.FloorToInt(ReturnDamageValue(hurtBox.BoxDamageMultiplier) * SpinnerAttackMultiplier), true);
        }
        else if (SuperStab)
        {
            hitBox.ParentNPC.Damage(XKB * SuperXKBMultiplier, YKB * SuperYKBMultiplier, YKBUp * SuperYUpKBMultiplier,
                Mathf.FloorToInt(ReturnDamageValue(hurtBox.BoxDamageMultiplier) * SuperStabMultiplier), true);
        }
    }
}
