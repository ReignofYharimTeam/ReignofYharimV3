using Godot;
using System;

public partial class EquipmentSlot : TextureButton
{
    [Export] public TextureRect ItemImgContainer;
    [Export] public Label ItemStackNumContainer;

    public EquipmentItem item;
    public int slotNum = 0;

    private void OnMouseEntered()
    {
    }
}