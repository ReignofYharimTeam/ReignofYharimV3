using Godot;
using System;

public partial class ItemStack
{
    public ItemBase Item = null;
    public int Num = 0;

    public static ItemStack SpawnItemStack(ItemBase item, uint stackNum = 1)
    {
        if (stackNum > 0)
        {
            ItemStack Item = new ItemStack();

            Item.Item = item;
            Item.Num = (int)stackNum;

            return Item;
        }
        else
        {
            GD.PrintErr("Tried to create itemstack with stack of 0 or lower");
            return null;
        }
    }
}