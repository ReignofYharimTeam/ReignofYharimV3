using Godot;
using System;

public partial class EquipmentSlot : TextureButton
{
    [Export] public TextureRect ItemImgContainer;

    public EquipmentItem item;
    public int slotNum = 0;

    private void OnMouseEntered()
    {
    }
}