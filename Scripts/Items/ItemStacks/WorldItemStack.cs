using Godot;
using Godot.Collections;
using System;

public partial class WorldItemStack : RigidBody2D
{
    public ItemStack<ItemBase> Item = null;
    
    [Export] public Sprite2D Sprite;
    [Export] Area2D PlayerPickupDetectionArea;

    public override void _PhysicsProcess(double delta)
    {
        Array<Area2D> hitboxCheck = PlayerPickupDetectionArea.GetOverlappingAreas();

        foreach (var box in hitboxCheck)
        {
            PlayerHitBox hitbox = box.GetNodeOrNull<PlayerHitBox>(".");
            if (hitbox != null)
            {
                if (Item.Item.itemType.Equals(ItemType.Material))
                {

                } else if (Item.Item.itemType.Equals(ItemType.Ingredient))
                {

                } else if (Item.Item.itemType.Equals(ItemType.KeyItem))
                {

                }
                
                QueueFree();
            }
        }
    }
}