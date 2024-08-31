using Godot;
using System;

public partial class PlayerScript : CharacterBody2D
{
    [Export] public float frictionCoefficient = 0.8f;
    [Export] public float accelerationCoefficient = .3f;
    [Export] public float maxSpeed = 170.0f;
    [Export] public float jumpVelocity = -170.0f;
    [Export] public float slamSpeedCoefficient = 1.5f;
    [Export] public float slamSpeed = 250.0f;
    [Export] public bool Jumping = false;

    private bool coyoteTicker = false;

    Sprite2D label;
    Timer timer;
    Timer jumpTimeTimer;

    public override void _Ready()
    {
        label = GetNode<Sprite2D>("CoolSprite");
        timer = GetNode<Timer>("CoyoteTimer");
        jumpTimeTimer = GetNode<Timer>("JumpVerticalVelocityHeldTimer");
        GD.Print(timer);
        GD.Print("gamer test done :D");
        GD.Print(label.Skew);
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Add the gravity
        if (!IsOnFloor())
        {
            if (Input.IsActionPressed("Player_SlamDown"))
                velocity = GameManager.CalculatePlayerSlamVelocity(velocity, GetGravity(), (float)delta, slamSpeed, slamSpeedCoefficient);
            else
                velocity = GameManager.CalculateGravity(velocity, GetGravity(), (float)delta);
        }


        // Jump + jump bufferring
        if (Input.IsActionJustReleased("Player_Jump"))
        {
            Jumping = false;
        }

        if (Input.IsActionJustPressed("Player_Jump") && !IsOnFloor())
        {
            coyoteTicker = true;
            timer.Start();
        }
        if (IsOnFloor() && coyoteTicker)
        {
            coyoteTicker = false;
            Jumping = true;
            jumpTimeTimer.Start();
        }
        if (Input.IsActionJustPressed("Player_Jump") && IsOnFloor())
        {
            Jumping = true;
            jumpTimeTimer.Start();
        }

        if (Jumping && Input.IsActionPressed("Player_Jump"))
        {
            velocity.Y = jumpVelocity;
        }


        // Basic bitch movement lmao
        if (Input.IsActionPressed("Player_RightMovement") && Input.IsActionPressed("Player_LeftMovement")) { /* lmao */ }
        else if (Input.IsActionPressed("Player_RightMovement"))
        {
            velocity.X = Mathf.MoveToward(Velocity.X, maxSpeed, (float)delta * maxSpeed / accelerationCoefficient);
        }
        else if (Input.IsActionPressed("Player_LeftMovement"))
        {
            velocity.X = Mathf.MoveToward(Velocity.X, -maxSpeed, (float)delta * maxSpeed / accelerationCoefficient);
        }
        else
        {
            velocity.X = Mathf.MoveToward(Velocity.X, 0, (float)delta * maxSpeed / frictionCoefficient);
        }


        Velocity = velocity;
        MoveAndSlide();
    }

    ///////////////////////////////
    ////*--TIMER CONNECTIONS--*////
    ///////////////////////////////
    private void onCoyoteTimerTimeOut()
    {
        coyoteTicker = false;
    }

    private void onJumpHeldTimerTimeOut()
    {
        Jumping = false;
    }
}
