using Godot;
using System;
using System.Diagnostics;

public partial class ProjectileBase : Node2D
{
    [Export] public float speed = 200f;
    [Export] public bool canCollideWithWalls = true;
    [Export] public bool pierces = false;
    [Export] public Sprite2D Renderer;

    public static readonly float MAXIMUM_DISTANCE_TIL_DELETION_QUEUE = 30f;

    public override void _PhysicsProcess(double delta)
    {
        trajectoryUpdate(delta);
    }

    private void trajectoryUpdate(double time)
    {
        AI((float)time);

        if (Helpers.DistanceBetweenTwoVectors(Position, GameManager.playerScript.Position) > MAXIMUM_DISTANCE_TIL_DELETION_QUEUE) QueueFree();
    }

    public virtual void onSpawnIn() { /*...*/ }
    public virtual void AI(float DeltaTime) { /*...*/ }

    public static T SpawnProjectile<T>(PackedScene Projectile, Vector2 spawnPos, Vector2? LookAt = null) where T : ProjectileBase
    {
        T newProjectile = Projectile.Instantiate<T>();
        newProjectile.Position = spawnPos;
        if (LookAt.HasValue) newProjectile.LookAt(LookAt.Value);

        GameManager.manager.AddChild(newProjectile);
        newProjectile.onSpawnIn();
        
        return newProjectile;
    }

    public static T SpawnEnemyProjectile<T>(PackedScene Projectile, Vector2 spawnPos, Vector2? LookAt = null, NPC Parent = null) where T : EnemyProjectile
    {
        T newProjectile = Projectile.Instantiate<T>();
        newProjectile.Position = spawnPos;
        if (LookAt.HasValue) newProjectile.LookAt(LookAt.Value);
        if (Parent != null) newProjectile.ParentNPC = Parent;

        GameManager.manager.AddChild(newProjectile);
        newProjectile.onSpawnIn();

        return newProjectile;
    }
}