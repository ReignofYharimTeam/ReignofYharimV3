using Godot;
using System;

public partial class MainMenu : Control
{
	[Export] AnimationPlayer LabelAnimation;
    [Export] PackedScene starterScene;

    public override void _Ready()
    {
        LabelAnimation.Play("LabelAnim");
    }

    private void OnPlayButtonClick()
    {
        Node scene = starterScene.Instantiate();
        GetTree().Root.AddChild(scene);
        GetTree().Root.RemoveChild(this);
        this.QueueFree();
    }

    private void OnQuitButtonClick()
    {
        GetTree().Quit();
    }
}
