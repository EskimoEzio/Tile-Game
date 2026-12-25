using UnityEngine;
using System.Collections.Generic;


/// <summary>
/// Contains information about an enitre attack, including Attacker, side attacks, pending hit results and final hit results
/// </summary>
public class AttackInfo
{
    public BlockController Attacker;
    public List<SideAttackInfo> SideAttacks;
    public List<HitResolutionInfo> PendingHitResults; //this contains the hitInfo and the hitResultInfo
    public Dictionary<BlockController, HitResolutionInfo> FinalHitResults;

    public AttackInfo(BlockController attacker) //at a later point i may wish to change this to accept a sideAttackInfo object so that i can do attacks in single directiosn - but that is unnecessaru at this point
    {
        Attacker = attacker;
        PendingHitResults = new List<HitResolutionInfo>();
        FinalHitResults = new Dictionary<BlockController, HitResolutionInfo>();
    }

    /// <summary>
    /// This function takes an individual hit and determintes if it was responsible for the final outcome
    /// </summary>
    /// <param name="hit"></param>
    /// <returns></returns>
    public bool IsSelectedHit(HitResolutionInfo hit)
    {
        BlockController defender = hit.HitInfo.Defender;

        if(FinalHitResults.TryGetValue(defender, out HitResolutionInfo finalHit))
        {
            return finalHit == hit;
        }

        return false;
    }

    /// <summary>
    /// Checks to see if a given outcome was one of the final selected outcomes of an attack
    /// </summary>
    /// <param name="hitOutcome"></param>
    /// <returns></returns>
    public bool ContainsFinalOutcome(HitOutcome hitOutcome)
    {
        foreach (HitResolutionInfo hitResolutionInfo in FinalHitResults.Values)
        {
            if (hitResolutionInfo.HitResultInfo.FinalOutcome == hitOutcome)
            {
                return true;

            }
        }

        return false;
    }

    /// <summary>
    /// Checks howmany times a given outcome appears in list of final outcomes of an attack
    /// </summary>
    /// <param name="hitOutcome"></param>
    /// <returns></returns>
    public int CountFinalOutcomes(HitOutcome hitOutcome)
    {
        int count = 0;

        foreach (HitResolutionInfo hitResolutionInfo in FinalHitResults.Values)
        {
            if (hitResolutionInfo.HitResultInfo.FinalOutcome == hitOutcome)
            {
                count++;

            }
        }

        return count;
    }

}

/// <summary>
/// Contains information about the attack performed by a single side of the attacking block, including direction and the targeted tiles
/// </summary>
public class SideAttackInfo
{
    public GameTypes.DirectionEnum Direction;
    public List<TargetInfo> Targets;

    public SideAttackInfo(GameTypes.DirectionEnum direction, List<TargetInfo> targets)
    {
        Direction = direction;
        Targets = targets;
    }

}

/// <summary>
/// Contains a target tile
/// </summary>
public class TargetInfo
{
    public Tile TargetTile;
    // may add additional info here later (e.g. directional and perpendicular distance)

    public TargetInfo(Tile targetTile)
    {
        TargetTile = targetTile;
    }

}

/// <summary>
/// Contains information specific to the search, including the range abnd whether the search should stop at the first occupied tile
/// </summary>
public class SearchParameters
{
    public int Range;
    public bool StopAtFirstOccupied = true; // this is the default behaviour
    //public bool AlliesBlock = true; // i am not certain how i want to incorporate this, so i will ignore it for now


    public SearchParameters(int range)
    {
        Range = range;
    }
}

/// <summary>
/// This contains information about an individual hit, including Attacker, defender, attack dir4ection and current attacking power
/// </summary>
public class HitInfo
{
    public BlockController Attacker;
    public BlockController Defender;
    public GameTypes.DirectionEnum AttackDirection;
    public int CurrentPower;


    //create constructor

    public HitInfo(BlockController attacker, BlockController defender, GameTypes.DirectionEnum attackDirection, int currentPower)
    {
        Attacker = attacker;
        Defender = defender;
        AttackDirection = attackDirection;
        CurrentPower = currentPower;
    }

}

/// <summary>
/// This holds the HitInfo aswell as the effective powers for the attacker aand defender
/// </summary>
public class ReceiveHitContext
{
    public HitInfo HitInfo;
    public int AttackerPower;
    public int DefenderPower;

    public ReceiveHitContext(HitInfo hitInfo, int attackerPower, int defenderPower)
    {
        HitInfo = hitInfo;
        AttackerPower = attackerPower;
        DefenderPower = defenderPower;
    }
}


public enum HitOutcome
{
    NoChange,
    Captured,
    Broken
}

/// <summary>
/// Stores the basic information regarding the result of a hit
/// </summary>
public class HitResultInfo
{

    public bool HitOccurred;
    public HitOutcome FinalOutcome;

    public HitResultInfo(bool hitOccurred, HitOutcome finalOutcome)
    {
        HitOccurred = hitOccurred;
        FinalOutcome = finalOutcome;
    }

}

/// <summary>
/// This combines the information about an individual hit with its calculated result, HitInfo & HitResultInfo
/// </summary>
public class HitResolutionInfo
{
    public HitInfo HitInfo;
    public HitResultInfo HitResultInfo;

    public HitResolutionInfo(HitInfo hitInfo, HitResultInfo hitResultInfo)
    {
        HitInfo = hitInfo;
        HitResultInfo = hitResultInfo;
    }


}
