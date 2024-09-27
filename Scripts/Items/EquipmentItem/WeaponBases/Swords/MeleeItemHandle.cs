using Godot;
using System;

public partial class MeleeItemHandle : Node2D
{
    [Export] public MeleeItemHurtBox[] hurtBox;
    [Export] public AnimationTree Tree;
}
