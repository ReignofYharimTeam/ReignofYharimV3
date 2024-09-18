using Godot;
using System;

public partial class PlayerGUI : CanvasLayer
{
    private readonly String EQUIPMENT_TAB_STRING = "[center][color=#f7c316]EQUIPMENT[/color]";
    private readonly String MATERIALS_TAB_STRING = "[center][color=#999999]INVENTORY[/color]\r\n[color=#f7c316]MATERIALS[/color]";
    private readonly String INGREDIENT_TAB_STRING = "[center][color=#999999]INVENTORY[/color]\r\n[color=#f7c316]INGREDIENTS[/color]";
    private readonly String KEY_ITEMS_TAB_STRING = "[center][color=#999999]INVENTORY[/color]\r\n[color=#f7c316]KEY ITEMS[/color]";
    private readonly int MINIMUM_ITEM_SLOT = 35;
    private readonly int ITEM_SLOT_ROW_NUM = 7;

    [Export] public PackedScene ItemSlotBase;

    [Export] public TextureProgressBar HealthBar;
    [Export] public TextureProgressBar ManaBar;
    [Export] public TextureRect HeartOverlay;
    [Export] public TextureRect Heart;

    [Export] public AnimationPlayer HeartPlayer;
    [Export] public AnimationPlayer ManaPlayer;

    [Export] public TextureRect Hotbar;

    [Export] public Control InventoryUI;
    [Export] public Control MainTab;
    [Export] public Control InventoryTab;
    [Export] public RichTextLabel SideTabLabel;
    [Export] public RichTextLabel TabLabel;


    public bool Beat = false;
    public bool UnBeating = false;
    public float HeartCrackVisibility = 0;
    public int BeatCount = 0;

    public bool inventoryOpened = false;

    public override void _Ready()
    {
        HeartPlayer.Play("HeartMotion");
        ManaPlayer.Play("ManaMotion");
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Input.IsActionJustPressed("UI_Inventory_ToggleOpen"))
        {
            inventoryOpened = !inventoryOpened;
            if (inventoryOpened) OpenInventory();
            else CloseInventory();
        }

        if (Input.IsActionJustPressed("UI_HotbarSelectMelee"))
        {
            Hotbar.Texture = GameManager.manager.MeleeSelectedSlot;
            GameManager.CurrentlySelectedHotbar = HotbarValues.Melee;
        }
        if (Input.IsActionJustPressed("UI_HotbarSelectRange"))
        {
            Hotbar.Texture = GameManager.manager.RangeSelectedSlot;
            GameManager.CurrentlySelectedHotbar = HotbarValues.Range;
        }
        if (Input.IsActionJustPressed("UI_HotbarSelectMagic"))
        {
            Hotbar.Texture = GameManager.manager.MagicSelectedSlot;
            GameManager.CurrentlySelectedHotbar = HotbarValues.Magic;
        }
        if (Input.IsActionJustPressed("UI_HotbarSelectMoveRight"))
        {
            switch (GameManager.CurrentlySelectedHotbar)
            {
                case HotbarValues.Melee:
                    Hotbar.Texture = GameManager.manager.RangeSelectedSlot;
                    GameManager.CurrentlySelectedHotbar = HotbarValues.Range;
                    break;
                case HotbarValues.Range:
                    Hotbar.Texture = GameManager.manager.MagicSelectedSlot;
                    GameManager.CurrentlySelectedHotbar = HotbarValues.Magic;
                    break;
                case HotbarValues.Magic:
                    Hotbar.Texture = GameManager.manager.MeleeSelectedSlot;
                    GameManager.CurrentlySelectedHotbar = HotbarValues.Melee;
                    break;
            }
        }
        if (Input.IsActionJustPressed("UI_HotbarSelectMoveLeft"))
        {
            switch (GameManager.CurrentlySelectedHotbar)
            {
                case HotbarValues.Melee:
                    Hotbar.Texture = GameManager.manager.MagicSelectedSlot;
                    GameManager.CurrentlySelectedHotbar = HotbarValues.Magic;
                    break;
                case HotbarValues.Range:
                    Hotbar.Texture = GameManager.manager.MeleeSelectedSlot;
                    GameManager.CurrentlySelectedHotbar = HotbarValues.Melee;
                    break;
                case HotbarValues.Magic:
                    Hotbar.Texture = GameManager.manager.RangeSelectedSlot;
                    GameManager.CurrentlySelectedHotbar = HotbarValues.Range;
                    break;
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

    private void OpenInventory()
    {
        SideTabLabel.Text = string.Empty;
        TabLabel.Text = EQUIPMENT_TAB_STRING;

        InventoryUI.Show();
        MainTab.Show();
        SideTabLabel.Show();
        TabLabel.Show();
    }
    private void CloseInventory()
    {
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
    }

    private void InventoryTabButtonPressed()
    {
        InventoryTab.Show();
        MainTab.Hide();

        ShowMaterialsTab();
    }

    private void ShowMaterialsTab()
    {
        TabLabel.Text = MATERIALS_TAB_STRING;
    }

    private void ShowIngredientsTab()
    {
        TabLabel.Text = INGREDIENT_TAB_STRING;
    }
    private void ShowKeyItemsTab()
    {
        TabLabel.Text = KEY_ITEMS_TAB_STRING;
    }

    private void HeartBeat()
    {
        BeatCount++;
        float HealthPercentage = (float)GameManager.playerScript.health / (float)GameManager.playerScript.maxHealth;
        GD.Print(HealthPercentage);
        if (!Beat && !UnBeating && HealthPercentage <= 1 && HealthPercentage > 0.75 && BeatCount >= 6)
        {
            Beat = true;
            BeatCount = 0;
            GD.Print("beat 6 tick");
        }
        else if (!Beat && !UnBeating && HealthPercentage <= 0.75 && HealthPercentage > 0.5 && BeatCount >= 4)
        {
            Beat = true;
            BeatCount = 0;
            GD.Print("beat 4 tick");
        }
        else if (!Beat && !UnBeating && HealthPercentage <= 0.5 && HealthPercentage > 0.25 && BeatCount >= 2)
        {
            Beat = true;
            BeatCount = 0;
            GD.Print("beat 2 tick");
        }
        else if (!Beat && !UnBeating && HealthPercentage <= 0.25 && HealthPercentage >= 0 && BeatCount >= 1)
        {
            Beat = true;
            BeatCount = 0;
            GD.Print("beat 1 tick");
        }
    }
}
