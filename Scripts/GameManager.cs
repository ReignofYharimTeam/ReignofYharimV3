using Godot;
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
	[Export] public PackedScene EmptyWorldItemStack;
	[Export] public Buff SpearParryBuff;

	public static LastInput lastInput = LastInput.KBM;
	
	public static GameManager manager;
	public static Node CurrentScene;

	public static PlayerScript playerScript;
	public static CameraController cameraController;
	public static BuffSystem buffSystem;
	public static PlayerGUI playerGUI;

	public static float EnemyIFrameTime = 0.15f;
	public static float PlayerIFrameTime = 1f;

	public static float TerminalVelocity = 200f;

	public static List<ItemStack<ItemBase>> MaterialInventory;
	public static List<ItemStack<ItemBase>> IngredientInventory;
	public static List<ItemStack<ItemBase>> KeyItemInventory;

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

	public static void PickUpItemOffGround(ItemStack<ItemBase> item)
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

	public override void _Ready()
	{
		playerScript = GetNode<PlayerScript>("Player");
		cameraController = GetNode<CameraController>("MainCamera");
		buffSystem = GetNode<BuffSystem>("BuffSystem");
		playerGUI = GetNode<PlayerGUI>("PlayerGUI");
		cameraController.MakeCurrent();

		MaterialInventory = new List<ItemStack<ItemBase>>();
		IngredientInventory = new List<ItemStack<ItemBase>>();
		KeyItemInventory = new List<ItemStack<ItemBase>>();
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
}
