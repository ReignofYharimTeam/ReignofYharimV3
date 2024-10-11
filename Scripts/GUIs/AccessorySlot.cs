using Godot;
using System;

public partial class AccessorySlot : TextureButton
{
    [Export] public TextureRect ItemImgContainer;
    public AccessoryItem item;
}
