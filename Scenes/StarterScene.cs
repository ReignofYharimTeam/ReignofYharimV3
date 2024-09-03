// TODO: THIS SHIT IS TEMPORARY, DELETE LATER

using Godot;
using System;

public partial class StarterScene : Node2D
{
	[Export] PackedScene instantiationTest {  get; set; }

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		// All im doing here is testing how instantiation works in godot,
		// this needs to go later.
		Node2D platform = instantiationTest.Instantiate<Node2D>();
		platform.Position = new Vector2(0, 4);
        AddChild(platform);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
