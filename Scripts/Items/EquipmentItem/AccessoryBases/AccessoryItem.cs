using Godot;
using System;

public partial class AccessoryItem : EquipmentItem
{
    /* for anyone asking why i chose the naming scheme perpetrator
     * and victim; I have literally no idea.
    */
    public virtual void onPlayerDamaged(NPC perpetrator) { /*...*/ }
    public virtual void onPlayerHitEnemy(NPC victim) { /*...*/ }
    public virtual void OnUpdate() { /*...*/ }
}
