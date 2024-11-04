using Godot;
using System;

public partial class PlayerBuff : Resource
{
    [Export] public string BuffID;
    [Export] public Texture2D BuffImg;

    [Export] public string BuffName;
    [Export(PropertyHint.MultilineText)] public string BuffDescription;
    [Export] public int durationInSeconds = 30;
    [Export] public bool infiniteDuration = false;

    [Export] public float GENERIC_speedMultiplierPercentage;
    [Export] public float GENERIC_maxHealthMultiplierPercentage;
    [Export] public float GENERIC_accelerationMultiplierPercentage;
    [Export] public float GENERIC_damageMultiplierPercentage;
    [Export] public float GENERIC_jumpVelocityMultiplierPercentage;
    [Export] public float GENERIC_damageReductionMultiplierPercentage;

    public virtual void buffActionOnUpdate(double Delta) { /*...*/ }
    public virtual void buffOnStart() { /*...*/ }
    public virtual void buffOnEnd() { /*...*/ }
}
