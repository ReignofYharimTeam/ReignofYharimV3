using Godot;
using System;

public partial class EquipmentSlot : TextureButton
{
    [Export] public TextureRect ItemImgContainer;
    private Timer DoubleClickTimer;

    public EquipmentItem item;
    public int slotNum = 0;
    public bool doubleClicked = false;

    public override void _Ready()
    {
        DoubleClickTimer = GetNode<Timer>("Timer");
    }

    private void OnMouseEntered()
    {
        GameManager.playerGUI.EquipmentSlots[GameManager.playerGUI.CurrentlySelectedInvSlot].TextureNormal = GameManager.playerGUI.unselectedSlotTex;
        GameManager.playerGUI.CurrentlySelectedInvSlot = slotNum;
        GameManager.playerGUI.EquipmentSlots[GameManager.playerGUI.CurrentlySelectedInvSlot].TextureNormal = GameManager.playerGUI.selectedSlotTex;

        if (item != null)
            GameManager.playerGUI.EquipmentChestDescriptionLabel.Text =
                "[font_size=30][center]" + item.ItemName + "[/center][font_size=25]\n"
                + item.ItemDescription;
        else GameManager.playerGUI.EquipmentChestDescriptionLabel.Text = string.Empty;
    }

    private void onDoubleClick()
    {
        if (GameManager.playerGUI.EquipmentSlots[GameManager.playerGUI.CurrentlySelectedInvSlot].item != null)
        {
            switch (GameManager.playerGUI.CurrentTab)
            {
                case CurrentOpenTab.EquipmentChestUI_Armour:
                    GameManager.playerGUI.EquipmentChestArmourSlot.GetNode<TextureRect>("TextureRect").Texture =
                        GameManager.playerGUI.EquipmentSlots[GameManager.playerGUI.CurrentlySelectedInvSlot].item.ItemSlotTexture;

                    GameManager.ArmourEquipped = GameManager.AvailableArmours[GameManager.playerGUI.CurrentlySelectedInvSlot];
                    break;
                case CurrentOpenTab.EquipmentChestUI_Melee:
                    GameManager.playerGUI.EquipmentChestMeleeSlot.GetNode<TextureRect>("TextureRect").Texture =
                        GameManager.playerGUI.EquipmentSlots[GameManager.playerGUI.CurrentlySelectedInvSlot].item.ItemSlotTexture;

                    if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onUnequip();
                    GameManager.MeleeItemEquipped = GameManager.AvailableSwords[GameManager.playerGUI.CurrentlySelectedInvSlot];
                    GameManager.MeleeItemEquipped.onEquip();
                    GameManager.playerGUI.OverMelee.Texture = GameManager.MeleeItemEquipped.ItemSlotTexture;
                    break;
                case CurrentOpenTab.EquipmentChestUI_Range:
                    GameManager.playerGUI.EquipmentChestRangeSlot.GetNode<TextureRect>("TextureRect").Texture =
                        GameManager.playerGUI.EquipmentSlots[GameManager.playerGUI.CurrentlySelectedInvSlot].item.ItemSlotTexture;

                    if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onUnequip();
                    GameManager.RangeItemEquipped = GameManager.AvailableRanges[GameManager.playerGUI.CurrentlySelectedInvSlot];
                    GameManager.RangeItemEquipped.onEquip();
                    GameManager.playerGUI.OverRange.Texture = GameManager.RangeItemEquipped.ItemSlotTexture;
                    break;
                case CurrentOpenTab.EquipmentChestUI_Magic:
                    GameManager.playerGUI.EquipmentChestMagicSlot.GetNode<TextureRect>("TextureRect").Texture =
                        GameManager.playerGUI.EquipmentSlots[GameManager.playerGUI.CurrentlySelectedInvSlot].item.ItemSlotTexture;

                    if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onUnequip();
                    GameManager.MagicItemEquipped = GameManager.AvailableMagics[GameManager.playerGUI.CurrentlySelectedInvSlot];
                    GameManager.MagicItemEquipped.onEquip();
                    GameManager.playerGUI.OverMagic.Texture = GameManager.MagicItemEquipped.ItemSlotTexture;
                    break;
            }
        }
    }

    private void onClick()
    {
        GD.Print(doubleClicked);

        if (doubleClicked) onDoubleClick();
        doubleClicked = true;
        DoubleClickTimer.Start();
    }

    private void DoubleClickTimeOut()
    {
        doubleClicked = false;
        GD.Print("double click timedout");
    }
}