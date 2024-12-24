using Godot;
using Godot.Collections;
using System;

public partial class Enemy : CharacterBody2D
{
    [Export] public int MaxHealth = 100;
    [Export] public int ContactDamage = 2;
    [Export] public bool CanContactDamage = false; // TODO: Remove contact damage as a whole
    [Export] public bool DiesInWater = true; // TODO: ADD WATER
    [Export] public bool Invulnerable = true;
    [Export] public bool TakesKnockback = false;
    [Export] public bool canBeStunned = false;
    [Export] bool CanBuffAffect = false;
    [Export] public float StunSeconds = 2;
    [Export] public float ShortStunSeconds = 0.5f;

    [Export] public bool GravityEnabled = true;
    [Export] public float GravityMultiplier = 1f;
    [Export] public float TerminalVelocity = GameManager.TerminalVelocity;
    [Export] public PackedScene BloodParticles;
    [Export] public PackedScene StunParticles;
    [Export] public GpuParticles2D StunnedParticles;
    [Export] public Array<EnemyBuff> Buffs;

    public int health;
    public bool parryable = false;
    public bool CanDamage = true;
    public bool isStunned = false;

    public bool iFrameImmune { get; private set; } = false;
    public bool damageIFrame { get; private set; } = false;

    public virtual void AIStart() {/*...*/ }
    public virtual Vector2 AI(float DeltaTime, Vector2 velocity) { return velocity; }
    public virtual Vector2 StunnedAI(float DeltaTime, Vector2 velocity)
    {
        velocity.X = Mathf.MoveToward(velocity.X, 0, 0.3f);
        return velocity;
    }
    public virtual void Parried() {/*...*/ }
    public virtual void Damaged() {/*...*/ }
    public virtual void Killed() {/*...*/ }
    public virtual void DamageDealt() {/*...*/ }


    public override void _Ready()
    {
        Buffs = new Array<EnemyBuff>();
        health = MaxHealth;

        AIStart();
    }

    public override void _PhysicsProcess(double delta)
    {
        foreach (var buff in Buffs)
        {
            buff.buffActionOnUpdate(this);
            buff.durationInSeconds -= delta;
            if (buff.durationInSeconds <= 0)
            {
                buff.buffOnEnd(this);
                Buffs.Remove(buff);
            }
        }

        Vector2 velocity = Velocity;


        if (!IsOnFloor() && GravityEnabled)
        {
            velocity = GameManager.CalculateGravity(velocity, GetGravity() * GravityMultiplier, (float)delta, TerminalVelocity);
        }

        if (isStunned && canBeStunned)
            velocity = StunnedAI((float)delta, velocity);
        else
            velocity = AI((float)delta, velocity);

        Velocity = velocity;
        MoveAndSlide();
    }

    public async void DoAfterPhysicsTime(float time, Action FUNC)
    {
        await ToSignal(GetTree().CreateTimer(time, true, true, false), SceneTreeTimer.SignalName.Timeout);
        FUNC();
    }

    public void DamagePlayer(float XKnockback, float YKnockback, float YKnockbackJumpUp, int damage, bool isContactDamage = true)
    {
        if (CanDamage && !damageIFrame && !isStunned)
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

    public void StunEnemy(float XKnockback, float YKnockback, bool shortStun = false)
    {
        if (canBeStunned)
        {
            if (!isStunned)
            {
                if (GameManager.playerScript.Position.X > Position.X)
                {
                    Velocity = new Vector2(XKnockback * -1, YKnockback);
                }
                else
                {
                    Velocity = new Vector2(XKnockback, YKnockback);
                }
                isStunned = true;
                StunnedParticles.Emitting = true;
                if (shortStun)
                    DoAfterPhysicsTime(ShortStunSeconds, () =>
                    {
                        isStunned = false;
                        StunnedParticles.Emitting = false;
                    });
                else
                    DoAfterPhysicsTime(StunSeconds, () =>
                    {
                        isStunned = false;
                        StunnedParticles.Emitting = false;
                    });
            }
        }
    }

    public void Damage(int damage, bool crit, Vector2? KnockBack = null)
    {
        if (!Invulnerable && !iFrameImmune)
        {
            iFrameImmune = true;

            health -= damage;

            if (TakesKnockback && KnockBack.HasValue)
            {
                if (GameManager.playerScript.Position.X > Position.X)
                {
                    Velocity = new Vector2(KnockBack.Value.X * -1, KnockBack.Value.X);
                }
                else
                {
                    Velocity = KnockBack.Value;
                }
            }

            Damaged();

            DoAfterPhysicsTime(GameManager.EnemyIFrameTime, () =>
            {
                iFrameImmune = false;
            });
        }
    }

    public void addBuff(EnemyBuff buff)
    {
        buff.buffOnStart(this);
        Buffs.Add(buff);
    }
}
