using Godot;
using System;

public partial class GluttonBug : Enemy
{
	//Jay- I either refactor this for readablity, or edit it
	//Jay- All comments added are my own thoughts, they are all subject to change and are not final.
	//Jay- Keep in mind they could be completely wrong as well.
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
		Vector2 playerPosition = GameManager.playerScript.Position; //Jay- I'm just going to use this variable to make the code more readable

		if (CanDamage)
		{
			redflash = Mathf.Clamp(redflash + 1f, 0, 1f);
		}
		else
		{
			redflash = Mathf.Clamp(redflash - 1f, 0, 1f);
		}

		if (rightCast.IsColliding()) //Jay- if the right or left raycast is colliding, the sprite will flip in the opposite direction
		{
			sprite.FlipH = false;
			direction = -1;
		}
		if (leftCast.IsColliding())
		{
			sprite.FlipH = true;
			direction = 1;
		}

		if (Helpers.DistanceBetweenTwoVectors(Position, playerPosition) < 40)
		{
			//Jay's interpretation of this: if the player is within 40 units of the enemy, the bug spotted the player
			spotted = true;
		}

		if (attacking)//Jay- if the bug is attacking and on the floor, the player can damage it, and it's not attacking anymore
		{
			if (IsOnFloor())
			{
				attacking = false;
				CanDamage = true;
			}
		}

		if (spotted)//Jay- this causes the bug to face the player by calculating the player's position relative to the bug's position
		{
			if (playerPosition.X > Position.X)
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

		if (!attacking && !JumpAttackDebounce)//Jay- Idk what the fuck a debounce is
			velocity.X = Mathf.MoveToward(velocity.X, direction * speed, DeltaTime * speed);

		if (Helpers.DistanceBetweenTwoVectors(Position, playerPosition) < 50)
		{
			if (!attacking && !JumpAttackDebounce)
			{
				attacking = true;
				CanDamage = true;
				JumpAttackDebounce = true;
				Vector2 normalizedPosition = (playerPosition - Position).Normalized();
				//Jay- replaced "vel" with "normalizedPosition" (I think that's what epic meant)

				if (normalizedPosition.Y < -0.8f)
				{
					normalizedPosition.Y = -80f;
				}

				velocity.X = speed * 2 * direction;
				velocity.Y -= 150;

				DoAfterPhysicsTime(.25f, () =>
				{
					JumpAttackDebounce = false;
				});
			}
		}
		material.SetDeferred("AlphaChannelMultiplier", redflash); //Jay- I think this makes the bug flash red

		return velocity;

	}
}
