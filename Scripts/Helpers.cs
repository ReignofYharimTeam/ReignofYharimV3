using Godot;
using System;

public static class Helpers
{
    /*
     * I added this because there's no easier way to calculate
     * the distance between 2 vectors lmao.
     */
    public static float DistanceBetweenTwoVectors(Vector2 p, Vector2 q)
    {
        return Mathf.Abs(Mathf.Sqrt(((p.X - q.X) * (p.X - q.X)) + ((p.Y - q.Y) * (p.Y - q.Y))));
    }

    public static float GetRandomNumberBetween(float min, float max)
    {
        return GD.Randf() * (max - min + 1) + min;
    }
}
