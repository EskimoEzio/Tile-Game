using System;
using UnityEngine;

[Serializable]
public class HardenUpgrade : BlockUpgrade, IPostHitUpgrade
{
    public override int UpgradeID { get; } = 20;

    public bool applyOnAttack => false;

    public bool applyOnDefend => true;

    [SerializeField] private int powerIncreaseValue = 1; //amount to increase power by after getting hit

    public void PostHitBehaviour(AttackInfo attackInfo, HitResolutionInfo hitResolutionInfo)
    {
        if(hitResolutionInfo.HitResultInfo.FinalOutcome == HitOutcome.Broken)
        {
            return;
        }
        
        hitResolutionInfo.HitInfo.Defender.BlockProperties.ModifyPower(powerIncreaseValue, hitResolutionInfo.HitInfo.AttackDirection.Invert());
    }
}
