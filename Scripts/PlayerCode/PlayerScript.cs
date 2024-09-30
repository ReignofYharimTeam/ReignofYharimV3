using Godot;
using System;

public partial class PlayerScript : CharacterBody2D
{
    [Export] public float frictionCoefficient = 0.8f;
    [Export] public float accelerationCoefficient = .3f;
    [Export] public float baseAccelerationCoefficient = .3f;
    [Export] public float maxSpeed = 170.0f;
    [Export] public float baseMaxSpeed = 170.0f;
    [Export] public float jumpVelocity = -170.0f;
    [Export] public float baseJumpVelocity = -170.0f;
    [Export] public float slamSpeedCoefficient = 5f;
    [Export] public float slamSpeed = 350.0f;
    [Export] public bool Jumping = false;

    [Export] public Node2D Hand;
    
    private bool jumpBufferTicker = false;

    public int health = 100;
    public int baseMaxHealth = 100;
    public int maxHealth = 100;

    public int mana = 100;
    public int baseMaxMana = 100;
    public int maxMana = 100;

    public float damageMultiplier = 1f;

    public bool invulnerable = false;
    public bool meleeInvulnerablility = false;

    Sprite2D label;
    Timer timer;
    Timer jumpTimeTimer;

    public void Damage(int damage)
    {
        if (!invulnerable && !meleeInvulnerablility)
        {
            health = Mathf.FloorToInt(health - (damage * (1 / GameManager.buffSystem.GENERIC_damageReductionMultiplierPercentage)));
            if (health <= 0)
            {
                OnPlayerDeath();
            }
        }
    }

    public void OnPlayerDeath()
    {
        // TODO: this
    }

    public override void _Ready()
    {
        label = GetNode<Sprite2D>("CoolSprite");
        timer = GetNode<Timer>("CoyoteTimer");
        jumpTimeTimer = GetNode<Timer>("JumpVerticalVelocityHeldTimer");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        // Add the gravity
        if (!IsOnFloor())
        {
            if (Input.IsActionPressed("Player_SlamDown") && !GameManager.playerGUI.inventoryOpened)
                velocity = GameManager.CalculatePlayerSlamVelocity(velocity, GetGravity(), (float)delta, slamSpeed, slamSpeedCoefficient);
            else
                velocity = GameManager.CalculateGravity(velocity, GetGravity(), (float)delta);
        }

        if (!GameManager.playerGUI.inventoryOpened)
        {
            // Jump + jump bufferring
            if (Input.IsActionJustReleased("Player_Jump"))
            {
                Jumping = false;
            }

            if (Input.IsActionJustPressed("Player_Jump") && !IsOnFloor())
            {
                jumpBufferTicker = true;
                timer.Start();
            }
            if (IsOnFloor() && jumpBufferTicker)
            {
                jumpBufferTicker = false;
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
        }


        // Basic bitch movement lmao
        if (Input.IsActionPressed("Player_RightMovement") && Input.IsActionPressed("Player_LeftMovement")) 
            velocity.X = Mathf.MoveToward(velocity.X, 0, (float)delta * maxSpeed / frictionCoefficient);
        else if (Input.IsActionPressed("Player_RightMovement") && !GameManager.playerGUI.inventoryOpened)
            velocity.X = Mathf.MoveToward(velocity.X, maxSpeed, (float)delta * maxSpeed / accelerationCoefficient);
        else if (Input.IsActionPressed("Player_LeftMovement") && !GameManager.playerGUI.inventoryOpened)
            velocity.X = Mathf.MoveToward(velocity.X, -maxSpeed, (float)delta * maxSpeed / accelerationCoefficient);
        else velocity.X = Mathf.MoveToward(velocity.X, 0, (float)delta * maxSpeed / frictionCoefficient);


        Velocity = velocity;
        MoveAndSlide();
    }


    private void onCoyoteTimerTimeOut()
    {
        jumpBufferTicker = false;
    }

    private void onJumpHeldTimerTimeOut()
    {
        Jumping = false;
    }
}
