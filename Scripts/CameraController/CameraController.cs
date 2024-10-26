using Godot;
using System;

public enum CameraType
{
    FollowPlayer,
    Jitter,
    None
}

public partial class CameraController : Camera2D
{
    [Export] public CameraType cameraType = CameraType.FollowPlayer;
    public Vector2 JitterOffset = Vector2.Zero;
    public Vector2 controllerCameraDirection = Vector2.Zero;
    public bool hitstopped = false;
    public bool hitstopJit = false;
    public bool waitJitter = false;
    public float JitterMultiplier = 1.0f;

    public override void _Process(double delta)
    {
        switch (cameraType)
        {
            case CameraType.FollowPlayer:
                if (GameManager.lastInput.Equals(LastInput.KBM)) this.Position = ((GameManager.playerScript.Position * 9) + GetGlobalMousePosition()) / 10;
                else this.Position = (GameManager.playerScript.Position) + new Vector2(1920 / 90 * controllerCameraDirection.X, 1080 / 90 * controllerCameraDirection.Y);
                GD.Print();
                GD.Print();
                this.Offset = Vector2.Zero;
                break;
            case CameraType.Jitter:
                this.Position = ((GameManager.playerScript.Position * 9) + GetGlobalMousePosition()) / 10;
                this.Offset = JitterOffset;
                break;
            case CameraType.None:
                break;
        }
    }

    public void Hitstop(float secs, bool hitLag, bool Flash, bool screenShake, float jitterMultiplier = 1.0f)
    {
        if (!hitstopped)
        {
            hitstopped = true;
            startHitStop(secs, hitLag, Flash, screenShake, jitterMultiplier);
        }
    }

    private async void startHitStop(float secs, bool hitLag, bool flash, bool screenShake, float jitterMultiplier)
    {
        JitterMultiplier = jitterMultiplier;
        if (screenShake)
            cameraType = CameraType.Jitter;
        if (flash)
            GameManager.playerGUI.Flash.Show();

        if (hitLag)
        {
            float currentSecs = 0f;
            bool toggleLag = false;
            while (secs > currentSecs)
            {
                toggleLag = !toggleLag;
                if (toggleLag)
                {
                    Engine.TimeScale = 0;
                    await ToSignal(GetTree().CreateTimer(0.02f, true, false, true), SceneTreeTimer.SignalName.Timeout);
                    currentSecs += 0.02f;
                }
                else
                {
                    Engine.TimeScale = 1;
                    await ToSignal(GetTree().CreateTimer(0.02f, true, false, true), SceneTreeTimer.SignalName.Timeout);
                    currentSecs += 0.02f;
                }
            }
            Engine.TimeScale = 1;
        }
        else
        {
            Engine.TimeScale = 0;
            await ToSignal(GetTree().CreateTimer(secs, true, true, true), SceneTreeTimer.SignalName.Timeout);
            Engine.TimeScale = 1;

        }

        GameManager.playerGUI.Flash.Hide();
        cameraType = CameraType.FollowPlayer;
        JitterMultiplier = 1.0f;
        hitstopped = false;
    }

    private void jitterTimerTimeOut()
    {
        JitterOffset = new Vector2(Helpers.GetRandomNumberBetween(-2 * JitterMultiplier, 2 * JitterMultiplier),
            Helpers.GetRandomNumberBetween(-2 * JitterMultiplier, 2 * JitterMultiplier));
    }
}
