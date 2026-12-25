using System;
using UnityEngine;

[Serializable]
public class Momentum2 : BlockUpgrade, IPostHitUpgrade
{
    public override int UpgradeID { get; } = 19;

    public bool applyOnAttack => true;

    public bool applyOnDefend => false;

    [SerializeField] private int powerIncreaseValue = 1;

    public void PostHitBehaviour(AttackInfo attackInfo, HitResolutionInfo hitResolutionInfo)
    {
        hitResolutionInfo.HitInfo.Attacker.BlockProperties.ModifyPower(powerIncreaseValue, hitResolutionInfo.HitInfo.AttackDirection);
    }
}
