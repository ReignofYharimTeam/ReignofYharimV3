using Godot;
using System;

public partial class PlayerGUI : CanvasLayer
{
    [Export] public ItemSlot MeleeSlot;
    [Export] public ItemSlot RangedSlot;
    [Export] public ItemSlot MagicSlot;
    [Export] public HealthBar HealthBar;

    public override void _PhysicsProcess(double delta)
    {
        HealthBar.MaxValue = GameManager.playerScript.maxHealth;
        HealthBar.Value = GameManager.playerScript.health;
    }
}
