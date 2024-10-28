using Godot;
using System;

public abstract partial class AccessoryItem : EquipmentItem
{
    public virtual void onPlayerDamaged(NPC perpetrator) { /*...*/ }
    public virtual void onPlayerHitEnemy(NPC victim) { /*...*/ }
    public virtual void onEnemyKilled(NPC victim) { /*...*/ }
    public virtual void onItemHarvestedFromOutcrop(ItemStack harvestedItem) { /*...*/ }
    public virtual void OnUpdate() { /*...*/ }
}
