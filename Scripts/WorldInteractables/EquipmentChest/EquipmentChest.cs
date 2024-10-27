using Godot;
using System;

public partial class EquipmentChest : Node2D
{
	private Sprite2D equipmentSprite;
	private Area2D canOpenBoxChecker;

	public override void _Ready()
	{
		equipmentSprite = GetNode<Sprite2D>("Sprite2D");
        canOpenBoxChecker = GetNode<Area2D>("Area2D");
    }
    
    public override void _PhysicsProcess(double delta)
	{
		bool isCloseEnough = false;
        foreach (var area in canOpenBoxChecker.GetOverlappingAreas())
        {
            if (area.GetNodeOrNull<PlayerHitBox>(".") != null)
			{
				isCloseEnough = true;
				break;
			}
        }

		if (Input.IsActionJustPressed("WorldInteractable_Interact") && isCloseEnough && 
			!GameManager.playerGUI.equipmentChestOpened && !GameManager.playerGUI.inventoryOpened)
        {
			GameManager.playerGUI.OpenEquipmentChestUI();
		}
	}
}
