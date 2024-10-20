using Godot;
using System;

public partial class GluttonBug : NPC
{
    private Sprite2D sprite;
    private ShaderMaterial material;
    private RayCast2D leftCast;
    private RayCast2D rightCast;

    private float redflash = 0;
    private int direction = -1;
    private float speed = 40;
    private bool spotted = false;
    private bool attacking = false;
    private bool JumpAttackDebounce = false;

    public override void AIStart()
    {
        base.AIStart();

        sprite = GetNode<Sprite2D>("Sprite2D");
        leftCast = GetNode<RayCast2D>("LeftCast");
        rightCast = GetNode<RayCast2D>("RightCast");
        material = (ShaderMaterial)sprite.Material;

        GetNode<AnimationPlayer>("AnimationPlayer").Play("Walk");
    }

    public override Vector2 AI(float DeltaTime, Vector2 velocity)
    {
        if (CanDamage)
        {
            redflash = Mathf.Clamp(redflash + 1f, 0, 1f);
        }
        else
        {
            redflash = Mathf.Clamp(redflash - 1f, 0, 1f);
        }

        if (rightCast.IsColliding())
        {
            sprite.FlipH = false;
            direction = -1;
        }
        if (leftCast.IsColliding())
        {
            sprite.FlipH = true;
            direction = 1;
        }

        if (Helpers.DistanceBetweenTwoVectors(Position, GameManager.playerScript.Position) < 40)
        {
            spotted = true;
        }

        if (attacking)
        {
            if (IsOnFloor())
            {
                attacking = false;
                CanDamage = true;
            }
        }

        if (spotted)
        {
            if (GameManager.playerScript.Position.X > Position.X)
            {
                direction = 1;
                sprite.FlipH = true;
            }
            else
            {
                direction = -1;
                sprite.FlipH = false;
            }
        }

        if (!attacking && !JumpAttackDebounce)
            velocity.X = Mathf.MoveToward(velocity.X, direction * speed, DeltaTime * speed);

        if (Helpers.DistanceBetweenTwoVectors(Position, GameManager.playerScript.Position) < 50)
        {
            if (!attacking && !JumpAttackDebounce)
            {
                attacking = true;
                CanDamage = true;
                JumpAttackDebounce = true;
                Vector2 vel = (GameManager.playerScript.Position - Position).Normalized();

                if (vel.Y < -0.8f)
                {
                    vel.Y = -80f;
                }

                velocity.X = speed * 2 * direction;
                velocity.Y -= 150;

                DoAfterPhysicsTime(.25f, () =>
                {
                    JumpAttackDebounce = false;
                });
            }
        }
        material.SetDeferred("AlphaChannelMultiplier", redflash);

        return velocity;

    }
}
