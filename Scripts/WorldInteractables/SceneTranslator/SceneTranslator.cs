using Godot;
using System;

public partial class SceneTranslator : Area2D
{
    //Jay- Movement between scenes, this doesn't need any change.
	[Export] PackedScene SceneTransitioningTo; //Jay- self expln, the scene the player will be transitioning to
    [Export] Vector2 NewSceneSpawnLocation; //Jay- self expln, where the player will spawn in the new scene

    public override void _Process(double delta)
	{
        bool isCloseEnough = false;
        foreach (var area in GetOverlappingAreas()) //Jay- if the player is close enough to the area, then transition to the new scene.
        {                                           //Jay- Although, this could just be replaced with a signal/area check. 
            if (area.GetNodeOrNull<PlayerHitBox>(".") != null)
            {
                isCloseEnough = true;
                break;
            }
        }

        if (isCloseEnough)//Jay- if the player is inside the area, then transition to the new scene.
        {
            Node newScene = SceneTransitioningTo.Instantiate();
            GetTree().Root.AddChild(newScene);

            GameManager.playerScript.Position = NewSceneSpawnLocation;

            GameManager.CurrentScene.QueueFree();
            GameManager.CurrentScene = newScene;
        }
    }
}
