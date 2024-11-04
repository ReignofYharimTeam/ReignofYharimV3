using Godot;
using System;

public partial class EnemyBuff : Resource
{
    [Export] public string BuffID;
    [Export] public double durationInSeconds = 30;
    [Export] public bool infiniteDuration = false;

    public virtual void buffActionOnUpdate(NPC victim) { /*...*/ }
    public virtual void buffOnStart(NPC victim) { /*...*/ }
    public virtual void buffOnEnd(NPC victim) { /*...*/ }
}
