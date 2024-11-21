using Godot;
using System;

public partial class ManaSucker : Node2D
{
	[Export] public CpuParticles2D particles;
	[Export] public Area2D pullArea;
}
