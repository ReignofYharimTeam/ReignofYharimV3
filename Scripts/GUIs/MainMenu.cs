using Godot;
using System;

public partial class MainMenu : Control
{
	[Export] AnimationPlayer LabelAnimation;
	[Export] PackedScene starterScene;
    [Export] PackedScene systemScene;

    public override void _Ready()
	{
		LabelAnimation.Play("LabelAnim");
	}

	private void OnPlayButtonClick()
	{
        Node systems = systemScene.Instantiate();
        GetTree().Root.AddChild(systems);
        
		Node scene = starterScene.Instantiate();
		GetTree().Root.AddChild(scene);
		GameManager.CurrentScene = scene;

        GetTree().Root.RemoveChild(this);
		this.QueueFree();
	}

	private void OnQuitButtonClick()
	{
		GetTree().Quit();
	}
}
