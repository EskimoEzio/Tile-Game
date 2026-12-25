using System;
using UnityEngine;

[Serializable]
public class ExhaustionUpgrade : BlockUpgrade, IPostAttackUpgrade
{
    public override int UpgradeID { get; } = 23;

    [SerializeField] private int powerLossValue = 2;

    public void PostAttackBehaviour(AttackInfo attackInfo)
    {
        attackInfo.Attacker.BlockProperties.ModifyPower(-powerLossValue, 4);
    }
}
