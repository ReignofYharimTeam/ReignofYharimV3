using Godot;
using System;

public partial class MeleeItemHandle : Node2D
{
    [Export] public MeleeItemHurtBox[] hurtBox;
    [Export] public AnimationTree Tree;
    
    [Signal] public delegate void HitboxesToggledEventHandler();
    [Signal] public delegate void EquipmentSwappingEnableToggleEventHandler();

    public void toggleHitbox()
    {
        EmitSignal("HitboxesToggled");
    }

    public void toggleEquipmentSwapping()
    {
        EmitSignal("EquipmentSwappingEnableToggle");
    }
}
