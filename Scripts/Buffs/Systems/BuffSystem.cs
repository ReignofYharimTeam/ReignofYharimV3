using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;

public partial class BuffSystem : Node2D
{
    public class ActiveBuff
    {
        public Buff buff;
        public int SecondsLeft;
    }

    [Export] public float GENERIC_speedMultiplierPercentage = 1f;
    [Export] public float GENERIC_maxHealthMultiplierPercentage = 1f;
    [Export] public float GENERIC_accelerationMultiplierPercentage = 1f;
    [Export] public float GENERIC_damageMultiplierPercentage = 1f;
    [Export] public float GENERIC_jumpVelocityMultiplierPercentage = 1f;
    [Export] public float GENERIC_damageReductionMultiplierPercentage = 1f;

    [Export] public PackedScene BuffSlot;

    public List<ActiveBuff> ActiveBuffs { get; private set; } = new List<ActiveBuff>();

    public T addBuff<T>(T buff) where T : Buff
    {
        foreach (var currentActiveBuff in ActiveBuffs)
        {
            if (currentActiveBuff.buff.BuffID.Equals(buff.BuffID))
            {
                currentActiveBuff.SecondsLeft = buff.durationInSeconds;
                return (T) currentActiveBuff.buff;
            }
        }

        ActiveBuff newBuff = new ActiveBuff();
        newBuff.buff = buff;
        newBuff.SecondsLeft = buff.durationInSeconds;
        newBuff.buff.buffOnStart();

        BuffSlot GUISlot = BuffSlot.Instantiate<BuffSlot>();
        GUISlot.buffTex.Texture = newBuff.buff.BuffImg;
        GUISlot.buffLabel.Text = newBuff.SecondsLeft.ToString();
        
        ActiveBuffs.Add(newBuff);
        GameManager.playerGUI.BuffSlots.AddChild(GUISlot);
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

        foreach (var buff in ActiveBuffs)
        {
            GENERIC_speedMultiplierPercentage += buff.buff.GENERIC_speedMultiplierPercentage;
            GENERIC_maxHealthMultiplierPercentage += buff.buff.GENERIC_maxHealthMultiplierPercentage;
            GENERIC_accelerationMultiplierPercentage += buff.buff.GENERIC_accelerationMultiplierPercentage;
            GENERIC_damageMultiplierPercentage += buff.buff.GENERIC_damageMultiplierPercentage;
            GENERIC_jumpVelocityMultiplierPercentage += buff.buff.GENERIC_jumpVelocityMultiplierPercentage;
            GENERIC_damageReductionMultiplierPercentage += buff.buff.GENERIC_damageReductionMultiplierPercentage;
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
        Array<Node> buffGUISlots = GameManager.playerGUI.BuffSlots.GetChildren();

        for (int i = 0; i < ActiveBuffs.Count; i++)
        {
            ActiveBuffs[i].buff.buffActionOnUpdate();
            ActiveBuffs[i].SecondsLeft -= 1;
            buffGUISlots[i].GetNode<BuffSlot>(".").buffLabel.Text = ActiveBuffs[i].SecondsLeft.ToString();

            if (ActiveBuffs[i].SecondsLeft < 0)
            {
                ActiveBuffs[i].buff.buffOnEnd();
                ActiveBuffs.RemoveAt(i);
                buffGUISlots[i].QueueFree();
                buffGUISlots.RemoveAt(i);
            }
        }
    }
}