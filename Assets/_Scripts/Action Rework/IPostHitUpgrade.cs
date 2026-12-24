using UnityEngine;

public interface IPostHitUpgrade
{
    bool applyOnAttack { get; }
    bool applyOnDefend { get; }

    void PostHitBehaviour(AttackInfo attackInfo, HitResolutionInfo hitResolutionInfo);

}
