using Godot;
using Godot.Collections;
using System;

public partial class PlayerHitBox : Area2D
{
    [Export] float knockBackX;
    [Export] float knockBackY;
    [Export] float knockBackYJump;

    public override void _PhysicsProcess(double delta)
    {
        Array<Area2D> collisions = GetOverlappingAreas();

        foreach (var collided in collisions)
        {
            EnemyProjectileHurtBox? ProjHurtBox = collided.GetNodeOrNull<EnemyProjectileHurtBox>(".");

            if (ProjHurtBox != null)
            {
                if (ProjHurtBox.parentProj.IsInsideTree())
                {
                    ProjHurtBox.parentProj.ParentNPC.DamagePlayer(ProjHurtBox.parentProj.KnockbackX, ProjHurtBox.parentProj.KnockbackY, ProjHurtBox.parentProj.KnockbackYJump,
                        ProjHurtBox.parentProj.damage, false);

                    ProjHurtBox.parentProj.OnPlayerHit();

                    ProjHurtBox.QueueFree();
                }
            }

            NPCHurtBox? NpcHurtBox = collided.GetNodeOrNull<NPCHurtBox>(".");

            if (NpcHurtBox != null)
            {
                if (ProjHurtBox.parentProj.IsInsideTree())
                    NpcHurtBox.ParentNPC.DamagePlayer(knockBackX, knockBackY, knockBackYJump, NpcHurtBox.ParentNPC.ContactDamage, true);
            }
        }
    }
}
