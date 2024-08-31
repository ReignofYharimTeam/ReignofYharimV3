using Godot;
using System;

public static partial class GameManager
{
    public static float TerminalVelocity = 200f;

    public static Vector2 CalculateGravity(Vector2 currentVel, Vector2 GravityVector, float deltaTime)
    {
        return new Vector2(currentVel.X, Mathf.MoveToward(currentVel.Y, TerminalVelocity, GravityVector.Y * deltaTime));
    }

    public static Vector2 CalculatePlayerSlamVelocity(Vector2 currentVel, Vector2 GravityVector, float deltaTime, float slamVel, float slamCoefficient)
    {
        return new Vector2(currentVel.X, Mathf.MoveToward(currentVel.Y, slamVel, GravityVector.Y * deltaTime * slamCoefficient));
    }
}
