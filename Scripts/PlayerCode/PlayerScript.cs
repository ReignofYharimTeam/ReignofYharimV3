using Godot;
using Microsoft.VisualBasic;
using System;

public partial class PlayerScript : CharacterBody2D
{ //Jay- This is the player script(duh), It's a mix of movement, weapon interactions, and other things. It can be modularized and refactored.

	[ExportCategory("Player Movement")]
	[Export] public float frictionCoefficient = 0.2f;
	[Export] public float accelerationCoefficient = .3f;
	[Export] public float baseAccelerationCoefficient = .3f;
	[Export] public float maxSpeed = 170.0f;
	[Export] public float baseMaxSpeed = 170.0f;
	[Export] public float jumpVelocity = -170.0f;
	[Export] public float baseJumpVelocity = -170.0f;
	[Export] public float slamSpeedCoefficient = 5f;
	[Export] public float slamSpeed = 350.0f;
	[Export] public ManaSucker sucker;
	public bool Jumping = false;

	[ExportCategory("Player Misc")]//Jay- for now this is classified as misc
	[Export] public Node2D Hand;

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
	public bool enemyHitInvul = false;

	Sprite2D label;
	Timer timer;
	Timer jumpTimeTimer;

	private async void InvulTimeout()
	{
        await ToSignal(GetTree().CreateTimer(GameManager.PlayerIFrameTime, true, true, false), SceneTreeTimer.SignalName.Timeout);
        enemyHitInvul = false;
    }

    public void Damage(int damage) //Jay- Basic damage function, the parameter is the amount of damage taken.
	{//Jay- If the player isn't invulnerable and the player isn't in melee invulnerability, then play the player damage audio and take damage.
		if (!invulnerable && !meleeInvulnerablility && !enemyHitInvul)
		{
			enemyHitInvul = true;

			health = Mathf.FloorToInt(health - (damage * (1 / GameManager.manager.GENERIC_damageReductionMultiplierPercentage)));
			GameManager.playerGUI.DamagedShaderMaterialValue = 1f;
			if (health <= 0)
			{
				OnPlayerDeath();
			}

            InvulTimeout();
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
		bool inventoryOpened = GameManager.playerGUI.inventoryOpened;
		bool equipmentChestOpened = GameManager.playerGUI.equipmentChestOpened;
		Vector2 controllerCameraDirection = Vector2.Zero;
		
		//Epic- this may be refactored a lil
		if (Input.IsActionPressed("Player_CamUp") || Input.IsActionPressed("Player_CamDown") || //Jay- Can this be replaced with GetVector() Input? //Epic- I gotchu
			Input.IsActionPressed("Player_CamLeft") || Input.IsActionPressed("Player_CamRight"))
		{
            controllerCameraDirection = Input.GetVector("Player_CamLeft", "Player_CamRight", "Player_CamUp", "Player_CamDown");
			GD.Print(Input.GetVector("Player_CamLeft", "Player_CamRight", "Player_CamUp", "Player_CamDown"));
			GameManager.lastInput = LastInput.controller;

			Input.MouseMode = Input.MouseModeEnum.Hidden;

			/* commented this out for the switch to getvector, this can be removed later if nothing breaks
			 * if (Input.IsActionPressed("Player_CamUp")) controllerCameraDirection.Y -= 1; //Jay- this may also be able to be replaced with GetVector() Input.
			 * if (Input.IsActionPressed("Player_CamDown")) controllerCameraDirection.Y += 1;
			 * if (Input.IsActionPressed("Player_CamLeft")) controllerCameraDirection.X -= 1;
			 * if (Input.IsActionPressed("Player_CamRight")) controllerCameraDirection.X += 1;
			 */
		}
        GameManager.cameraController.controllerCameraDirection = controllerCameraDirection;

        Vector2 velocity = Velocity;

		// Add the gravity
		if (!IsOnFloor())
		{
			if (Input.IsActionPressed("Player_SlamDown") && !inventoryOpened && GameManager.CanSlam)
			{
				velocity = GameManager.CalculatePlayerSlamVelocity(velocity, GetGravity(), (float)delta, slamSpeed, slamSpeedCoefficient);
			}
			else
			{
				velocity = GameManager.CalculateGravity(velocity, GetGravity(), (float)delta);
			}
		}

		if (Input.IsActionPressed("Player_SlamDown") && !inventoryOpened) //Jay- if slam down is pressed and the inventory isn't opened
		{//Jay- Set the collision layer and mask to 2, so the player can go through the floor. I think lol
			SetCollisionLayerValue(2, false);
			SetCollisionMaskValue(2, false);
		}
		else
		{
			SetCollisionLayerValue(2, true);
			SetCollisionMaskValue(2, true);
		}

		//Jay- If the players current hotbar slot is a melee weapon and the melee weapon isn't unequipped(Null), then update the weapon.(It's in your hand now)
		if (GameManager.CurrentlySelectedHotbar.Equals(HotbarValues.Melee) && GameManager.MeleeItemEquipped != null) GameManager.MeleeItemEquipped.InHandUpdate();


		//Jay- This can be modularized into it's own node and script, and then attached to the player.
		if (!inventoryOpened && !equipmentChestOpened)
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

			if (Input.IsActionPressed("Player_SuckMana"))
			{
                Vector2 Cpos;
				float TargetDegree = 0;
                if (GameManager.lastInput.Equals(LastInput.KBM)) Cpos = GameManager.manager.GetGlobalMousePosition();
                else Cpos = GameManager.cameraController.Position;

                Cpos.X += 1;

                if (Cpos.X > GameManager.playerScript.Position.X)
                    TargetDegree = Mathf.Atan((Cpos.Y - GameManager.playerScript.Position.Y) / (Cpos.X - GameManager.playerScript.Position.X));
                else
                    TargetDegree = -Mathf.Atan((Cpos.Y - GameManager.playerScript.Position.Y) / (Cpos.X - GameManager.playerScript.Position.X));
                TargetDegree = Mathf.RadToDeg(TargetDegree);

				sucker.RotationDegrees = TargetDegree;
				sucker.particles.Emitting = true;

				GameManager.SuckBeamActive = true;
            }

			if (Input.IsActionJustReleased("Player_SuckMana"))
			{
				sucker.particles.Emitting = false;
				GameManager.SuckBeamActive = false;
			}
        }

		// Basic bitch movement lmao //Jay - Refactor This
		if (Input.IsActionPressed("Player_RightMovement") && Input.IsActionPressed("Player_LeftMovement"))
			velocity.X = Mathf.MoveToward(velocity.X, 0, (float)delta * maxSpeed / frictionCoefficient);
		else if (Input.IsActionPressed("Player_RightMovement") && !inventoryOpened && !equipmentChestOpened)
			velocity.X = Mathf.MoveToward(velocity.X, maxSpeed, (float)delta * maxSpeed / accelerationCoefficient);
		else if (Input.IsActionPressed("Player_LeftMovement") && !inventoryOpened && !equipmentChestOpened)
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
				if (controllerCameraDirection.X > 0) flipped = false;
				else if (controllerCameraDirection.X < 0) flipped = true;
			}

		Velocity = velocity;
		MoveAndSlide();
	}

	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseMotion)//Jay- If you move the mouse, the set inputs are keyboard and mouse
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
