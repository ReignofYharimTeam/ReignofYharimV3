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
		Array<Area2D> collisions = GetOverlappingAreas(); //Jay- I personally believe we should use signals instead of this method.
		//Jay- even the Godot documentation says to consider using signals instead of this method.

		foreach (var collided in collisions)
		{
			EnemyProjectileHurtBox ProjHurtBox = collided.GetNodeOrNull<EnemyProjectileHurtBox>(".");

			//Jay- if projectilehurtbox isn't null, and the projectilehurtbox is inside the scene tree,-
			//Jay- then damage the player with the knockback values and the damage of the projectile.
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

			NPCHurtBox NpcHurtBox = collided.GetNodeOrNull<NPCHurtBox>(".");

			//Jay- if NPChurtbox isn't null, and the NPChurtbox is inside the scene tree, then damage the player-
			//Jay- with the knockback values and the contact damage of the NPC.
			if (NpcHurtBox != null)
			{
				if (NpcHurtBox.IsInsideTree())
					NpcHurtBox.ParentNPC.DamagePlayer(knockBackX, knockBackY, knockBackYJump, NpcHurtBox.ParentNPC.ContactDamage, true);
			}
		}
	}
}
