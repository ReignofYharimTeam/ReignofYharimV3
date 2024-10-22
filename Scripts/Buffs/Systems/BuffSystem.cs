using Godot;
using System;
using System.Collections.Generic;

public partial class BuffSystem : Node2D
{
    [Export] public float GENERIC_speedMultiplierPercentage = 1f;
    [Export] public float GENERIC_maxHealthMultiplierPercentage = 1f;
    [Export] public float GENERIC_accelerationMultiplierPercentage = 1f;
    [Export] public float GENERIC_damageMultiplierPercentage = 1f;
    [Export] public float GENERIC_jumpVelocityMultiplierPercentage = 1f;
    [Export] public float GENERIC_damageReductionMultiplierPercentage = 1f;

    public List<Buff> activeBuffs { get; private set; } = new List<Buff>();

    public T addBuff<T>(T buff) where T : Buff
    {
        foreach (var currentBuff in activeBuffs)
        {
            if (currentBuff.BuffID.Equals(buff.BuffID))
            {
                currentBuff.durationInSeconds = buff.durationInSeconds;
                return (T) currentBuff;
            }
        }

        buff.buffOnStart();
        activeBuffs.Add(buff);
        return buff;
    }

    public void updateBuffAttributes()
    {
        GENERIC_speedMultiplierPercentage = 1f;
        GENERIC_maxHealthMultiplierPercentage = 1f;
        GENERIC_accelerationMultiplierPercentage = 1f;
        GENERIC_damageMultiplierPercentage = 1f;
        GENERIC_jumpVelocityMultiplierPercentage = 1f;
        GENERIC_damageReductionMultiplierPercentage = 1f;

        foreach (var buff in activeBuffs)
        {
            GENERIC_speedMultiplierPercentage += buff.GENERIC_speedMultiplierPercentage;
            GENERIC_maxHealthMultiplierPercentage += buff.GENERIC_maxHealthMultiplierPercentage;
            GENERIC_accelerationMultiplierPercentage += buff.GENERIC_accelerationMultiplierPercentage;
            GENERIC_damageMultiplierPercentage += buff.GENERIC_damageMultiplierPercentage;
            GENERIC_jumpVelocityMultiplierPercentage += buff.GENERIC_jumpVelocityMultiplierPercentage;
            GENERIC_damageReductionMultiplierPercentage += buff.GENERIC_damageReductionMultiplierPercentage;
        }

        GameManager.playerScript.maxSpeed = GameManager.playerScript.baseMaxSpeed * GENERIC_speedMultiplierPercentage;
        GameManager.playerScript.maxHealth = (int) (GameManager.playerScript.baseMaxHealth * GENERIC_maxHealthMultiplierPercentage);
        GameManager.playerScript.accelerationCoefficient = GameManager.playerScript.baseAccelerationCoefficient * GENERIC_accelerationMultiplierPercentage;
        GameManager.playerScript.damageMultiplier = GENERIC_damageMultiplierPercentage;
        GameManager.playerScript.jumpVelocity = GameManager.playerScript.baseJumpVelocity * GENERIC_jumpVelocityMultiplierPercentage;
        // TODO: DAMAGE REDUCTION
    }

    private void BuffTicker()
    {
        updateBuffAttributes();

        for (int i = 0; i < activeBuffs.Count; i++)
        {
            activeBuffs[i].buffActionOnUpdate();
            activeBuffs[i].durationInSeconds -= 1;

            if (activeBuffs[i].durationInSeconds < 0)
                activeBuffs[i].buffOnEnd();
                activeBuffs.RemoveAt(i);
        }
    }
}