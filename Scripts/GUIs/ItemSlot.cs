using Godot;
using System;

public partial class ItemSlot : TextureButton
{
    [Export] public TextureRect ItemImgContainer;
    [Export] public Label ItemStackNumContainer;

    public ItemBase item;
    public int slotNum = 0;

    private void OnMouseEntered()
    {
        GameManager.playerGUI.InventorySlots[GameManager.playerGUI.CurrentlySelectedInvSlot].TextureNormal = GameManager.playerGUI.unselectedItemSlotTex;
        GameManager.playerGUI.InventorySlots[slotNum].TextureNormal = GameManager.playerGUI.selectedItemSlotTex;

        GameManager.playerGUI.CurrentlySelectedInvSlot = slotNum;
    }
}