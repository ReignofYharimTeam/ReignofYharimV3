using Godot;
using Godot.Collections;
using System;

public partial class BreakableCrate : Area2D
{
	[Export] Sprite2D CrateTexture;
	[Export] Array<GpuParticles2D> DestroyedParticles = new Array<GpuParticles2D>();
	[Export] ItemBase Item;
	[Export] int MaxDrop;

	bool broken = false;

	public override void _Process(double delta)
	{
		foreach (var area in GetOverlappingAreas())
		{

            /* Epic- Jay, meleeItemEquipped is sometimes null whenever no meleeitems are equipped,
			 * i suggest only checking whether or not attacking is true when boxArea exists
			*/
            bool attacking = GameManager.MeleeItemEquipped.Attacking;
			MeleeItemHurtBox boxArea = area.GetNodeOrNull<MeleeItemHurtBox>(".");
			
			if (boxArea != null && attacking && !broken)
			{
				broken = true;
				//Jay- Is there a reason RandRange isn't being used here?
				GameManager.AddItemToInventory(ItemStack.SpawnItemStack(Item, (uint) Mathf.RoundToInt(Helpers.GetRandomNumberBetween(1, MaxDrop))));

				CrateTexture.Visible = false;
				foreach (var particle in DestroyedParticles)
				{
					particle.Emitting = true;
				}
			}
		}
	}

	private void onFinishEmitting()
	{
		QueueFree();
	}
}
