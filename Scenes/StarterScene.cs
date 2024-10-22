// TODO: THIS SHIT IS TEMPORARY, DELETE LATER

using Godot;
using System;

public partial class StarterScene : Node2D
{
	[Export] MeleeItemBase Sabre {  get; set; }
    [Export] MeleeItemBase RustedGreatSword { get; set; }
    [Export] MeleeItemBase QuartzSpear { get; set; }

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
	{
		GameManager.AvailableSwords.Add(Sabre);
        GameManager.AvailableSwords.Add(RustedGreatSword);
        GameManager.AvailableSwords.Add(QuartzSpear);
    }

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
