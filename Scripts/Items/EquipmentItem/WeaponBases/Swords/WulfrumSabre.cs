using Godot;
using System;

public partial class WulfrumSabre : LongswordBase
{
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
