using Godot;
using System;

public partial class ElectrifiedDebuff : Buff
{
    [Export] public int damage;

    public override void buffActionOnUpdate()
    {
        GameManager.playerScript.Damage(damage);
    }
}