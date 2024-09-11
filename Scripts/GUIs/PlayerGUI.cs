using Godot;
using System;

public partial class PlayerGUI : CanvasLayer
{
    [Export] public TextureProgressBar HealthBar;
    [Export] public TextureProgressBar ManaBar;
    [Export] public TextureRect HeartOverlay;
    [Export] public TextureRect Heart;

    [Export] public AnimationPlayer HeartPlayer;
    [Export] public AnimationPlayer ManaPlayer;


    [Export] public TextureRect Hotbar;

    public bool Beat = false;
    public bool UnBeating = false;
    public float HeartCrackVisibility = 0;
    public int BeatCount = 0;

    public override void _Ready()
    {
        HeartPlayer.Play("HeartMotion");
        ManaPlayer.Play("ManaMotion");
    }

    public override void _PhysicsProcess(double delta)
    {
        // SET HEALTH + MANA
        HealthBar.MaxValue = GameManager.playerScript.maxHealth;
        HealthBar.Value = GameManager.playerScript.health;
        ManaBar.MaxValue = GameManager.playerScript.maxMana;
        ManaBar.Value = GameManager.playerScript.mana;

        float HealthPercentage = (float)(HealthBar.Value / HealthBar.MaxValue);


        // HEART BEAT
        ShaderMaterial material = (ShaderMaterial)HeartOverlay.Material;

        if (Beat)
        {
            float scale = (float)Mathf.MoveToward(Heart.Scale.X, 1.2f, delta);
            Heart.Scale = new Vector2(scale, scale);
            if (HealthPercentage <= 0.75)
                HeartCrackVisibility = Mathf.MoveToward(HeartCrackVisibility, 1-HealthPercentage, (float)delta * 4);

            if (scale == 1.2f && (HeartCrackVisibility == 1-HealthPercentage || HealthPercentage >= 0.75))
            {
                UnBeating = true;
                Beat = false;
            }
        }

        if (UnBeating)
        {
            float scale = (float)Mathf.MoveToward(Heart.Scale.X, 1f, delta);
            Heart.Scale = new Vector2(scale, scale);
            HeartCrackVisibility = Mathf.MoveToward(HeartCrackVisibility, 0f, (float)delta * 4);

            if (scale == 1f && HeartCrackVisibility == 0)
                UnBeating = false;
        }

        material.SetShaderParameter("AlphaChannelMultiplier", HeartCrackVisibility);
    }

    private void HeartBeat()
    {
        BeatCount++;
        float HealthPercentage = (float)GameManager.playerScript.health / (float)GameManager.playerScript.maxHealth;
        GD.Print(HealthPercentage);
        if (!Beat && !UnBeating && HealthPercentage <= 1 && HealthPercentage > 0.75 && BeatCount >= 6)
        {
            Beat = true;
            BeatCount = 0;
            GD.Print("beat 6 tick");
        }
        else if (!Beat && !UnBeating && HealthPercentage <= 0.75 && HealthPercentage > 0.5 && BeatCount >= 4)
        {
            Beat = true;
            BeatCount = 0;
            GD.Print("beat 4 tick");
        }
        else if (!Beat && !UnBeating && HealthPercentage <= 0.5 && HealthPercentage > 0.25 && BeatCount >= 2)
        {
            Beat = true;
            BeatCount = 0;
            GD.Print("beat 2 tick");
        }
        else if (!Beat && !UnBeating && HealthPercentage <= 0.25 && HealthPercentage >= 0 && BeatCount >= 1)
        {
            Beat = true;
            BeatCount = 0;
            GD.Print("beat 1 tick");
        }
    }
}
