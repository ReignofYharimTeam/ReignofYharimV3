using Godot;
using System;

public partial class LongswordBase : MeleeItemBase
{
    public static readonly String LONGSWORD_PARRY = "parameters/conditions/Parry";
    public static readonly String LONGSWORD_PARRYSUCCESS = "parameters/conditions/ParrySuccess";

    [Export] public float StunXKB;
    [Export] public float StunYKB;

    public override void onInteractionJustPressed()
    {
        if (!ParryAttempt && !Parried)
        {
            Swinginging = true;
            MeleeHandle.Tree.Set(SWINGING, Swinginging);
        }
    }

    public override void onAltInteractionJustPressed()
    {
        if (stateSwitchable)
        {
            ParryAttempt = true;
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, ParryAttempt);
        }
    }

    public override void ToggleStateSwitchable(bool value)
    {
        if (!stateSwitchable && !value && ParryAttempt)
        {
            stateSwitchable = false;
            ParryAttempt = false;
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, ParryAttempt);
        }

        if (Parried)
        {
            Parried = false;
            ParryAttempt = false;
            MeleeHandle.Tree.Set(LONGSWORD_PARRYSUCCESS, Parried);
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, ParryAttempt);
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
        if (Attacking && !Parried)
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
        else if (ParryAttempt && hitBox.ParentNPC.canBeStunned && !hitBox.ParentNPC.isStunned)
        {
            Parried = true;
            ParryAttempt = false;
            MeleeHandle.Tree.Set(LONGSWORD_PARRYSUCCESS, Parried);
            MeleeHandle.Tree.Set(LONGSWORD_PARRY, ParryAttempt);
        }

        if (Parried && hitBox.ParentNPC.canBeStunned && !hitBox.ParentNPC.isStunned)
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
