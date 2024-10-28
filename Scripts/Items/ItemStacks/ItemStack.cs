using Godot;
using System;

public partial class ItemStack
{
    public ItemBase Item = null;
    public int Num = 0;

    public static ItemStack SpawnItemStackInWorld(ItemBase item, Vector2 positionInWorld, uint stackNum = 1)
    {
        if (stackNum > 0)
        {
            WorldItemStack GeneratedStack = GameManager.manager.EmptyWorldItemStack.Instantiate<WorldItemStack>();

            GeneratedStack.Item = new ItemStack();

            GeneratedStack.Item.Item = item;
            GeneratedStack.Item.Num = (int)stackNum;
            GeneratedStack.GlobalPosition = positionInWorld;
            GameManager.CurrentScene.AddChild(GeneratedStack);

            return GeneratedStack.Item;
        }
        else
        {
            GD.PrintErr("Tried to create itemstack with stack of 0 or lower");
            return null;
        }
    }
}