using Godot;
using System;

public partial class ManaParticles : Node2D 
{
    private bool beingSucked = false;
    private Vector2 velocity = Vector2.Zero;

    public override void _PhysicsProcess(double delta)
    {
        if (GameManager.SuckBeamActive)
        {
            if (beingSucked)
            {
                velocity = (GameManager.playerScript.Position - Position).Normalized() * 50f;

            }
            else
            {
                velocity = new Vector2(Mathf.MoveToward(velocity.X, 0, (float)delta * 10f), Mathf.MoveToward(velocity.Y, 0, (float)delta * 50f));
            }
            Position = new Vector2(Mathf.MoveToward(Position.X, Position.X + velocity.X, (float)delta * 50f),
                    Mathf.MoveToward(Position.Y, Position.Y + velocity.Y, (float)delta * 50f));
        }
    }

    private void Entered(Area2D area)
    {
        ManaSucker sucker = area.GetNodeOrNull<ManaSucker>("..");
        if (sucker != null)
        {
            beingSucked = true;
        }
    }

    private void Exited(Area2D area)
    {
        ManaSucker sucker = area.GetNodeOrNull<ManaSucker>("..");
        if (sucker != null)
        {
            beingSucked = false;
        }
    }
}
