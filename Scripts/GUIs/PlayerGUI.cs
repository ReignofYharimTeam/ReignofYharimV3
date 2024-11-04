using Godot;
using System;
using System.Collections.Generic;

public enum CurrentOpenTab
{
    Closed,
    MainTab,
    InventoryTab_Material,
    InventoryTab_Ingredient,
    InventoryTab_KeyItem,

    EquipmentChestUI_Armour,
    EquipmentChestUI_Melee,
    EquipmentChestUI_Range,
    EquipmentChestUI_Magic,
    EquipmentChestUI_Accessory,
}

public partial class PlayerGUI : CanvasLayer
{
    private readonly String EQUIPMENT_TAB_STRING = "[center][color=#f7c316]EQUIPMENT[/color]";
    private readonly String MATERIALS_TAB_STRING = "[center][color=#999999]INVENTORY[/color]\r\n[color=#f7c316]MATERIALS[/color]";
    private readonly String INGREDIENT_TAB_STRING = "[center][color=#999999]INVENTORY[/color]\r\n[color=#f7c316]INGREDIENTS[/color]";
    private readonly String KEY_ITEMS_TAB_STRING = "[center][color=#999999]INVENTORY[/color]\r\n[color=#f7c316]KEY ITEMS[/color]";
    private readonly int MINIMUM_ITEM_SLOT = 40;
    private readonly int ITEM_SLOT_ROW_NUM = 8;
    private readonly int ACCESSORYSLOT_ROW_NUM = 4;

    [Export] public TextureRect OverMelee;
    [Export] public TextureRect OverRange;
    [Export] public TextureRect OverMagic;

    [Export] public PackedScene ItemSlotBase;
    [Export] public PackedScene EquipmentSlotBase;
    [Export] public Texture2D selectedSlotTex;
    [Export] public Texture2D unselectedSlotTex;

    [Export] public PackedScene AccessorySlotBase;
    [Export] public Texture2D selectedAccessorySlot;
    [Export] public Texture2D unselectedAccessorySlot;

    [Export] public Texture2D selectedArmourSlot;
    [Export] public Texture2D unselectedArmourSlot;

    [Export] public Texture2D selectedMeleeSlot;
    [Export] public Texture2D unselectedMeleeSlot;

    [Export] public Texture2D selectedRangeSlot;
    [Export] public Texture2D unselectedRangeSlot;

    [Export] public Texture2D selectedMagicSlot;
    [Export] public Texture2D unselectedMagicSlot;

    [Export] public TextureProgressBar HealthBar;
    [Export] public TextureProgressBar ManaBar;
    [Export] public TextureRect HeartOverlay;
    [Export] public TextureRect Heart;

    [Export] public AnimationPlayer HeartPlayer;
    [Export] public AnimationPlayer ManaPlayer;
    [Export] public AnimationPlayer MoneyPlayer;

    [Export] public Label moneyCounter;

    [Export] public TextureRect Hotbar;

    [Export] public GridContainer BuffSlots;

    [Export] public Control InventoryUI;
    [Export] public Control MainTab;
    [Export] public Control InventoryTab;
    [Export] public RichTextLabel SideTabLabel;
    [Export] public RichTextLabel TabLabel;

    [Export] public Control InventoryTabGridContainer;
    [Export] public Control AccessoryTabGridContainer;

    [Export] public Control EquipmentChestUI;
    [Export] public TextureButton EquipmentChestArmourSlot;
    [Export] public TextureButton EquipmentChestMeleeSlot;
    [Export] public TextureButton EquipmentChestRangeSlot;
    [Export] public TextureButton EquipmentChestMagicSlot;
    [Export] public GridContainer EquipmentChestAccessoryGrid;
    [Export] public TextureButton EquipmentChestArmourButton;
    [Export] public TextureButton EquipmentChestMeleeButton;
    [Export] public TextureButton EquipmentChestRangeButton;
    [Export] public TextureButton EquipmentChestMagicButton;
    [Export] public TextureButton EquipmentChestAccessoryButton;
    [Export] public GridContainer EquipmentChestEquipmentSlotGrid;
    [Export] public RichTextLabel EquipmentChestDescriptionLabel;

    [Export] public Control Flash;
    [Export] public AnimationPlayer FlashAnimator;

    [Export] public PackedScene buffSlot;

    public CurrentOpenTab CurrentTab = CurrentOpenTab.Closed;
    public int CurrentlySelectedInvSlot = 0;

    public bool Beat = false;
    public bool UnBeating = false;
    public float HeartCrackVisibility = 0;
    public int BeatCount = 0;

    public bool inventoryOpened = false;
    public bool equipmentChestOpened = false;
    public bool equipmentChestAccessoryEquipping = false;

    public List<ItemSlot> InventorySlots;
    public List<EquipmentSlot> EquipmentSlots;
    public List<AccessorySlot> AccessorySlots;

    private int AccessoryItemLocation;

    public override void _Ready()
    {
        FlashAnimator.Play("Flash");
        HeartPlayer.Play("HeartMotion");
        ManaPlayer.Play("ManaMotion");
        MoneyPlayer.Play("MoneyMotion");

        InventorySlots = new List<ItemSlot>();
        EquipmentSlots = new List<EquipmentSlot>();
        AccessorySlots = new List<AccessorySlot>();

        foreach (var slot in InventoryTabGridContainer.GetChildren())
        {
            InventorySlots.Add(slot.GetNode<ItemSlot>("."));
        }

        foreach (var slot in EquipmentChestEquipmentSlotGrid.GetChildren())
        {
            EquipmentSlots.Add(slot.GetNode<EquipmentSlot>("."));
        }

        for (int i = 0; i < GameManager.MaximumAccessoriesAllowed; i++)
        {
            AccessorySlot slot = AccessorySlotBase.Instantiate<AccessorySlot>();
            AccessoryTabGridContainer.AddChild(slot);

            AccessorySlots.Add(slot);
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        ItemStack wulfrumChips = GameManager.MaterialInventory.Find(x => x.Item.ItemName.Equals("Wulfrum Chips"));

        if (wulfrumChips != null)
        {
            moneyCounter.Text = wulfrumChips.Num.ToString();
        } else
        {
            moneyCounter.Text = "0";
        }

        if (Input.IsActionJustPressed("UI_Inventory_ToggleOpen"))
        {
            if (equipmentChestOpened)
            {
                equipmentChestOpened = false;
                EquipmentChestUI.Hide();
                EquipmentChestDescriptionLabel.Hide();
            }
            else
            {
                inventoryOpened = !inventoryOpened;
                if (inventoryOpened) OpenInventory();
                else CloseInventory();
            }
        }

        if (!inventoryOpened && !equipmentChestOpened && GameManager.CanSwapItem)
        {
            if (Input.IsActionJustPressed("UI_HotbarSelectMelee") && GameManager.CurrentlySelectedHotbar != HotbarValues.Melee)
            {
                switch (GameManager.CurrentlySelectedHotbar)
                {
                    case HotbarValues.Range:
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onUnequip();
                        break;
                    case HotbarValues.Magic:
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onUnequip();
                        break;
                }

                Hotbar.Texture = GameManager.manager.MeleeSelectedSlot;
                GameManager.CurrentlySelectedHotbar = HotbarValues.Melee;
                GameManager.playerScript.Hand.RotationDegrees = 0;
                if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onEquip();
            }
            if (Input.IsActionJustPressed("UI_HotbarSelectRange") && GameManager.CurrentlySelectedHotbar != HotbarValues.Range)
            {
                switch (GameManager.CurrentlySelectedHotbar)
                {
                    case HotbarValues.Melee:
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onUnequip();
                        break;
                    case HotbarValues.Magic:
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onUnequip();
                        break;
                }

                Hotbar.Texture = GameManager.manager.RangeSelectedSlot;
                GameManager.CurrentlySelectedHotbar = HotbarValues.Range;
                GameManager.playerScript.Hand.RotationDegrees = 0;
                if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onEquip();
            }
            if (Input.IsActionJustPressed("UI_HotbarSelectMagic") && GameManager.CurrentlySelectedHotbar != HotbarValues.Magic)
            {
                switch (GameManager.CurrentlySelectedHotbar)
                {
                    case HotbarValues.Melee:
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onUnequip();
                        break;
                    case HotbarValues.Range:
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onUnequip();
                        break;
                }

                Hotbar.Texture = GameManager.manager.MagicSelectedSlot;
                GameManager.CurrentlySelectedHotbar = HotbarValues.Magic;
                GameManager.playerScript.Hand.RotationDegrees = 0;
                if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onEquip();
            }
            if (Input.IsActionJustPressed("UI_HotbarSelectMoveRight"))
            {
                switch (GameManager.CurrentlySelectedHotbar)
                {
                    case HotbarValues.Melee:
                        Hotbar.Texture = GameManager.manager.RangeSelectedSlot;
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onUnequip();
                        GameManager.CurrentlySelectedHotbar = HotbarValues.Range;
                        GameManager.playerScript.Hand.RotationDegrees = 0;
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onEquip();
                        break;
                    case HotbarValues.Range:
                        Hotbar.Texture = GameManager.manager.MagicSelectedSlot;
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onUnequip();
                        GameManager.CurrentlySelectedHotbar = HotbarValues.Magic;
                        GameManager.playerScript.Hand.RotationDegrees = 0;
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onEquip();
                        break;
                    case HotbarValues.Magic:
                        Hotbar.Texture = GameManager.manager.MeleeSelectedSlot;
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onUnequip();
                        GameManager.CurrentlySelectedHotbar = HotbarValues.Melee;
                        GameManager.playerScript.Hand.RotationDegrees = 0;
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onEquip();
                        break;
                }
            }
            if (Input.IsActionJustPressed("UI_HotbarSelectMoveLeft"))
            {
                switch (GameManager.CurrentlySelectedHotbar)
                {
                    case HotbarValues.Melee:
                        Hotbar.Texture = GameManager.manager.MagicSelectedSlot;
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onUnequip();
                        GameManager.CurrentlySelectedHotbar = HotbarValues.Magic;
                        GameManager.playerScript.Hand.RotationDegrees = 0;
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onEquip();
                        break;
                    case HotbarValues.Range:
                        Hotbar.Texture = GameManager.manager.MeleeSelectedSlot;
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onUnequip();
                        GameManager.CurrentlySelectedHotbar = HotbarValues.Melee;
                        GameManager.playerScript.Hand.RotationDegrees = 0;
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onEquip();
                        break;
                    case HotbarValues.Magic:
                        Hotbar.Texture = GameManager.manager.RangeSelectedSlot;
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onUnequip();
                        GameManager.CurrentlySelectedHotbar = HotbarValues.Range;
                        GameManager.playerScript.Hand.RotationDegrees = 0;
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onEquip();
                        break;
                }
            }
        }

        if (inventoryOpened && equipmentChestOpened)
        {
            GD.PrintErr("Both Inventory and EquipmentChest opened is set to true!");
        }
        else if (equipmentChestAccessoryEquipping)
        {
            int currentSlot = CurrentlySelectedInvSlot;

            if (Input.IsActionJustPressed("UI_SelectionMoveUp")) CurrentlySelectedInvSlot -= ACCESSORYSLOT_ROW_NUM;
            else if (Input.IsActionJustPressed("UI_SelectionMoveDown")) CurrentlySelectedInvSlot += ACCESSORYSLOT_ROW_NUM;
            else if (Input.IsActionJustPressed("UI_SelectionMoveLeft")) CurrentlySelectedInvSlot -= 1;
            else if (Input.IsActionJustPressed("UI_SelectionMoveRight")) CurrentlySelectedInvSlot += 1;


            if (CurrentlySelectedInvSlot < 0) CurrentlySelectedInvSlot = 0;
            if (CurrentlySelectedInvSlot > AccessorySlots.Count - 1) CurrentlySelectedInvSlot = AccessorySlots.Count - 1;

            AccessorySlots[currentSlot].TextureNormal = unselectedAccessorySlot;
            AccessorySlots[CurrentlySelectedInvSlot].TextureNormal = selectedAccessorySlot;

            if (Input.IsActionJustPressed("UI_EquipmentChest_EquipCurrentlySelected"))
            {
                AccessorySlots[CurrentlySelectedInvSlot].ItemImgContainer.Texture = GameManager.AvailableAccessories[AccessoryItemLocation].ItemSlotTexture;
                GameManager.EquippedAccessories[CurrentlySelectedInvSlot] = GameManager.AvailableAccessories[AccessoryItemLocation];
                AccessorySlots[CurrentlySelectedInvSlot].item = GameManager.AvailableAccessories[AccessoryItemLocation];

                AccessorySlots[CurrentlySelectedInvSlot].TextureNormal = unselectedAccessorySlot;
                AccessoryItemLocation = 0;
                equipmentChestAccessoryEquipping = false;

                CurrentlySelectedInvSlot = 0;
                EquipmentSlots[CurrentlySelectedInvSlot].TextureNormal = selectedSlotTex;

            }
            else if (Input.IsActionJustPressed("UI_EquipmentChest_DeselectCurrentlyEquiping"))
            {
                AccessorySlots[CurrentlySelectedInvSlot].TextureNormal = unselectedAccessorySlot;
                AccessoryItemLocation = 0;
                equipmentChestAccessoryEquipping = false;

                CurrentlySelectedInvSlot = 0;
                EquipmentSlots[CurrentlySelectedInvSlot].TextureNormal = selectedSlotTex;
            }
        }
        else if (equipmentChestOpened)
        {
            if (Input.IsActionJustPressed("UI_InventoryLeft"))
            {
                switch (CurrentTab)
                {
                    case CurrentOpenTab.EquipmentChestUI_Melee:
                        EquipmentChestArmourButtonPressed();
                        break;
                    case CurrentOpenTab.EquipmentChestUI_Range:
                        EquipmentChestMeleeButtonPressed();
                        break;
                    case CurrentOpenTab.EquipmentChestUI_Magic:
                        EquipmentChestRangeButtonPressed();
                        break;
                    case CurrentOpenTab.EquipmentChestUI_Accessory:
                        EquipmentChestMagicButtonPressed();
                        break;
                }
            } 
            else if (Input.IsActionJustPressed("UI_InventoryRight"))
            {
                switch (CurrentTab)
                {
                    case CurrentOpenTab.EquipmentChestUI_Armour:
                        EquipmentChestMeleeButtonPressed();
                        break;
                    case CurrentOpenTab.EquipmentChestUI_Melee:
                        EquipmentChestRangeButtonPressed();
                        break;
                    case CurrentOpenTab.EquipmentChestUI_Range:
                        EquipmentChestMagicButtonPressed();
                        break;
                    case CurrentOpenTab.EquipmentChestUI_Magic:
                        EquipmentChestAccessoryButtonPressed();
                        break;
                }
            }

            if (Input.IsActionJustPressed("UI_EquipmentChest_EquipCurrentlySelected"))
            {
                if (CurrentTab != CurrentOpenTab.EquipmentChestUI_Accessory)
                {
                    if (EquipmentSlots[CurrentlySelectedInvSlot].item != null)
                    {
                        switch (CurrentTab)
                        {
                            case CurrentOpenTab.EquipmentChestUI_Armour:
                                EquipmentChestArmourSlot.GetNode<TextureRect>("TextureRect").Texture = EquipmentSlots[CurrentlySelectedInvSlot].item.ItemSlotTexture;
                                GameManager.ArmourEquipped = GameManager.AvailableArmours[CurrentlySelectedInvSlot];
                                break;
                            case CurrentOpenTab.EquipmentChestUI_Melee:
                                EquipmentChestMeleeSlot.GetNode<TextureRect>("TextureRect").Texture = EquipmentSlots[CurrentlySelectedInvSlot].item.ItemSlotTexture;
                                if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onUnequip();
                                GameManager.MeleeItemEquipped = GameManager.AvailableSwords[CurrentlySelectedInvSlot];
                                GameManager.MeleeItemEquipped.onEquip();
                                OverMelee.Texture = GameManager.MeleeItemEquipped.ItemSlotTexture;
                                break;
                            case CurrentOpenTab.EquipmentChestUI_Range:
                                EquipmentChestRangeSlot.GetNode<TextureRect>("TextureRect").Texture = EquipmentSlots[CurrentlySelectedInvSlot].item.ItemSlotTexture;
                                if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onUnequip();
                                GameManager.RangeItemEquipped = GameManager.AvailableRanges[CurrentlySelectedInvSlot];
                                GameManager.RangeItemEquipped.onEquip();
                                OverRange.Texture = GameManager.RangeItemEquipped.ItemSlotTexture;
                                break;
                            case CurrentOpenTab.EquipmentChestUI_Magic:
                                EquipmentChestMagicSlot.GetNode<TextureRect>("TextureRect").Texture = EquipmentSlots[CurrentlySelectedInvSlot].item.ItemSlotTexture;
                                if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onUnequip();
                                GameManager.MagicItemEquipped = GameManager.AvailableMagics[CurrentlySelectedInvSlot];
                                GameManager.MagicItemEquipped.onEquip();
                                OverMagic.Texture = GameManager.MagicItemEquipped.ItemSlotTexture;
                                break;
                        }
                    }
                } else if (CurrentTab == CurrentOpenTab.EquipmentChestUI_Accessory && EquipmentSlots[CurrentlySelectedInvSlot].item != null)
                {
                    equipmentChestAccessoryEquipping = true;
                    EquipmentSlots[CurrentlySelectedInvSlot].TextureNormal = unselectedSlotTex;
                    AccessoryItemLocation = CurrentlySelectedInvSlot;
                    CurrentlySelectedInvSlot = 0;
                }
            }
            int currentSlot = CurrentlySelectedInvSlot;

            if (Input.IsActionJustPressed("UI_SelectionMoveUp")) CurrentlySelectedInvSlot -= ITEM_SLOT_ROW_NUM;
            else if (Input.IsActionJustPressed("UI_SelectionMoveDown")) CurrentlySelectedInvSlot += ITEM_SLOT_ROW_NUM;
            else if (Input.IsActionJustPressed("UI_SelectionMoveLeft")) CurrentlySelectedInvSlot -= 1;
            else if (Input.IsActionJustPressed("UI_SelectionMoveRight")) CurrentlySelectedInvSlot += 1;


            if (CurrentlySelectedInvSlot < 0) CurrentlySelectedInvSlot = 0;
            if (CurrentlySelectedInvSlot > EquipmentSlots.Count - 1) CurrentlySelectedInvSlot = EquipmentSlots.Count - 1;
            EquipmentSlots[currentSlot].TextureNormal = unselectedSlotTex;
            EquipmentSlots[CurrentlySelectedInvSlot].TextureNormal = selectedSlotTex;

            if (EquipmentSlots[currentSlot].item != null)
                GameManager.playerGUI.EquipmentChestDescriptionLabel.Text =
                    "[font_size=30][center]" + EquipmentSlots[currentSlot].item.ItemName + "[/center][font_size=25]\n"
                    + EquipmentSlots[currentSlot].item.ItemDescription;
            else GameManager.playerGUI.EquipmentChestDescriptionLabel.Text = string.Empty;
        }
        else if (inventoryOpened)
        {
            if (CurrentTab == CurrentOpenTab.InventoryTab_Material ||
                CurrentTab == CurrentOpenTab.InventoryTab_Ingredient ||
                CurrentTab == CurrentOpenTab.InventoryTab_KeyItem)
            {
                if (Input.IsActionJustPressed("UI_InventoryLeft"))
                {
                    if (CurrentTab == CurrentOpenTab.InventoryTab_KeyItem)
                    {
                        ShowIngredientsTab();
                    }
                    else if (CurrentTab == CurrentOpenTab.InventoryTab_Ingredient)
                    {
                        ShowMaterialsTab();
                    }
                }
                else if (Input.IsActionJustPressed("UI_InventoryRight"))
                {
                    if (CurrentTab == CurrentOpenTab.InventoryTab_Material)
                    {
                        ShowIngredientsTab();
                    }
                    else if (CurrentTab == CurrentOpenTab.InventoryTab_Ingredient)
                    {
                        ShowKeyItemsTab();
                    }
                }

                int currentSlot = CurrentlySelectedInvSlot;

                if (Input.IsActionJustPressed("UI_SelectionMoveUp")) CurrentlySelectedInvSlot -= ITEM_SLOT_ROW_NUM;
                else if (Input.IsActionJustPressed("UI_SelectionMoveDown")) CurrentlySelectedInvSlot += ITEM_SLOT_ROW_NUM;
                else if (Input.IsActionJustPressed("UI_SelectionMoveLeft")) CurrentlySelectedInvSlot -= 1;
                else if (Input.IsActionJustPressed("UI_SelectionMoveRight")) CurrentlySelectedInvSlot += 1;

                if (CurrentlySelectedInvSlot < 0) CurrentlySelectedInvSlot = 0;
                if (CurrentlySelectedInvSlot > InventorySlots.Count - 1) CurrentlySelectedInvSlot = InventorySlots.Count - 1;

                InventorySlots[currentSlot].TextureNormal = unselectedSlotTex;
                InventorySlots[CurrentlySelectedInvSlot].TextureNormal = selectedSlotTex;

                if (InventorySlots[currentSlot].item != null)
                    GameManager.playerGUI.SideTabLabel.Text =
                        "[font_size=30][center]" + InventorySlots[currentSlot].item.ItemName + "[color=#999999]("
                        + InventorySlots[currentSlot].ItemStackNumContainer.Text + ")[/color][/center][font_size=25]\n"
                        + InventorySlots[currentSlot].item.ItemDescription;
            }

            // TODO: when beastiary and the other thing is
            // added, make sure to set this up correctly
            if (Input.IsActionJustPressed("UI_TabMoveUp"))
            {
                MainTabButtonPressed();
            }
            if (Input.IsActionJustPressed("UI_TabMoveDown"))
            {
                InventoryTabButtonPressed();
            }
        }


        // SET HEALTH + MANA
        HealthBar.MaxValue = GameManager.playerScript.maxHealth;
        HealthBar.Value = GameManager.playerScript.health;
        ManaBar.MaxValue = GameManager.playerScript.maxMana;
        ManaBar.Value = GameManager.playerScript.mana;

        float HealthPercentage = (float)(HealthBar.Value / HealthBar.MaxValue);


        // HEART BEAT
        ShaderMaterial material = (ShaderMaterial)HeartOverlay.Material;

        if (Beat)
        {
            float scale = (float)Mathf.MoveToward(Heart.Scale.X, 1.2f, delta);
            Heart.Scale = new Vector2(scale, scale);
            if (HealthPercentage <= 0.75)
                HeartCrackVisibility = Mathf.MoveToward(HeartCrackVisibility, 1 - HealthPercentage, (float)delta * 4);

            if (scale == 1.2f && (HeartCrackVisibility == 1 - HealthPercentage || HealthPercentage >= 0.75))
            {
                UnBeating = true;
                Beat = false;
            }
        }

        if (UnBeating)
        {
            float scale = (float)Mathf.MoveToward(Heart.Scale.X, 1f, delta);
            Heart.Scale = new Vector2(scale, scale);
            HeartCrackVisibility = Mathf.MoveToward(HeartCrackVisibility, 0f, (float)delta * 4);

            if (scale == 1f && HeartCrackVisibility == 0)
                UnBeating = false;
        }

        material.SetShaderParameter("AlphaChannelMultiplier", HeartCrackVisibility);
    }


    //-- THESE FUNCTIONS ARE FOR THE EQUIPMENTCHESTUI
    public void OpenEquipmentChestUI()
    {
        equipmentChestOpened = true;
        EquipmentChestArmourButtonPressed();
        EquipmentChestUI.Show();
        EquipmentChestDescriptionLabel.Show();

        EquipmentChestArmourSlot.GetNode<TextureRect>("TextureRect").Texture = GameManager.ArmourEquipped != null ? GameManager.ArmourEquipped.ItemSlotTexture : null;
        EquipmentChestMeleeSlot.GetNode<TextureRect>("TextureRect").Texture = GameManager.MeleeItemEquipped != null ? GameManager.MeleeItemEquipped.ItemSlotTexture : null;
        EquipmentChestRangeSlot.GetNode<TextureRect>("TextureRect").Texture = GameManager.RangeItemEquipped != null ? GameManager.RangeItemEquipped.ItemSlotTexture : null;
        EquipmentChestMagicSlot.GetNode<TextureRect>("TextureRect").Texture = GameManager.MagicItemEquipped != null ? GameManager.MagicItemEquipped.ItemSlotTexture : null;

        foreach (var slot in AccessorySlots)
        {
            slot.QueueFree();
        }

        AccessorySlots.Clear();

        for (int i = 0; i < GameManager.MaximumAccessoriesAllowed; i++)
        {
            AccessorySlot slot = AccessorySlotBase.Instantiate<AccessorySlot>();
            EquipmentChestAccessoryGrid.AddChild(slot);

            AccessorySlots.Add(slot);
        }

        for (int i = 0; i < GameManager.EquippedAccessories.Count; i++)
        {
            AccessorySlots[i].ItemImgContainer.Texture = GameManager.EquippedAccessories[i].ItemSlotTexture;
            AccessorySlots[i].item = GameManager.EquippedAccessories[i];
        }
    }

    private void EquipmentChestArmourButtonPressed()
    {
        CurrentlySelectedInvSlot = 0;
        CurrentTab = CurrentOpenTab.EquipmentChestUI_Armour;

        EquipmentChestArmourButton.TextureNormal = selectedArmourSlot;
        EquipmentChestMeleeButton.TextureNormal = unselectedMeleeSlot;
        EquipmentChestRangeButton.TextureNormal = unselectedRangeSlot;
        EquipmentChestMagicButton.TextureNormal = unselectedMagicSlot;
        EquipmentChestAccessoryButton.TextureNormal = unselectedAccessorySlot;

        int requiredExtraInvSpace = EquipmentSlots.Count / ITEM_SLOT_ROW_NUM;

        if (GameManager.AvailableArmours.Count / ITEM_SLOT_ROW_NUM > MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM)
        {
            requiredExtraInvSpace = Mathf.CeilToInt(GameManager.AvailableArmours.Count / ITEM_SLOT_ROW_NUM) - (MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM);
        }

        if (requiredExtraInvSpace > EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < requiredExtraInvSpace * ITEM_SLOT_ROW_NUM; i++)
            {
                EquipmentSlot newSlot = EquipmentSlotBase.Instantiate<EquipmentSlot>();
                EquipmentChestEquipmentSlotGrid.AddChild(newSlot);
                EquipmentSlots.Add(newSlot);
            }
        }
        else if (requiredExtraInvSpace < EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < ((requiredExtraInvSpace - (EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)) * ITEM_SLOT_ROW_NUM); i++)
            {
                EquipmentSlots[EquipmentSlots.Count - 1].QueueFree();
                EquipmentSlots.RemoveAt(EquipmentSlots.Count - 1);
            }
        }

        for (int i = 0; i < EquipmentSlots.Count; i++)
        {
            EquipmentSlots[i].ItemImgContainer.Texture = null;
            EquipmentSlots[i].item = null;
            EquipmentSlots[i].slotNum = i;
            EquipmentSlots[i].TextureNormal = unselectedSlotTex;
        }

        for (int i = 0; i < GameManager.AvailableArmours.Count; i++)
        {
            EquipmentSlots[i].ItemImgContainer.Texture = GameManager.AvailableArmours[i].ItemSlotTexture;
            EquipmentSlots[i].item = GameManager.AvailableArmours[i];
        }
    }

    private void EquipmentChestMeleeButtonPressed()
    {
        CurrentlySelectedInvSlot = 0;
        CurrentTab = CurrentOpenTab.EquipmentChestUI_Melee;

        EquipmentChestArmourButton.TextureNormal = unselectedArmourSlot;
        EquipmentChestMeleeButton.TextureNormal = selectedMeleeSlot;
        EquipmentChestRangeButton.TextureNormal = unselectedRangeSlot;
        EquipmentChestMagicButton.TextureNormal = unselectedMagicSlot;
        EquipmentChestAccessoryButton.TextureNormal = unselectedAccessorySlot;

        int requiredExtraInvSpace = EquipmentSlots.Count / ITEM_SLOT_ROW_NUM;

        if (GameManager.AvailableSwords.Count / ITEM_SLOT_ROW_NUM > MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM)
        {
            requiredExtraInvSpace = Mathf.CeilToInt(GameManager.AvailableSwords.Count / ITEM_SLOT_ROW_NUM) - (MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM);
        }

        if (requiredExtraInvSpace > EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < requiredExtraInvSpace * ITEM_SLOT_ROW_NUM; i++)
            {
                EquipmentSlot newSlot = EquipmentSlotBase.Instantiate<EquipmentSlot>();
                EquipmentChestEquipmentSlotGrid.AddChild(newSlot);
                EquipmentSlots.Add(newSlot);
            }
        }
        else if (requiredExtraInvSpace < EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < ((requiredExtraInvSpace - (EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)) * ITEM_SLOT_ROW_NUM); i++)
            {
                EquipmentSlots[EquipmentSlots.Count - 1].QueueFree();
                EquipmentSlots.RemoveAt(EquipmentSlots.Count - 1);
            }
        }

        for (int i = 0; i < EquipmentSlots.Count; i++)
        {
            EquipmentSlots[i].ItemImgContainer.Texture = null;
            EquipmentSlots[i].item = null;
            EquipmentSlots[i].slotNum = i;
            EquipmentSlots[i].TextureNormal = unselectedSlotTex;
        }

        for (int i = 0; i < GameManager.AvailableSwords.Count; i++)
        {
            EquipmentSlots[i].ItemImgContainer.Texture = GameManager.AvailableSwords[i].ItemSlotTexture;
            EquipmentSlots[i].item = GameManager.AvailableSwords[i];
        }
    }

    private void EquipmentChestRangeButtonPressed()
    {
        CurrentlySelectedInvSlot = 0;
        CurrentTab = CurrentOpenTab.EquipmentChestUI_Range;

        EquipmentChestArmourButton.TextureNormal = unselectedArmourSlot;
        EquipmentChestMeleeButton.TextureNormal = unselectedMeleeSlot;
        EquipmentChestRangeButton.TextureNormal = selectedRangeSlot;
        EquipmentChestMagicButton.TextureNormal = unselectedMagicSlot;
        EquipmentChestAccessoryButton.TextureNormal = unselectedAccessorySlot;

        int requiredExtraInvSpace = EquipmentSlots.Count / ITEM_SLOT_ROW_NUM;

        if (GameManager.AvailableRanges.Count / ITEM_SLOT_ROW_NUM > MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM)
        {
            requiredExtraInvSpace = Mathf.CeilToInt(GameManager.AvailableRanges.Count / ITEM_SLOT_ROW_NUM) - (MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM);
        }

        if (requiredExtraInvSpace > EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < requiredExtraInvSpace * ITEM_SLOT_ROW_NUM; i++)
            {
                EquipmentSlot newSlot = EquipmentSlotBase.Instantiate<EquipmentSlot>();
                EquipmentChestEquipmentSlotGrid.AddChild(newSlot);
                EquipmentSlots.Add(newSlot);
            }
        }
        else if (requiredExtraInvSpace < EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < ((requiredExtraInvSpace - (EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)) * ITEM_SLOT_ROW_NUM); i++)
            {
                EquipmentSlots[EquipmentSlots.Count - 1].QueueFree();
                EquipmentSlots.RemoveAt(EquipmentSlots.Count - 1);
            }
        }

        for (int i = 0; i < EquipmentSlots.Count; i++)
        {
            EquipmentSlots[i].ItemImgContainer.Texture = null;
            EquipmentSlots[i].item = null;
            EquipmentSlots[i].slotNum = i;
            EquipmentSlots[i].TextureNormal = unselectedSlotTex;
        }

        for (int i = 0; i < GameManager.AvailableRanges.Count; i++)
        {
            EquipmentSlots[i].ItemImgContainer.Texture = GameManager.AvailableRanges[i].ItemSlotTexture;
            EquipmentSlots[i].item = GameManager.AvailableRanges[i];
        }
    }

    private void EquipmentChestMagicButtonPressed()
    {
        CurrentlySelectedInvSlot = 0;
        CurrentTab = CurrentOpenTab.EquipmentChestUI_Magic;

        EquipmentChestArmourButton.TextureNormal = unselectedArmourSlot;
        EquipmentChestMeleeButton.TextureNormal = unselectedMeleeSlot;
        EquipmentChestRangeButton.TextureNormal = unselectedRangeSlot;
        EquipmentChestMagicButton.TextureNormal = selectedMagicSlot;
        EquipmentChestAccessoryButton.TextureNormal = unselectedAccessorySlot;

        int requiredExtraInvSpace = EquipmentSlots.Count / ITEM_SLOT_ROW_NUM;

        if (GameManager.AvailableMagics.Count / ITEM_SLOT_ROW_NUM > MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM)
        {
            requiredExtraInvSpace = Mathf.CeilToInt(GameManager.AvailableMagics.Count / ITEM_SLOT_ROW_NUM) - (MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM);
        }

        if (requiredExtraInvSpace > EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < requiredExtraInvSpace * ITEM_SLOT_ROW_NUM; i++)
            {
                EquipmentSlot newSlot = EquipmentSlotBase.Instantiate<EquipmentSlot>();
                EquipmentChestEquipmentSlotGrid.AddChild(newSlot);
                EquipmentSlots.Add(newSlot);
            }
        }
        else if (requiredExtraInvSpace < EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < ((requiredExtraInvSpace - (EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)) * ITEM_SLOT_ROW_NUM); i++)
            {
                EquipmentSlots[EquipmentSlots.Count - 1].QueueFree();
                EquipmentSlots.RemoveAt(EquipmentSlots.Count - 1);
            }
        }

        for (int i = 0; i < EquipmentSlots.Count; i++)
        {
            EquipmentSlots[i].ItemImgContainer.Texture = null;
            EquipmentSlots[i].item = null;
            EquipmentSlots[i].slotNum = i;
            EquipmentSlots[i].TextureNormal = unselectedSlotTex;
        }

        for (int i = 0; i < GameManager.AvailableMagics.Count; i++)
        {
            EquipmentSlots[i].ItemImgContainer.Texture = GameManager.AvailableMagics[i].ItemSlotTexture;
            EquipmentSlots[i].item = GameManager.AvailableMagics[i];
        }
    }

    private void EquipmentChestAccessoryButtonPressed()
    {
        CurrentlySelectedInvSlot = 0;
        CurrentTab = CurrentOpenTab.EquipmentChestUI_Accessory;

        EquipmentChestArmourButton.TextureNormal = unselectedArmourSlot;
        EquipmentChestMeleeButton.TextureNormal = unselectedMeleeSlot;
        EquipmentChestRangeButton.TextureNormal = unselectedRangeSlot;
        EquipmentChestMagicButton.TextureNormal = unselectedMagicSlot;
        EquipmentChestAccessoryButton.TextureNormal = selectedAccessorySlot;

        int requiredExtraInvSpace = EquipmentSlots.Count / ITEM_SLOT_ROW_NUM;

        if (GameManager.AvailableAccessories.Count / ITEM_SLOT_ROW_NUM > MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM)
        {
            requiredExtraInvSpace = Mathf.CeilToInt(GameManager.AvailableAccessories.Count / ITEM_SLOT_ROW_NUM) - (MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM);
        }

        if (requiredExtraInvSpace > EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < requiredExtraInvSpace * ITEM_SLOT_ROW_NUM; i++)
            {
                EquipmentSlot newSlot = EquipmentSlotBase.Instantiate<EquipmentSlot>();
                EquipmentChestEquipmentSlotGrid.AddChild(newSlot);
                EquipmentSlots.Add(newSlot);
            }
        }
        else if (requiredExtraInvSpace < EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < ((requiredExtraInvSpace - (EquipmentSlots.Count / ITEM_SLOT_ROW_NUM)) * ITEM_SLOT_ROW_NUM); i++)
            {
                EquipmentSlots[EquipmentSlots.Count - 1].QueueFree();
                EquipmentSlots.RemoveAt(EquipmentSlots.Count - 1);
            }
        }

        for (int i = 0; i < EquipmentSlots.Count; i++)
        {
            EquipmentSlots[i].ItemImgContainer.Texture = null;
            EquipmentSlots[i].item = null;
            EquipmentSlots[i].slotNum = i;
            EquipmentSlots[i].TextureNormal = unselectedSlotTex;
        }

        for (int i = 0; i < GameManager.AvailableAccessories.Count; i++)
        {
            EquipmentSlots[i].ItemImgContainer.Texture = GameManager.AvailableAccessories[i].ItemSlotTexture;
            EquipmentSlots[i].item = GameManager.AvailableAccessories[i];
        }
    }


    //-- THESE FUNCTIONS ARE FOR THE PLAYERINVENTORY
    private void OpenInventory()
    {
        SideTabLabel.Text = string.Empty;
        TabLabel.Text = EQUIPMENT_TAB_STRING;
        CurrentTab = CurrentOpenTab.MainTab;

        InventoryUI.Show();
        MainTab.Show();
        SideTabLabel.Show();
        TabLabel.Show();
        MainTabButtonPressed();
    }

    private void CloseInventory()
    {
        CurrentTab = CurrentOpenTab.Closed;
        InventoryUI.Hide();
        MainTab.Hide();
        InventoryTab.Hide();
        SideTabLabel.Hide();
        TabLabel.Hide();
    }

    private void MainTabButtonPressed()
    {
        InventoryTab.Hide();
        MainTab.Show();

        TabLabel.Text = EQUIPMENT_TAB_STRING;
        CurrentTab = CurrentOpenTab.MainTab;

        foreach (var slot in AccessorySlots)
        {
            slot.QueueFree();
        }

        AccessorySlots.Clear();

        for (int i = 0; i < GameManager.MaximumAccessoriesAllowed; i++)
        {
            AccessorySlot slot = AccessorySlotBase.Instantiate<AccessorySlot>();
            AccessoryTabGridContainer.AddChild(slot);

            AccessorySlots.Add(slot);
        }

        for (int i = 0; i < GameManager.EquippedAccessories.Count; i++)
        {
            if (GameManager.EquippedAccessories[i] != null)
            {
                AccessorySlots[i].ItemImgContainer.Texture = GameManager.EquippedAccessories[i].ItemSlotTexture;
                AccessorySlots[i].item = GameManager.EquippedAccessories[i];
            }
        }
    }

    private void InventoryTabButtonPressed()
    {
        InventoryTab.Show();
        MainTab.Hide();

        ShowMaterialsTab();
    }

    private void ShowMaterialsTab()
    {
        CurrentlySelectedInvSlot = 0;
        CurrentTab = CurrentOpenTab.InventoryTab_Material;

        TabLabel.Text = MATERIALS_TAB_STRING;

        int requiredExtraInvSpace = InventorySlots.Count / ITEM_SLOT_ROW_NUM;

        if (GameManager.MaterialInventory.Count / ITEM_SLOT_ROW_NUM > MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM)
        {
            requiredExtraInvSpace = Mathf.CeilToInt(GameManager.MaterialInventory.Count / ITEM_SLOT_ROW_NUM) - (MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM);
        }

        if (requiredExtraInvSpace > InventorySlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < requiredExtraInvSpace * ITEM_SLOT_ROW_NUM; i++)
            {
                ItemSlot newSlot = ItemSlotBase.Instantiate<ItemSlot>();
                InventoryTabGridContainer.AddChild(newSlot);

                InventorySlots.Add(newSlot);
            }
        }
        else if (requiredExtraInvSpace < InventorySlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < ((requiredExtraInvSpace - (InventorySlots.Count / ITEM_SLOT_ROW_NUM)) * ITEM_SLOT_ROW_NUM); i++)
            {
                InventorySlots[InventorySlots.Count - 1].QueueFree();
                InventorySlots.RemoveAt(InventorySlots.Count - 1);
            }
        }

        for (int i = 0; i < InventorySlots.Count; i++)
        {
            InventorySlots[i].ItemImgContainer.Texture = null;
            InventorySlots[i].ItemStackNumContainer.Text = string.Empty;
            InventorySlots[i].TextureNormal = unselectedSlotTex;
            InventorySlots[i].item = null;
            InventorySlots[i].slotNum = i;
        }

        for (int i = 0; i < GameManager.MaterialInventory.Count; i++)
        {
            InventorySlots[i].ItemImgContainer.Texture = GameManager.MaterialInventory[i].Item.ItemSlotTexture;
            InventorySlots[i].ItemStackNumContainer.Text = GameManager.MaterialInventory[i].Num.ToString();
            InventorySlots[i].item = GameManager.MaterialInventory[i].Item;
        }
    }

    private void ShowIngredientsTab()
    {
        CurrentlySelectedInvSlot = 0;
        CurrentTab = CurrentOpenTab.InventoryTab_Ingredient;

        TabLabel.Text = INGREDIENT_TAB_STRING;

        int requiredExtraInvSpace = InventorySlots.Count / ITEM_SLOT_ROW_NUM;

        if (GameManager.IngredientInventory.Count / ITEM_SLOT_ROW_NUM > MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM)
        {
            requiredExtraInvSpace = Mathf.CeilToInt(GameManager.IngredientInventory.Count / ITEM_SLOT_ROW_NUM) - (MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM);
        }

        if (requiredExtraInvSpace > InventorySlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < requiredExtraInvSpace * ITEM_SLOT_ROW_NUM; i++)
            {
                ItemSlot newSlot = ItemSlotBase.Instantiate<ItemSlot>();
                InventoryTabGridContainer.AddChild(newSlot);

                InventorySlots.Add(newSlot);
            }
        }
        else if (requiredExtraInvSpace < InventorySlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < ((requiredExtraInvSpace - (InventorySlots.Count / ITEM_SLOT_ROW_NUM)) * ITEM_SLOT_ROW_NUM); i++)
            {
                InventorySlots[InventorySlots.Count - 1].QueueFree();
                InventorySlots.RemoveAt(InventorySlots.Count - 1);
            }
        }

        for (int i = 0; i < InventorySlots.Count; i++)
        {
            InventorySlots[i].ItemImgContainer.Texture = null;
            InventorySlots[i].ItemStackNumContainer.Text = string.Empty;
            InventorySlots[i].TextureNormal = unselectedSlotTex;
            InventorySlots[i].item = null;
            InventorySlots[i].slotNum = i;
        }

        for (int i = 0; i < GameManager.IngredientInventory.Count; i++)
        {
            InventorySlots[i].ItemImgContainer.Texture = GameManager.IngredientInventory[i].Item.ItemSlotTexture;
            InventorySlots[i].ItemStackNumContainer.Text = GameManager.IngredientInventory[i].Num.ToString();
            InventorySlots[i].item = GameManager.IngredientInventory[i].Item;
        }
    }

    private void ShowKeyItemsTab()
    {
        CurrentlySelectedInvSlot = 0;
        CurrentTab = CurrentOpenTab.InventoryTab_KeyItem;

        TabLabel.Text = KEY_ITEMS_TAB_STRING;

        int requiredExtraInvSpace = InventorySlots.Count / ITEM_SLOT_ROW_NUM;

        if (GameManager.KeyItemInventory.Count / ITEM_SLOT_ROW_NUM > MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM)
        {
            requiredExtraInvSpace = Mathf.CeilToInt(GameManager.KeyItemInventory.Count / ITEM_SLOT_ROW_NUM) - (MINIMUM_ITEM_SLOT / ITEM_SLOT_ROW_NUM);
        }

        if (requiredExtraInvSpace > InventorySlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < requiredExtraInvSpace * ITEM_SLOT_ROW_NUM; i++)
            {
                ItemSlot newSlot = ItemSlotBase.Instantiate<ItemSlot>();
                InventoryTabGridContainer.AddChild(newSlot);

                InventorySlots.Add(newSlot);
            }
        }
        else if (requiredExtraInvSpace < InventorySlots.Count / ITEM_SLOT_ROW_NUM)
        {
            for (int i = 0; i < ((requiredExtraInvSpace - (InventorySlots.Count / ITEM_SLOT_ROW_NUM)) * ITEM_SLOT_ROW_NUM); i++)
            {
                InventorySlots[InventorySlots.Count - 1].QueueFree();
                InventorySlots.RemoveAt(InventorySlots.Count - 1);
            }
        }

        for (int i = 0; i < InventorySlots.Count; i++)
        {
            InventorySlots[i].ItemImgContainer.Texture = null;
            InventorySlots[i].ItemStackNumContainer.Text = string.Empty;
            InventorySlots[i].TextureNormal = unselectedSlotTex;
            InventorySlots[i].item = null;
            InventorySlots[i].slotNum = i;
        }

        for (int i = 0; i < GameManager.KeyItemInventory.Count; i++)
        {
            InventorySlots[i].ItemImgContainer.Texture = GameManager.KeyItemInventory[i].Item.ItemSlotTexture;
            InventorySlots[i].ItemStackNumContainer.Text = GameManager.KeyItemInventory[i].Num.ToString();
            InventorySlots[i].item = GameManager.KeyItemInventory[i].Item;
        }
    }


    //-- THIS IS FOR THE HEARTBEAT ON THE OVERLAY
    private void HeartBeat()
    {
        BeatCount++;
        float HealthPercentage = (float)GameManager.playerScript.health / (float)GameManager.playerScript.maxHealth;
        if (!Beat && !UnBeating && HealthPercentage <= 1 && HealthPercentage > 0.75 && BeatCount >= 6)
        {
            Beat = true;
            BeatCount = 0;
        }
        else if (!Beat && !UnBeating && HealthPercentage <= 0.75 && HealthPercentage > 0.5 && BeatCount >= 4)
        {
            Beat = true;
            BeatCount = 0;
        }
        else if (!Beat && !UnBeating && HealthPercentage <= 0.5 && HealthPercentage > 0.25 && BeatCount >= 2)
        {
            Beat = true;
            BeatCount = 0;
        }
        else if (!Beat && !UnBeating && HealthPercentage <= 0.25 && HealthPercentage >= 0 && BeatCount >= 1)
        {
            Beat = true;
            BeatCount = 0;
        }
    }
}
