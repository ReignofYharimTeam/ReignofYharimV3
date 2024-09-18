using Godot;
using System;

public partial class ItemSlot : TextureButton
{
    [Export] public TextureRect ItemImgContainer;
    [Export] public Label ItemStackNumContainer;

    public ItemBase item;

    private void OnMouseEntered()
    {
        if (item != null) GameManager.playerGUI.SideTabLabel.Text =
                "[font_size=30][center]" + item.ItemName + "[color=#999999](" + ItemStackNumContainer.Text + ")[/color][/center][font_size=25]\n"
                + item.ItemDescription;
    }
}