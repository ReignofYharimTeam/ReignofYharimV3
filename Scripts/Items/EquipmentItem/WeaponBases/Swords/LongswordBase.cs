using Godot;
using System;

public partial class LongswordBase : MeleeItemBase
{
    public static readonly String LONGSWORD_PARRY = "parameters/conditions/Parry";
    public static readonly String LONGSWORD_PARRYSUCCESS = "parameters/conditions/ParrySuccess";
    public static readonly String LONGSWORD_PARRYBUFFER = "parameters/conditions/ParryBuffer";

    public bool parryAttempt = false;
    public bool parried = false;
    private bool parryBuffer = false;
    private bool parryBufferTwo = false;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float ParryDamageMultiplier = 5f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float ParryXKBMultiplier = 5f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float ParryYKBMultiplier = 5f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float ParryYUpKBMultiplier = 5f;

    public override void onInteractionJustPressed()
    {
        if (stateSwitchable && !parryBuffer)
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
        if (stateSwitchable && !parryBuffer)
        {
            parryAttempt = true;
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, parryAttempt);
        } 
        else if (Swinginging)
        {
            parryBuffer = true;
            parryBufferTwo = true;
            Swinginging = false;
            MeleeHandle.Tree.Set(SWINGING, Swinginging);
            MeleeHandle.Tree.Set(LONGSWORD_PARRYBUFFER, parryBuffer);
            
            parryAttempt = true;
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, parryAttempt);
        }
    }

    public override void ToggleItemSwapping()
    {
        base.ToggleItemSwapping();
        if (parryBufferTwo)
        {
            GameManager.CanSwapItem = false;
            parryBufferTwo = false;
        }
        else if (parried)
        {
            parried = false;
            MeleeHandle.Tree.Set(LONGSWORD_PARRYSUCCESS, parried);
        }
    }

    public override void ToggleStateSwitchable()
    {
        base.ToggleStateSwitchable();
        if (stateSwitchable && parryBuffer)
        {
            stateSwitchable = false;
            parryBuffer = false;
        }
        else if (stateSwitchable && parryAttempt)
        {
            stateSwitchable = false;
            parryAttempt = false;
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, parryAttempt);
            MeleeHandle.Tree.Set(LONGSWORD_PARRYBUFFER, parryBuffer);
        }
    }

    public override void onHitboxHit(NPCHitBox hitBox, MeleeItemHurtBox hurtBox)
    {
        if (Attacking && !parried)
        {
            if (!hitBox.ParentNPC.iFrameImmune)
                GameManager.cameraController.Hitstop(0.1f, true, false, true);

            hitBox.ParentNPC.Damage(XKB, YKB, YKBUp, ReturnDamageValue(hurtBox.BoxDamageMultiplier), false);
        }
        else if (parryAttempt)
        {
            parried = true;
            parryAttempt = false;
            MeleeHandle.Tree.Set(LONGSWORD_PARRYSUCCESS, parried);
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, parryAttempt);
            MeleeHandle.Tree.Set(LONGSWORD_PARRYBUFFER, parryBuffer);
        }

        if (parried)
        {
            if (!hitBox.ParentNPC.iFrameImmune)
                GameManager.cameraController.Hitstop(0.3f, true, true, true);

            hitBox.ParentNPC.Damage(XKB * ParryXKBMultiplier, YKB * ParryYKBMultiplier, YKBUp * ParryYUpKBMultiplier,
                Mathf.FloorToInt(ReturnDamageValue(hurtBox.BoxDamageMultiplier) * ParryDamageMultiplier), true);
        }
    }
}
