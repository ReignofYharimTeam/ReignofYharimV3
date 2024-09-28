using Godot;
using System;

public partial class MeleeItemHandle : Node2D
{
    [Export] public MeleeItemHurtBox[] hurtBox;
    [Export] public AnimationTree Tree;
    
    [Signal] public delegate void HitboxesToggledEventHandler();
    [Signal] public delegate void EquipmentSwappingEnableToggleEventHandler();
    [Signal] public delegate void StateSwitchableToggleEventHandler();

    public void toggleHitbox()
    {
        EmitSignal("HitboxesToggled");
    }

    public void toggleEquipmentSwapping()
    {
        EmitSignal("EquipmentSwappingEnableToggle");
    }
    public void StateSwitchToggle()
    {
        EmitSignal("StateSwitchableToggle");
    }
}
