using Godot;
using System;

public partial class GreatswordBase : MeleeItemBase
{
    public static readonly String GREATSWORD_PARRY = "parameters/conditions/Parrying";
    public static readonly String GREATSWORD_PARRYSUCCESS = "parameters/conditions/Parried";

    [Export] public float SuccessfulCounterMultiplier;
    [Export] public float ParryXKB;
    [Export] public float ParryYKB;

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
            MeleeHandle.Tree.Set(GREATSWORD_PARRY, ParryAttempt);
        }
    }

    public override void ToggleAttacking(bool value)
    {
        base.ToggleAttacking(value);

        if (Parried)
        {
            Parried = false;
            MeleeHandle.Tree.Set(GREATSWORD_PARRYSUCCESS, Parried);
            ParryAttempt = false;
            MeleeHandle.Tree.Set(GREATSWORD_PARRY, ParryAttempt);
        }
    }

    public override void ToggleStateSwitchable(bool value)
    {
        base.ToggleStateSwitchable(value);
        
        if (ParryAttempt)
        {
            ParryAttempt = false;
            MeleeHandle.Tree.Set(GREATSWORD_PARRY, ParryAttempt);
        }

        GameManager.playerScript.canFlip = value;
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
                GameManager.cameraController.Hitstop(0.1f, true, false, true);
                hitBox.ParentNPC.Damage(ReturnDamageValue(hurtBox.BoxDamageMultiplier), false, Vector2.Zero);
                ParticleSys BloodParticles = hitBox.ParentNPC.BloodParticles.Instantiate<ParticleSys>();
                Vector2 direction = (GameManager.playerScript.Position - hitBox.ParentNPC.Position).Normalized();
                BloodParticles.Position = new Vector2(hitBox.Scale.X * direction.X, hitBox.Scale.Y * direction.Y);
                BloodParticles.Scale = new Vector2(1 / hitBox.Scale.X, 1 / hitBox.Scale.Y);
                hitBox.AddChild(BloodParticles);
                BloodParticles.Amount = BloodParticles.Amount * 2;
                BloodParticles.Emitting = true;
            }
        }
        else if (Attacking && Parried)
        {
            if (!hitBox.ParentNPC.iFrameImmune)
            {
                GameManager.cameraController.Hitstop(0.1f, true, false, true, 3f);
                hitBox.ParentNPC.Damage(Mathf.FloorToInt(ReturnDamageValue(hurtBox.BoxDamageMultiplier) * SuccessfulCounterMultiplier), true);
                hitBox.ParentNPC.StunEnemy(ParryXKB, ParryYKB, true);
                ParticleSys BloodParticles = hitBox.ParentNPC.BloodParticles.Instantiate<ParticleSys>();
                Vector2 direction = (GameManager.playerScript.Position - hitBox.ParentNPC.Position).Normalized();
                BloodParticles.Position = new Vector2(hitBox.Scale.X * direction.X, hitBox.Scale.Y * direction.Y);
                BloodParticles.Scale = new Vector2(1 / hitBox.Scale.X, 1 / hitBox.Scale.Y);
                hitBox.AddChild(BloodParticles);
                BloodParticles.Amount = BloodParticles.Amount * 4;
                BloodParticles.Emitting = true;
                ParticleSys stunParticles = hitBox.ParentNPC.StunParticles.Instantiate<ParticleSys>();
                stunParticles.Position = new Vector2(hitBox.Scale.X * direction.X, hitBox.Scale.Y * direction.Y);
                stunParticles.Scale = new Vector2(1 / hitBox.Scale.X, 1 / hitBox.Scale.Y);
                hitBox.AddChild(stunParticles);
                stunParticles.Emitting = true;
            }
        }
        else if (ParryAttempt)
        {
            if (!hitBox.ParentNPC.iFrameImmune)
            {
                ParryAttempt = false;
                Parried = true;
                MeleeHandle.Tree.Set(GREATSWORD_PARRYSUCCESS, Parried);
                MeleeHandle.Tree.Set(GREATSWORD_PARRY, ParryAttempt);
                GameManager.cameraController.Hitstop(0.35f, true, true, true, 4f);
            }
        }
    }
}
