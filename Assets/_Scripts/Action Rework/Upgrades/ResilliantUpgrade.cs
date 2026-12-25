using System;
using UnityEngine;

[Serializable]
public class ResilliantUpgrade : BlockUpgrade, IPostHitUpgrade
{
    public override int UpgradeID { get; } = 22;

    public bool applyOnAttack => false;

    public bool applyOnDefend => true;

    [SerializeField] private int powerIncreaseValue = 0;

    public void PostHitBehaviour(AttackInfo attackInfo, HitResolutionInfo hitResolutionInfo)
    {
        if(hitResolutionInfo.HitResultInfo.FinalOutcome == HitOutcome.NoChange)
        {
            hitResolutionInfo.HitInfo.Defender.BlockProperties.ModifyPower(powerIncreaseValue, hitResolutionInfo.HitInfo.AttackDirection.Invert());
        }
    }
}
