using System;
using UnityEngine;

[Serializable]
public class ConquerorUpgrade : BlockUpgrade, IPostHitUpgrade
{
    public override int UpgradeID { get; } = 21;

    public bool applyOnAttack => true;

    public bool applyOnDefend => false;

    [SerializeField] private int powerIncreaseValue = 2;

    public void PostHitBehaviour(AttackInfo attackInfo, HitResolutionInfo hitResolutionInfo)
    {
        if(hitResolutionInfo.HitResultInfo.FinalOutcome == HitOutcome.Captured) // only applies on capture
        {
            if (attackInfo.IsSelectedHit(hitResolutionInfo))
            {
                hitResolutionInfo.HitInfo.Attacker.BlockProperties.ModifyPower(powerIncreaseValue, hitResolutionInfo.HitInfo.AttackDirection);
            }
        }
    }
}
