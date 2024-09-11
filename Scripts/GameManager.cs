using Godot;
using System;

public partial class GameManager : Node2D
{
    [Export] public Texture2D UnselectedSlot;
    [Export] public Texture2D MeleeSelectedSlot;
    [Export] public Texture2D RangeSelectedSlot;
    [Export] public Texture2D MagicSelectedSlot;

    public static GameManager manager;

    public static PlayerScript playerScript;
    public static CameraController cameraController;
    public static BuffSystem buffSystem;

    public static float EnemyIFrameTime = 0.15f;
    public static float PlayerIFrameTime = 1f;

    public static float TerminalVelocity = 200f;

    public static Vector2 CalculateGravity(Vector2 currentVel, Vector2 GravityVector, float deltaTime, float? TerminalVel = null)
    {
        if (TerminalVel.HasValue) 
            return new Vector2(currentVel.X, Mathf.MoveToward(currentVel.Y, TerminalVel.Value, GravityVector.Y * deltaTime));
        return new Vector2(currentVel.X, Mathf.MoveToward(currentVel.Y, TerminalVelocity, GravityVector.Y * deltaTime));
    }

    public static Vector2 CalculatePlayerSlamVelocity(Vector2 currentVel, Vector2 GravityVector, float deltaTime, float slamVel, float slamCoefficient)
    {
        return new Vector2(currentVel.X, Mathf.MoveToward(currentVel.Y, slamVel, GravityVector.Y * deltaTime * slamCoefficient));
    }

    public override void _Ready()
    {
        playerScript = GetNode<PlayerScript>("Player");
        cameraController = GetNode<CameraController>("MainCamera");
        buffSystem = GetNode<BuffSystem>("BuffSystem");

        cameraController.MakeCurrent();

        manager = this;
    }
}
