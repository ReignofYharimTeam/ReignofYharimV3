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
        if (!parryAttempting && !parrying)
        {
            Swinginging = true;
            MeleeHandle.Tree.Set(SWINGING, Swinginging);
        }
    }

    public override void onAltInteractionJustPressed()
    {
        if (stateSwitchable)
        {
            parryAttempting = true;
            MeleeHandle.Tree.Set(GREATSWORD_PARRY, parryAttempting);
        }
    }

    public override void ToggleAttacking(bool value)
    {
        base.ToggleAttacking(value);

        if (parrying)
        {
            parrying = false;
            MeleeHandle.Tree.Set(GREATSWORD_PARRYSUCCESS, parrying);
            parryAttempting = false;
            MeleeHandle.Tree.Set(GREATSWORD_PARRY, parryAttempting);
        }
    }

    public override void ToggleStateSwitchable(bool value)
    {
        base.ToggleStateSwitchable(value);
        
        if (parryAttempting)
        {
            parryAttempting = false;
            MeleeHandle.Tree.Set(GREATSWORD_PARRY, parryAttempting);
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
        if (Attacking && !parrying)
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
        else if (Attacking && parrying)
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
        else if (parryAttempting)
        {
            if (!hitBox.ParentNPC.iFrameImmune)
            {
                parryAttempting = false;
                parrying = true;
                MeleeHandle.Tree.Set(GREATSWORD_PARRYSUCCESS, parrying);
                MeleeHandle.Tree.Set(GREATSWORD_PARRY, parryAttempting);
                GameManager.cameraController.Hitstop(0.35f, true, true, true, 4f);
            }
        }
    }
}
