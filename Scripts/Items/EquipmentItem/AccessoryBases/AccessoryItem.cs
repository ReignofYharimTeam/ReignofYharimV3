using Godot;
using System;

public abstract partial class AccessoryItem : EquipmentItem
{
    public virtual void onPlayerDamaged(Enemy perpetrator) { /*...*/ }
    public virtual void onPlayerHitEnemy(Enemy victim) { /*...*/ }
    public virtual void onEnemyKilled(Enemy victim) { /*...*/ }
    public virtual void OnUpdate() { /*...*/ }
}
