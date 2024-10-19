using Godot;
using System;

public partial class NPC : CharacterBody2D
{
    [Export] public int MaxHealth = 100;
    [Export] public int ContactDamage = 2;
    [Export] public bool CanContactDamage = false;
    [Export] public bool DiesInWater = true; // TODO: ADD WATER
    [Export] public bool Invulnerable = true;
    [Export] public bool TakesKnockback = false;
    [Export] public bool canBeStunned = false;
    [Export] public float StunSeconds = 2;

    [Export] public bool GravityEnabled = true;
    [Export] public float GravityMultiplier = 1f;
    [Export] public float TerminalVelocity = GameManager.TerminalVelocity;

    public int health;
    public bool parryable = false;
    public bool CanDamage = true;
    private bool isStunned = false;

    public bool iFrameImmune { get; private set; } = false;
    public bool damageIFrame { get; private set; } = false;

    public virtual void AIStart() {/*...*/ }
    public virtual Vector2 AI(float DeltaTime, Vector2 velocity) { return velocity; }
    public virtual Vector2 StunnedAI(float DeltaTime, Vector2 velocity) 
    {
        velocity.X = Mathf.MoveToward(velocity.X, 0, velocity.X * DeltaTime * 0.5f);
        velocity.Y = Mathf.MoveToward(velocity.Y, 0, velocity.Y * DeltaTime * 0.5f);
        return velocity;
    }
    public virtual void Parried() {/*...*/ }
    public virtual void Damaged() {/*...*/ }
    public virtual void Killed() {/*...*/ }
    public virtual void DamageDealt() {/*...*/ }


    public override void _Ready()
    {
        health = MaxHealth;

        AIStart();
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 velocity = Velocity;

        if (isStunned && canBeStunned)
        {
            StunnedAI((float)delta, velocity);
        }
        else if (!IsOnFloor() && GravityEnabled)
        {
            velocity = GameManager.CalculateGravity(velocity, GetGravity() * GravityMultiplier, (float)delta, TerminalVelocity);
        }

        Velocity = AI((float)delta, velocity);

        MoveAndSlide();
    }

    public async void DoAfterPhysicsTime(float time, Action FUNC)
    {
        await ToSignal(GetTree().CreateTimer(time, true, true, false), SceneTreeTimer.SignalName.Timeout);
        FUNC();
    }

    public void DamagePlayer(float XKnockback, float YKnockback, float YKnockbackJumpUp, int damage, bool isContactDamage = true)
    {
        if (CanDamage && !damageIFrame)
        {
            if (isContactDamage == CanContactDamage)
            {
                damageIFrame = true;
                GameManager.playerScript.Damage(damage);
                Vector2 knockback = (GameManager.playerScript.Position - Position).Normalized();
                if (knockback.X >= 0) knockback.X = 1;
                else knockback.X = -1;

                GameManager.playerScript.Velocity = new Vector2(knockback.X * XKnockback, knockback.Y * YKnockback + YKnockbackJumpUp);

                DamageDealt();

                DoAfterPhysicsTime(GameManager.PlayerIFrameTime, () =>
                {
                    damageIFrame = false;
                });
            }
        }
    }

    public void StunEnemy(Vector2 knockbackDir)
    {
        if (canBeStunned)
        {
            if (!isStunned)
            {
                Velocity = knockbackDir;
                isStunned = true;
                DoAfterPhysicsTime(StunSeconds, () =>
                {
                    isStunned = false;
                });
            }
        }
    }

    public void Damage(float XKnockback, float YKnockback, float YKnockbackJumpUp, int damage, bool crit)
    {
        if (!Invulnerable && !iFrameImmune)
        {
            iFrameImmune = true;

            health -= damage;

            if (TakesKnockback)
            {
                Vector2 knockback = (Position - GameManager.playerScript.Position).Normalized();
                Velocity = new Vector2(knockback.X * XKnockback, knockback.Y * YKnockback + YKnockbackJumpUp);
            }

            Damaged();

            DoAfterPhysicsTime(GameManager.EnemyIFrameTime, () =>
            {
                iFrameImmune = false;
            });
        }
    }
}
