using Godot;
using System;

public partial class ItemStack<T> : RigidBody2D where T : ItemBase
{
    public T Item = null;
    public int Num = 0;

    public static ItemStack<T> SpawnItemStackInWorld(T item, Vector2 positionInWorld, uint stackNum = 1)
    {
        if (stackNum > 0)
        {
            ItemStack<T> Stack = new ItemStack<T>();
            Stack.Item = item;
            Stack.Num = (int)stackNum;

            return Stack;
        }
        else
        {
            GD.PrintErr("Tried to create itemstack with stack of 0 or lower");
            return null;
        }
    }
}