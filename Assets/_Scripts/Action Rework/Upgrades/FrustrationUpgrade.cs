using System;
using UnityEngine;

[Serializable]
public class FrustrationUpgrade : BlockUpgrade, IPostAttackUpgrade
{
    public override int UpgradeID { get; } = 24;

    [SerializeField] private int powerIncreaseValue = 1;

    public void PostAttackBehaviour(AttackInfo attackInfo)
    {
        //if the attack resulted in no captures or breaks
        if(!attackInfo.ContainsFinalOutcome(HitOutcome.Captured) && !attackInfo.ContainsFinalOutcome(HitOutcome.Broken))
        {
            attackInfo.Attacker.BlockProperties.ModifyPower(powerIncreaseValue, 4);
        }

        
    }
}
