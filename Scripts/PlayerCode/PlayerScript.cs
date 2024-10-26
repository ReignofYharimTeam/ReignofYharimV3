using Godot;
using System;

public partial class PlayerScript : CharacterBody2D
{
    [Export] public float frictionCoefficient = 0.5f;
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
    [Export] public AudioStreamPlayer playerAudio;

    private bool jumpBufferTicker = false;
    public bool canFlip = true;

    public bool flipped
    {
        get
        {
            return _flipped;
        }
        private set
        {
            if (_flipped == value || !canFlip)
            {
                return;
            }
            else
            {
                Scale = new Vector2(Scale.X * -1, Scale.Y);
                _flipped = value;
            }
        }
    }
    private bool _flipped = false;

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
            playerAudio.Play();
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
        GameManager.cameraController.controllerCameraDirection = Vector2.Zero;

        if (Input.IsActionPressed("Player_CamUp") || Input.IsActionPressed("Player_CamDown") ||
            Input.IsActionPressed("Player_CamLeft") || Input.IsActionPressed("Player_CamRight"))
        {
            GameManager.lastInput = LastInput.controller;

            Input.MouseMode = Input.MouseModeEnum.Hidden;

            if (Input.IsActionPressed("Player_CamUp")) GameManager.cameraController.controllerCameraDirection.Y -= 1;
            if (Input.IsActionPressed("Player_CamDown")) GameManager.cameraController.controllerCameraDirection.Y += 1;
            if (Input.IsActionPressed("Player_CamLeft")) GameManager.cameraController.controllerCameraDirection.X -= 1;
            if (Input.IsActionPressed("Player_CamRight")) GameManager.cameraController.controllerCameraDirection.X += 1;
        }

        Vector2 velocity = Velocity;

        // Add the gravity
        if (!IsOnFloor())
        {
            if (Input.IsActionPressed("Player_SlamDown") && !GameManager.playerGUI.inventoryOpened)
                velocity = GameManager.CalculatePlayerSlamVelocity(velocity, GetGravity(), (float)delta, slamSpeed, slamSpeedCoefficient);
            else
                velocity = GameManager.CalculateGravity(velocity, GetGravity(), (float)delta);
        }


        if (GameManager.CurrentlySelectedHotbar.Equals(HotbarValues.Melee) && GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.InHandUpdate();

        if (!GameManager.playerGUI.inventoryOpened && !GameManager.playerGUI.equipmentChestOpened)
        {
            // Weapon interactions
            if (Input.IsActionJustPressed("Weapon_InteractionOne"))
            {
                switch (GameManager.CurrentlySelectedHotbar)
                {
                    case HotbarValues.Melee:
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onInteractionJustPressed();
                        break;
                    case HotbarValues.Range:
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onInteractionJustPressed();
                        break;
                    case HotbarValues.Magic:
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onInteractionJustPressed();
                        break;
                }
            }
            else if (Input.IsActionJustReleased("Weapon_InteractionOne"))
            {
                switch (GameManager.CurrentlySelectedHotbar)
                {
                    case HotbarValues.Melee:
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onInteractionKeyRelease();
                        break;
                    case HotbarValues.Range:
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onInteractionKeyRelease();
                        break;
                    case HotbarValues.Magic:
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onInteractionKeyRelease();
                        break;
                }
            }
            else if (Input.IsActionPressed("Weapon_InteractionOne"))
            {
                switch (GameManager.CurrentlySelectedHotbar)
                {
                    case HotbarValues.Melee:
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onInteractionKeyDown();
                        break;
                    case HotbarValues.Range:
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onInteractionKeyDown();
                        break;
                    case HotbarValues.Magic:
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onInteractionKeyDown();
                        break;
                }
            }
            else if (Input.IsActionJustPressed("Weapon_InteractionTwo"))
            {
                switch (GameManager.CurrentlySelectedHotbar)
                {
                    case HotbarValues.Melee:
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onAltInteractionJustPressed();
                        break;
                    case HotbarValues.Range:
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onAltInteractionJustPressed();
                        break;
                    case HotbarValues.Magic:
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onAltInteractionJustPressed();
                        break;
                }
            }
            else if (Input.IsActionJustReleased("Weapon_InteractionTwo"))
            {
                switch (GameManager.CurrentlySelectedHotbar)
                {
                    case HotbarValues.Melee:
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onAltInteractionKeyRelease();
                        break;
                    case HotbarValues.Range:
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onAltInteractionKeyRelease();
                        break;
                    case HotbarValues.Magic:
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onAltInteractionKeyRelease();
                        break;
                }
            }
            else if (Input.IsActionPressed("Weapon_InteractionTwo"))
            {
                switch (GameManager.CurrentlySelectedHotbar)
                {
                    case HotbarValues.Melee:
                        if (GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.onAltInteractionKeyDown();
                        break;
                    case HotbarValues.Range:
                        if (GameManager.RangeItemEquipped != null) GameManager.RangeItemEquipped.onAltInteractionKeyDown();
                        break;
                    case HotbarValues.Magic:
                        if (GameManager.MagicItemEquipped != null) GameManager.MagicItemEquipped.onAltInteractionKeyDown();
                        break;
                }
            }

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
        else if (Input.IsActionPressed("Player_RightMovement") && !GameManager.playerGUI.inventoryOpened && !GameManager.playerGUI.equipmentChestOpened)
            velocity.X = Mathf.MoveToward(velocity.X, maxSpeed, (float)delta * maxSpeed / accelerationCoefficient);
        else if (Input.IsActionPressed("Player_LeftMovement") && !GameManager.playerGUI.inventoryOpened && !GameManager.playerGUI.equipmentChestOpened)
            velocity.X = Mathf.MoveToward(velocity.X, -maxSpeed, (float)delta * maxSpeed / accelerationCoefficient);
        else velocity.X = Mathf.MoveToward(velocity.X, 0, (float)delta * maxSpeed / frictionCoefficient);

        if (canFlip)
            if (GameManager.lastInput.Equals(LastInput.KBM))
            {
                if (GetGlobalMousePosition().X > Position.X) flipped = false;
                else flipped = true;
            }
            else
            {
                if (GameManager.cameraController.controllerCameraDirection.X > 0) flipped = false;
                else if (GameManager.cameraController.controllerCameraDirection.X < 0) flipped = true;
            }

        Velocity = velocity;
        MoveAndSlide();
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion)
        {
            Input.MouseMode = Input.MouseModeEnum.Visible;
            GameManager.lastInput = LastInput.KBM;
        }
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
