using Godot;
using Godot.Collections;
using System;

public partial class NPCHurtBox : Area2D
{
    public NPC ParentNPC;

    public override void _Ready()
    {
        ParentNPC = GetNode<NPC>("..");
    }

    public override void _PhysicsProcess(double delta)
    {
        Array<Area2D> collisions = GetOverlappingAreas();

        foreach (var collided in collisions)
        {
            FriendlyProjectileHurtBox? ProjHurtBox = collided.GetNodeOrNull<FriendlyProjectileHurtBox>(".");

            if (ProjHurtBox != null)
            {
                if (ProjHurtBox.parentProj.IsInsideTree()) {
                    ParentNPC.Damage(ProjHurtBox.parentProj.KnockbackX, ProjHurtBox.parentProj.KnockbackY, ProjHurtBox.parentProj.KnockbackYJump, ProjHurtBox.parentProj.damage, false);
                    ProjHurtBox.parentProj.onNPCHit();
                    if (!ProjHurtBox.parentProj.pierces)
                    {
                        ProjHurtBox.parentProj.QueueFree();
                    }
                }
            }
        }
    }
}
