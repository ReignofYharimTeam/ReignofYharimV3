using Godot;
using System;

public partial class ItemStack<T> where T : ItemBase
{
    public T Item = null;
    public int Num = 0;

    public static ItemStack<ItemBase> SpawnItemStackInWorld(T item, Vector2 positionInWorld, uint stackNum = 1)
    {
        if (stackNum > 0)
        {
            WorldItemStack GeneratedStack = GameManager.manager.EmptyWorldItemStack.Instantiate<WorldItemStack>();

            GeneratedStack.Item = new ItemStack<ItemBase>();

            GeneratedStack.Item.Item = item;
            GeneratedStack.Item.Num = (int)stackNum;
            GeneratedStack.GlobalPosition = positionInWorld;
            GeneratedStack.Reparent(GameManager.manager, true);

            return GeneratedStack.Item;
        }
        else
        {
            GD.PrintErr("Tried to create itemstack with stack of 0 or lower");
            return null;
        }
    }
}