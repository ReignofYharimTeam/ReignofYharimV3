using Godot;
using System;

public partial class MeleeItemHandle : Node2D
{
    [Export] public MeleeItemHurtBox[] hurtBox;
    [Export] public Node2D ParticleEmitterLocationOne;
    [Export] public Node2D ParticleEmitterLocationTwo;
    [Export] public AnimationTree Tree;
    
    [Signal] public delegate void HitboxesToggledEventHandler();
    [Signal] public delegate void EquipmentSwappingEnableToggleEventHandler();
    [Signal] public delegate void StateSwitchableToggleEventHandler();

    public void ToggleHitbox()
    {
        EmitSignal("HitboxesToggled");
    }

    public void ToggleEquipmentSwapping()
    {
        EmitSignal("EquipmentSwappingEnableToggle");
    }

    public void StateSwitchToggle()
    {
        EmitSignal("StateSwitchableToggle");
    }

    public void EnableMeleeRelatedPlayerInvulnerability()
    {
        GameManager.playerScript.meleeInvulnerablility = true;
    }
    public void DisableMeleeRelatedPlayerInvulnerability()
    {
        GameManager.playerScript.meleeInvulnerablility = false;
    }
}
