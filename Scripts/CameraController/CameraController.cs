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
    public bool hitstopped = false;
    public bool hitstopJit = false;
    public bool waitJitter = false;

    public override void _Process(double delta)
    {
        switch (cameraType)
        {
            case CameraType.FollowPlayer:
                this.Position = GameManager.playerScript.Position;
                break;
            case CameraType.Jitter:
                this.Position = GameManager.playerScript.Position + JitterOffset;
                break;
            case CameraType.None:
                break;
        }
    }

    public void Hitstop(float secs, bool hitLag, bool Flash, bool screenShake)
    {
        startHitStop(secs, hitLag, Flash, screenShake);
    }

    private async void startHitStop(float secs, bool hitLag, bool flash, bool screenShake)
    {
        if (screenShake)
            cameraType = CameraType.Jitter;
        if (flash)
            GameManager.playerGUI.Flash.Show();

        if (hitLag)
        {
            float currentSecs = 0f;
            while (secs > currentSecs)
            {
                Engine.TimeScale = 0;
                await ToSignal(GetTree().CreateTimer(0.02f, true, false, true), SceneTreeTimer.SignalName.Timeout);
                Engine.TimeScale = 1;
                currentSecs += 0.02f;
            }
            await ToSignal(GetTree().CreateTimer(0.02f, true, false, true), SceneTreeTimer.SignalName.Timeout);
        }
        else
        {
            Engine.TimeScale = 0;
            await ToSignal(GetTree().CreateTimer(secs, true, false, true), SceneTreeTimer.SignalName.Timeout);
            Engine.TimeScale = 1;
        }

        GameManager.playerGUI.Flash.Hide();
        cameraType = CameraType.FollowPlayer;
    }

    private void jitterTimerTimeOut()
    {
        JitterOffset = new Vector2((GD.Randf() * 2) - 1, (GD.Randf() * 2) - 1);
    }
}
