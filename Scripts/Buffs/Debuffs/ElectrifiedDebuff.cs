using Godot;
using System;

public partial class ElectrifiedDebuff : PlayerBuff
{
    [Export] public int damage;

    public override void buffActionOnUpdate()
    {
        GameManager.playerScript.Damage(damage);
    }
}