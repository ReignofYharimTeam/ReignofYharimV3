using Godot;
using System;

public partial class SceneTranslator : Area2D
{
	[Export] PackedScene SceneTransitioningTo;
    [Export] Vector2 NewSceneSpawnLocation;

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
	{
        bool isCloseEnough = false;
        foreach (var area in GetOverlappingAreas())
        {
            if (area.GetNodeOrNull<PlayerHitBox>(".") != null)
            {
                isCloseEnough = true;
                break;
            }
        }

        if (isCloseEnough)
        {
            Node newScene = SceneTransitioningTo.Instantiate();
            GetTree().Root.AddChild(newScene);

            GameManager.playerScript.Position = NewSceneSpawnLocation;

            GameManager.CurrentScene.QueueFree();
            GameManager.CurrentScene = newScene;
        }
    }
}
