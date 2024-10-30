using Godot;
using System;

public partial class LongswordBase : MeleeItemBase
{
    public static readonly String LONGSWORD_PARRY = "parameters/conditions/Parry";
    public static readonly String LONGSWORD_PARRYSUCCESS = "parameters/conditions/ParrySuccess";

    public bool parryAttempt = false;
    public bool parried = false;
    [Export] public float StunXKB;
    [Export] public float StunYKB;

    public override void onInteractionJustPressed()
    {
        if (!parryAttempt && !parried)
        {
            Swinginging = true;
            MeleeHandle.Tree.Set(SWINGING, Swinginging);
        }
    }

    public override void onAltInteractionJustPressed()
    {
        if (stateSwitchable)
        {
            parryAttempt = true;
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, parryAttempt);
        }
    }

    public override void ToggleStateSwitchable(bool value)
    {
        if (!stateSwitchable && !value && parryAttempt)
        {
            stateSwitchable = false;
            parryAttempt = false;
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, parryAttempt);
        }

        if (parried)
        {
            parried = false;
            parryAttempt = false;
            MeleeHandle.Tree.Set(LONGSWORD_PARRYSUCCESS, parried);
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, parryAttempt);
        }

        GameManager.playerScript.canFlip = value;
        
        base.ToggleStateSwitchable(value);
    }

    public override void PlayerInputDebounce()
    {
        Swinginging = false;
        MeleeHandle.Tree.Set(SWINGING, Swinginging);
    }

    public override void onHitboxHit(NPCHitBox hitBox, MeleeItemHurtBox hurtBox)
    {
        if (Attacking && !parried)
        {
            if (!hitBox.ParentNPC.iFrameImmune)
            {
                GameManager.cameraController.Hitstop(0.05f, true, false, true);
                ParticleSys BloodParticles = hitBox.ParentNPC.BloodParticles.Instantiate<ParticleSys>();
                Vector2 direction = (GameManager.playerScript.Position - hitBox.ParentNPC.Position).Normalized();
                BloodParticles.Position = new Vector2(hitBox.Scale.X * direction.X, hitBox.Scale.Y * direction.Y);
                BloodParticles.Scale = new Vector2(1 / hitBox.Scale.X, 1 / hitBox.Scale.Y);
                hitBox.AddChild(BloodParticles);
                BloodParticles.Emitting = true;
                hitBox.ParentNPC.Damage(ReturnDamageValue(hurtBox.BoxDamageMultiplier), false, Vector2.Zero);
            }

        }
        else if (parryAttempt && hitBox.ParentNPC.canBeStunned && !hitBox.ParentNPC.isStunned)
        {
            parried = true;
            parryAttempt = false;
            MeleeHandle.Tree.Set(LONGSWORD_PARRYSUCCESS, parried);
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, parryAttempt);
        }

        if (parried && hitBox.ParentNPC.canBeStunned && !hitBox.ParentNPC.isStunned)
        {
            if (!hitBox.ParentNPC.iFrameImmune)
                GameManager.cameraController.Hitstop(0.25f, true, true, true);

            hitBox.ParentNPC.StunEnemy(StunXKB, StunYKB);
            ParticleSys stunParticles = hitBox.ParentNPC.StunParticles.Instantiate<ParticleSys>();
            Vector2 direction = (GameManager.playerScript.Position - hitBox.ParentNPC.Position).Normalized();
            stunParticles.Position = new Vector2(hitBox.Scale.X * direction.X, hitBox.Scale.Y * direction.Y);
            stunParticles.Scale = new Vector2(1 / hitBox.Scale.X, 1 / hitBox.Scale.Y);
            hitBox.AddChild(stunParticles);
            stunParticles.Emitting = true;
        }
    }
}
