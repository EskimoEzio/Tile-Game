using System;
using UnityEngine;

[Serializable]
public class HarvestUpgrade : BlockUpgrade, IPostAttackUpgrade
{
    public override int UpgradeID { get; } = 25;

    [SerializeField] private int numberOfSuccessessesNeeded = 2;
    [SerializeField] private int NumberOfCardsToDraw = 1;

    public void PostAttackBehaviour(AttackInfo attackInfo)
    {
        if(attackInfo.CountFinalOutcomes(HitOutcome.Captured) + attackInfo.CountFinalOutcomes(HitOutcome.Broken) >= numberOfSuccessessesNeeded)
        {
            GameManager.Instance.GetHandForTeam(attackInfo.Attacker.BlockProperties.CurrentTeam).DrawBlock(NumberOfCardsToDraw);
        }
    }
}
