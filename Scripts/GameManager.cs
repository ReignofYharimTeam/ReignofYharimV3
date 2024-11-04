using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

public enum HotbarValues
{
    Melee,
    Range,
    Magic
}
public enum LastInput
{
    KBM,
    controller
}

public partial class GameManager : Node2D
{
    [Export] public Texture2D MeleeSelectedSlot;
    [Export] public Texture2D RangeSelectedSlot;
    [Export] public Texture2D MagicSelectedSlot;
    [Export] public PlayerBuff SpearParryBuff;

    public static LastInput lastInput = LastInput.KBM;

    public static GameManager manager;
    public static Node CurrentScene;

    public static PlayerScript playerScript;
    public static CameraController cameraController;
    public static PlayerGUI playerGUI;

    public static float EnemyIFrameTime = 0.15f;
    public static float PlayerIFrameTime = 1f;

    public static float TerminalVelocity = 200f;

    public static List<ItemStack> MaterialInventory;
    public static List<ItemStack> IngredientInventory;
    public static List<ItemStack> KeyItemInventory;

    public static int MaximumAccessoriesAllowed = 2;

    public static ArmourBase ArmourEquipped;
    public static bool CanSwapItem = true;
    public static MeleeItemBase MeleeItemEquipped;
    public static RangeItemBase RangeItemEquipped;
    public static MagicItemBase MagicItemEquipped;
    public static List<AccessoryItem> EquippedAccessories;

    public static List<ArmourBase> AvailableArmours;
    public static List<AccessoryItem> AvailableAccessories;
    public static List<MeleeItemBase> AvailableSwords;
    public static List<RangeItemBase> AvailableRanges;
    public static List<MagicItemBase> AvailableMagics;

    public static HotbarValues CurrentlySelectedHotbar;

    public class ActiveBuff
    {
        public PlayerBuff buff;
        public double SecondsLeft;
    }

    public float GENERIC_speedMultiplierPercentage = 1f;
    public float GENERIC_maxHealthMultiplierPercentage = 1f;
    public float GENERIC_accelerationMultiplierPercentage = 1f;
    public float GENERIC_damageMultiplierPercentage = 1f;
    public float GENERIC_jumpVelocityMultiplierPercentage = 1f;
    public float GENERIC_damageReductionMultiplierPercentage = 1f;

    public List<ActiveBuff> ActiveBuffs { get; private set; } = new List<ActiveBuff>();


    // Metroidvania powerups
    public static bool CanSlam = false;


    public static Vector2 CalculateGravity(Vector2 currentVel, Vector2 GravityVector, float deltaTime, float? TerminalVel = null)
    {
        if (TerminalVel.HasValue)
            return new Vector2(currentVel.X, Mathf.MoveToward(currentVel.Y, TerminalVel.Value, GravityVector.Y * deltaTime));
        return new Vector2(currentVel.X, Mathf.MoveToward(currentVel.Y, TerminalVelocity, GravityVector.Y * deltaTime));
    }

    public static Vector2 CalculatePlayerSlamVelocity(Vector2 currentVel, Vector2 GravityVector, float deltaTime, float slamVel, float slamCoefficient)
    {
        return new Vector2(currentVel.X, Mathf.MoveToward(currentVel.Y, slamVel, GravityVector.Y * deltaTime * slamCoefficient));
    }

    public static void AddItemToInventory(ItemStack item)
    {
        bool found = false;

        switch (item.Item.itemType)
        {
            case ItemType.Material:
                foreach (var searchItem in MaterialInventory)
                {
                    if (searchItem.Item.ResourcePath.Equals(item.Item.ResourcePath))
                    {
                        searchItem.Num += item.Num;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    MaterialInventory.Add(item);
                }
                break;
            case ItemType.Ingredient:
                foreach (var searchItem in IngredientInventory)
                {
                    if (searchItem.Item.ResourcePath.Equals(item.Item.ResourcePath))
                    {
                        searchItem.Num += item.Num;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    IngredientInventory.Add(item);
                }
                break;
            case ItemType.KeyItem:
                foreach (var searchItem in KeyItemInventory)
                {
                    if (searchItem.Item.ResourcePath.Equals(item.Item.ResourcePath))
                    {
                        searchItem.Num += item.Num;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    KeyItemInventory.Add(item);
                }
                break;
        }
    }

    public T addBuff<T>(T buff) where T : PlayerBuff
    {
        foreach (var currentActiveBuff in ActiveBuffs)
        {
            if (currentActiveBuff.buff.BuffID.Equals(buff.BuffID))
            {
                currentActiveBuff.SecondsLeft = buff.durationInSeconds;
                return (T)currentActiveBuff.buff;
            }
        }

        ActiveBuff newBuff = new ActiveBuff();
        newBuff.buff = buff;
        newBuff.SecondsLeft = buff.durationInSeconds;
        newBuff.buff.buffOnStart();

        BuffSlot GUISlot = playerGUI.buffSlot.Instantiate<BuffSlot>();
        GUISlot.buffTex.Texture = newBuff.buff.BuffImg;
        GUISlot.buffLabel.Text = newBuff.SecondsLeft.ToString();

        ActiveBuffs.Add(newBuff);
        playerGUI.BuffSlots.AddChild(GUISlot);
        updateBuffAttributes();
        return buff;
    }

    public void updateBuffAttributes()
    {
        GENERIC_speedMultiplierPercentage = 1f;
        GENERIC_maxHealthMultiplierPercentage = 1f;
        GENERIC_accelerationMultiplierPercentage = 1f;
        GENERIC_damageMultiplierPercentage = 1f;
        GENERIC_jumpVelocityMultiplierPercentage = 1f;
        GENERIC_damageReductionMultiplierPercentage = 1f;

        foreach (var buff in ActiveBuffs)
        {
            GENERIC_speedMultiplierPercentage += buff.buff.GENERIC_speedMultiplierPercentage;
            GENERIC_maxHealthMultiplierPercentage += buff.buff.GENERIC_maxHealthMultiplierPercentage;
            GENERIC_accelerationMultiplierPercentage += buff.buff.GENERIC_accelerationMultiplierPercentage;
            GENERIC_damageMultiplierPercentage += buff.buff.GENERIC_damageMultiplierPercentage;
            GENERIC_jumpVelocityMultiplierPercentage += buff.buff.GENERIC_jumpVelocityMultiplierPercentage;
            GENERIC_damageReductionMultiplierPercentage += buff.buff.GENERIC_damageReductionMultiplierPercentage;
        }

        playerScript.maxSpeed = playerScript.baseMaxSpeed * GENERIC_speedMultiplierPercentage;
        playerScript.maxHealth = (int)(playerScript.baseMaxHealth * GENERIC_maxHealthMultiplierPercentage);
        playerScript.accelerationCoefficient = playerScript.baseAccelerationCoefficient * GENERIC_accelerationMultiplierPercentage;
        playerScript.damageMultiplier = GENERIC_damageMultiplierPercentage;
        playerScript.jumpVelocity = playerScript.baseJumpVelocity * GENERIC_jumpVelocityMultiplierPercentage;
        // TODO: DAMAGE REDUCTION
    }

    public override void _Ready()
    {
        playerScript = GetNode<PlayerScript>("Player");
        cameraController = GetNode<CameraController>("MainCamera");
        playerGUI = GetNode<PlayerGUI>("PlayerGUI");
        cameraController.MakeCurrent();

        MaterialInventory = new List<ItemStack>();
        IngredientInventory = new List<ItemStack>();
        KeyItemInventory = new List<ItemStack>();
        EquippedAccessories = new List<AccessoryItem>();
        CurrentlySelectedHotbar = HotbarValues.Melee;
        playerGUI.Hotbar.Texture = MeleeSelectedSlot;

        AvailableArmours = new List<ArmourBase>();
        AvailableSwords = new List<MeleeItemBase>();
        AvailableRanges = new List<RangeItemBase>();
        AvailableMagics = new List<MagicItemBase>();
        AvailableAccessories = new List<AccessoryItem>();

        manager = this;
    }

    public override void _PhysicsProcess(double delta)
    {
        Array<Node> buffGUISlots = playerGUI.BuffSlots.GetChildren();

        for (int i = 0; i < ActiveBuffs.Count; i++)
        {
            ActiveBuffs[i].buff.buffActionOnUpdate(delta);
            ActiveBuffs[i].SecondsLeft -= delta;
            buffGUISlots[i].GetNode<BuffSlot>(".").buffLabel.Text = Mathf.RoundToInt(ActiveBuffs[i].SecondsLeft).ToString();

            if (ActiveBuffs[i].SecondsLeft < 0)
            {
                ActiveBuffs[i].buff.buffOnEnd();
                ActiveBuffs.RemoveAt(i);
                buffGUISlots[i].QueueFree();
                buffGUISlots.RemoveAt(i);
                updateBuffAttributes();
            }
        }
    }
}
