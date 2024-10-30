using Godot;
using System;

public partial class MeleeItemHandle : Node2D
{
    [Export] public MeleeItemHurtBox[] hurtBox;
    [Export] public AnimationTree Tree;

    [Signal] public delegate void HitboxesToggledEventHandler(bool value);
    [Signal] public delegate void EquipmentSwappingEnableToggleEventHandler(bool value);
    [Signal] public delegate void StateSwitchableToggleEventHandler(bool value);
    [Signal] public delegate void PlayerInputDebounceEventHandler();

    public void ToggleHitbox(bool value)
    {
        EmitSignal("HitboxesToggled", value);
    }

    public void ToggleEquipmentSwapping(bool value)
    {
        EmitSignal("EquipmentSwappingEnableToggle", value);
    }

    public void StateSwitchToggle(bool value)
    {
        EmitSignal("StateSwitchableToggle", value);
    }

    public void InputDebounce()
    {
        EmitSignal("PlayerInputDebounce");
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
