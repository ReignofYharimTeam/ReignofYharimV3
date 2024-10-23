using Godot;
using System;

public partial class SpearswordBase : MeleeItemBase
{
    public static readonly String SPEARSWORD_PARRY = "parameters/conditions/Parry";
    public static readonly String SPEARSWORD_PARRIED = "parameters/conditions/Parried";

    [Export(PropertyHint.Range, "0.01,1,0.01,or_greater")] public float SpinnerAttackMultiplier = 0.2f;
    [Export(PropertyHint.Range, "1,1,0.01,or_greater")] public float SpinnerXKBMultiplier = 0.2f;
    [Export(PropertyHint.Range, "1,1,0.01,or_greater")] public float SpinnerYKBMultiplier = 0.2f;
    [Export(PropertyHint.Range, "1,1,0.01,or_greater")] public float SpinnerYUpKBMultiplier = 0.2f;

    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float MaxSuperStabMultiplier = 5f;
    [Export(PropertyHint.Range, "0.1,1,0.01,or_greater")] public float BaseSuperStabCharge = 0.2f;
    [Export(PropertyHint.Range, "0.1,1,0.01,or_greater")] public float SpinChargeSpeed = 0.2f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float SuperXKBMultiplier = 5f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float SuperYKBMultiplier = 5f;
    [Export(PropertyHint.Range, "1,10,0.1,or_greater")] public float SuperYUpKBMultiplier = 5f;

    public bool ParryAttempt = false;
    public bool parried = false;
    public float TargetDegree = 0;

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
            ParryAttempt = true;
            MeleeHandle.Tree.Set(SPEARSWORD_PARRY, ParryAttempt);
        }
    }

    public override void ToggleStateSwitchable()
    {
        base.ToggleStateSwitchable();

        if (parried && stateSwitchable)
        {
            parried = false;
            MeleeHandle.Tree.Set(SPEARSWORD_PARRIED, parried);
        }

        TargetDegree = 0;
        GD.Print(TargetDegree);
    }

    public override void ToggleAttacking()
    {
        if (ParryAttempt)
        {
            Attacking = false;
            ParryAttempt = false;
            MeleeHandle.Tree.Set(SPEARSWORD_PARRY, ParryAttempt);
        }
        else base.ToggleAttacking();

        if (Attacking)
        {
            GameManager.playerScript.canFlip = false;

            Vector2 Cpos = GameManager.manager.GetGlobalMousePosition();
            if (Cpos.X > GameManager.playerScript.Position.X)
                TargetDegree = Mathf.Atan((Cpos.Y - GameManager.playerScript.Position.Y) / (Cpos.X - GameManager.playerScript.Position.X));
            else
                TargetDegree = Mathf.Atan((Cpos.Y - GameManager.playerScript.Position.Y) / (Mathf.Abs(Cpos.X) - Mathf.Abs(GameManager.playerScript.Position.X)));
            TargetDegree = Mathf.RadToDeg(TargetDegree);
        } else GameManager.playerScript.canFlip = true;
    }

    public override void InHandUpdate()
    {
        base.InHandUpdate();
        GameManager.playerScript.Hand.RotationDegrees = Mathf.MoveToward(GameManager.playerScript.Hand.RotationDegrees, TargetDegree, 5);
    }

    public override void onHitboxHit(NPCHitBox hitBox, MeleeItemHurtBox hurtBox)
    {
        if (Attacking && !ParryAttempt && !hitBox.ParentNPC.iFrameImmune)
        {
            hitBox.ParentNPC.Damage(ReturnDamageValue(hurtBox.BoxDamageMultiplier), false, Vector2.Zero);
            GameManager.cameraController.Hitstop(0.05f, true, false, true);

            ParticleSys BloodParticles = hitBox.ParentNPC.BloodParticles.Instantiate<ParticleSys>();
            Vector2 direction = (GameManager.playerScript.Position - hitBox.ParentNPC.Position).Normalized();
            BloodParticles.Position = new Vector2(hitBox.Scale.X * direction.X, hitBox.Scale.Y * direction.Y);
            BloodParticles.Scale = new Vector2(1 / hitBox.Scale.X, 1 / hitBox.Scale.Y);
            hitBox.AddChild(BloodParticles);
            BloodParticles.Emitting = true;
        }
        else if (ParryAttempt)
        {
            parried = true;
            ParryAttempt = false;
            MeleeHandle.Tree.Set(SPEARSWORD_PARRIED, parried);
            MeleeHandle.Tree.Set(SPEARSWORD_PARRY, ParryAttempt);
            GameManager.cameraController.Hitstop(0.1f, true, true, true);

            ParticleSys stunParticles = hitBox.ParentNPC.StunParticles.Instantiate<ParticleSys>();
            Vector2 direction = (GameManager.playerScript.Position - hitBox.ParentNPC.Position).Normalized();
            stunParticles.Position = new Vector2(hitBox.Scale.X * direction.X, hitBox.Scale.Y * direction.Y);
            stunParticles.Scale = new Vector2(1 / hitBox.Scale.X, 1 / hitBox.Scale.Y);
            hitBox.AddChild(stunParticles);
            stunParticles.Emitting = true;
        }
    }
}
