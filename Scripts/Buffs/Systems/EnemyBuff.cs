using Godot;
using System;

public partial class EnemyBuff : Resource
{
    [Export] public string BuffID;
    [Export] public double durationInSeconds = 30;
    [Export] public bool infiniteDuration = false;

    public virtual void buffActionOnUpdate(Enemy victim) { /*...*/ }
    public virtual void buffOnStart(Enemy victim) { /*...*/ }
    public virtual void buffOnEnd(Enemy victim) { /*...*/ }
}
