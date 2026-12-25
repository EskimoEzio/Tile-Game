using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq; // This is necessary for the sorting of the lists by two values
public class UpgradeManager : MonoBehaviour
{
    
    private BlockController blockController;


    //keep in mind that any additions to this will need to be reflected i nthe AddUpgrad and RemoveUpgrade methods

    private List<BlockUpgrade> blockUpgrades = new();

    #region old system - Upgrade Lists & Fields
    /*

    //Stats
    private List<IStatUpgrade> statUpgrades = new();

    //Turn Start
    private List<ITurnStartUpgrade> turnStartUpgrades = new();

    //Turn End
    private List<ITurnEndUpgrade> turnEndUpgrades = new();


    //Place
    private List<IPlaceUpgrade> placeUpgrades = new();


    //Target
    private List<ITargetUpgrade> targetUpgrades = new(); // I may end up changing this as I don't know if i want targeting to factor in extra details. Ignore for now as this is mostly focusing on targeting allies
    private ITargetReplacementUpgrade targetReplacementUpgrade; //this is also stored seperatley as you can only have 1 and I want to make sure i keep track of that

    //Attack Condition
    private List<IAttackConditionUpgrade> attackConditionUpgrades = new();
    public bool OverwriteBaseAllyCheck { get; private set; } = false;
    public bool OverwriteBaseNilPowerCheck { get; private set; } = false;

    //Attack
    private List<IAttackUpgrade> attackUpgrades = new();

    //OnHit
    private List<IOnHitUpgrade> onHitUpgrades = new();


    //GetHit
    private List<IGetHitUpgrade> getHitUpgrades = new();
    */
    #endregion

    //New upgrades - these have not got the proper add/remove functionality yet
    #region New Upgrades
    private ISearchReplacementUpgrade searchReplacementUpgrade;
    public ISearchReplacementUpgrade GetSearchReplacementUpgrade()
    {
        return searchReplacementUpgrade;
    }


    private List<ISearchModifierUpgrade> searchModifierUpgrades = new();
    public List<ISearchModifierUpgrade> GetSearchModifierUpgrades()
    {
        return searchModifierUpgrades;
    }

    private List<IEligibilityUpgrade> eligibilityUpgrades = new();
    public List<IEligibilityUpgrade> GetEligibilityUpgrades()
    {
        return eligibilityUpgrades;
    }


    private ISelectionSortUpgrade selectionSortUpgrade;
    public ISelectionSortUpgrade GetSelectionSortUpgrade()
    {
        return selectionSortUpgrade;
    }


    private List<ISelectionCountUpgrade> selectionCountUpgrades = new();
    public List<ISelectionCountUpgrade> GetSelectionCountUpgrades()
    {
        return selectionCountUpgrades;
    }



    private List<ITargetModifierUpgrade> targetModifierUpgrades = new();
    public List<ITargetModifierUpgrade> GetTargetModifierUpgrades()
    {
        return targetModifierUpgrades;
    }



    private List<IHitConditionUpgrade> hitConditionUpgrades = new();
    public List<IHitConditionUpgrade> GetHitConditionUpgrades()
    {
        return hitConditionUpgrades;
    }

    private List<IHitModifierUpgrade> hitModifierUpgrades = new();
    public List<IHitModifierUpgrade> GetHitModifierUpgrades()
    {
        return hitModifierUpgrades;
    }


    private List<IReceiveHitModifierUpgrade> receiveHitModifierUpgrades = new();
    public List<IReceiveHitModifierUpgrade> GetReceiveHitModifiers()
    {
        return receiveHitModifierUpgrades;
    }


    private List<IHitOutcomeModifierUpgrade> attackerHitOutcomeModifierUpgrades = new();
    public List<IHitOutcomeModifierUpgrade> GetAttackerHitOutcomeModifierUpgrades()
    {
        return attackerHitOutcomeModifierUpgrades;
    }

    private List<IHitOutcomeModifierUpgrade> defenderHitOutcomeModifierUpgrades = new();
    public List<IHitOutcomeModifierUpgrade> GetDefenderHitOutcomeModifierUpgrades()
    {
        return defenderHitOutcomeModifierUpgrades;
    }


    private List<IPostHitUpgrade> postHitUpgrades = new();

    public List<IPostHitUpgrade> GetPostHitUpgrades()
    {
        return postHitUpgrades;
    }

    private List<IPostAttackUpgrade> postAttackUpgrades = new();

    public List<IPostAttackUpgrade> GetPostAttackUpgrades()
    {
        return postAttackUpgrades;
    }

    #endregion

    private void OnEnable()
    {
        //TurnManager.Instance.OnTurnStarted += CheckTurnStartUpgrades;
        //TurnManager.Instance.OnTurnEnded += CheckTurnEndUpgrades;
    }

    private void OnDisable()
    {
        //TurnManager.Instance.OnTurnStarted -= CheckTurnStartUpgrades;
        //TurnManager.Instance.OnTurnEnded -= CheckTurnEndUpgrades;
    }



    private void Awake()
    {
        blockController = GetComponent<BlockController>();


    }


    public void AddUpgrade(BlockUpgrade upgrade)
    {
        blockUpgrades.Add(upgrade);
        upgrade.BlockController = blockController;


        #region old system
        /*
        
        // I am not using a switch statement becuase I am planning for upgrades to be able to be multiple types, so every one needs to be checked per upgrade

        if (upgrade is ITurnStartUpgrade turnStartUpgrade)
        {
            turnStartUpgrades.Add(turnStartUpgrade);

            turnStartUpgrades = turnStartUpgrades // This sorts the list by priority bracket, then by block ID (within brackets)
                .OrderByDescending(u => u.turnStartBehaviourPriority)
                .ThenBy(u => (u as BlockUpgrade)?.UpgradeID ?? int.MaxValue) // the extra is needed as the UpgradeID is in the base class, not the Interface
                .ToList();
        }

        // this was copied/altered from the turnstart code above
        if (upgrade is ITurnEndUpgrade turnEndUpgrade)
        {
            turnEndUpgrades.Add(turnEndUpgrade);

            turnEndUpgrades = turnEndUpgrades // This sorts the list by priority bracket, then by block ID (within brackets)
                .OrderByDescending(u => u.turnEndBehaviourPriority)
                .ThenBy(u => (u as BlockUpgrade)?.UpgradeID ?? int.MaxValue) // the extra is needed as the UpgradeID is in the base class, not the Interface
                .ToList();
        }


        if (upgrade is IPlaceUpgrade placeUpgrade)
        {
            placeUpgrades.Add(placeUpgrade);

            placeUpgrades = placeUpgrades // This sorts the list by priority bracket, then by block ID (within brackets)
                .OrderByDescending(u => u.placeBehaviourPriority)
                .ThenBy(u => (u as BlockUpgrade)?.UpgradeID ?? int.MaxValue) // the extra is needed as the UpgradeID is in the base class, not the Interface
                .ToList();
        }

        if (upgrade is ITargetReplacementUpgrade tarRepUpgrade) // This is no longer a subset of target upgrades, as it it functionally different
        {
            targetReplacementUpgrade = tarRepUpgrade; // set this as the new targetReplacementUpgrade
        }

        if (upgrade is ITargetUpgrade targetUpgrade) // currently extra work is needed for target upgrades as target replacements are a subset of targetUpgrades
        {           
            targetUpgrades.Add(targetUpgrade);
        }


        if (upgrade is IAttackUpgrade attackUpgrade)
        {
            attackUpgrades.Add(attackUpgrade);
        }


        if ( upgrade is IAttackConditionUpgrade attackConditionUpgrade)
        {
            attackConditionUpgrades.Add(attackConditionUpgrade);
        }

        if (upgrade is IOnHitUpgrade onHitUpgrade)
        {
            onHitUpgrades.Add(onHitUpgrade);
        }

        if (upgrade is IGetHitUpgrade getHitUpgrade)
        {
            getHitUpgrades.Add(getHitUpgrade);
        }

        
        */
        #endregion

        // New upgrade system - there has to be a better way than manually doing this

        if (upgrade is ISearchReplacementUpgrade searchRep)
        {
            searchReplacementUpgrade = searchRep;
        }

        if(upgrade is ISearchModifierUpgrade searchMod)
        {
            searchModifierUpgrades.Add(searchMod);
        }

        if(upgrade is IEligibilityUpgrade eligMod)
        {
            eligibilityUpgrades.Add(eligMod);
        }


        if(upgrade is ISelectionSortUpgrade selSortMod)
        {
            selectionSortUpgrade = selSortMod;
        }

        if(upgrade is ISelectionCountUpgrade selCountMod)
        {
            selectionCountUpgrades.Add(selCountMod);
        }

        if(upgrade is ITargetModifierUpgrade targetMod)
        {
            targetModifierUpgrades.Add(targetMod);
        }


        if(upgrade is IHitConditionUpgrade hitCondition)
        {
            hitConditionUpgrades.Add(hitCondition);
        }

        if(upgrade is IHitModifierUpgrade hitMod)
        {
            hitModifierUpgrades.Add(hitMod);
        }

        if(upgrade is IReceiveHitModifierUpgrade receiveHitMod)
        {
            receiveHitModifierUpgrades.Add(receiveHitMod);
        }

        if(upgrade is IHitOutcomeModifierUpgrade hitOutcomeMod)
        {
            if (hitOutcomeMod.applyOnAttack)
            {
                attackerHitOutcomeModifierUpgrades.Add(hitOutcomeMod);
            }

            if (hitOutcomeMod.applyOnDefend)
            {
                defenderHitOutcomeModifierUpgrades.Add(hitOutcomeMod);
            }
        }

        if(upgrade is IPostHitUpgrade postHitMod)
        {
            postHitUpgrades.Add(postHitMod);
        }

        if(upgrade is IPostAttackUpgrade postAttackMod)
        {
            postAttackUpgrades.Add(postAttackMod);
        }

    }


    public void RemoveUpgrade(BlockUpgrade upgrade)
    {
        blockUpgrades.Remove(upgrade);

        if (upgrade is ISearchReplacementUpgrade searchRep && searchReplacementUpgrade == searchRep)
        {
            searchReplacementUpgrade = null;
        }

        if (upgrade is ISearchModifierUpgrade searchMod)
        {
            searchModifierUpgrades.Remove(searchMod);
        }

        if (upgrade is IEligibilityUpgrade eligMod)
        {
            eligibilityUpgrades.Remove(eligMod);
        }


        if (upgrade is ISelectionSortUpgrade selSortMod && selectionSortUpgrade == selSortMod)
        {
            selectionSortUpgrade = null;
        }

        if (upgrade is ISelectionCountUpgrade selCountMod)
        {
            selectionCountUpgrades.Remove(selCountMod);
        }

        if (upgrade is ITargetModifierUpgrade targetMod)
        {
            targetModifierUpgrades.Remove(targetMod);
        }


        if (upgrade is IHitConditionUpgrade hitCondition)
        {
            hitConditionUpgrades.Remove(hitCondition);
        }

        if (upgrade is IHitModifierUpgrade hitMod)
        {
            hitModifierUpgrades.Remove(hitMod);
        }

        if (upgrade is IReceiveHitModifierUpgrade receiveHitMod)
        {
            receiveHitModifierUpgrades.Remove(receiveHitMod);
        }

        if (upgrade is IHitOutcomeModifierUpgrade hitOutcomeMod)
        {
            if (hitOutcomeMod.applyOnAttack)
            {
                attackerHitOutcomeModifierUpgrades.Remove(hitOutcomeMod);
            }

            if (hitOutcomeMod.applyOnDefend)
            {
                defenderHitOutcomeModifierUpgrades.Remove(hitOutcomeMod);
            }

        }

        if (upgrade is IPostHitUpgrade postHitMod)
        {
            postHitUpgrades.Remove(postHitMod);
        }

        if (upgrade is IPostAttackUpgrade postAttackMod)
        {
            postAttackUpgrades.Remove(postAttackMod);
        }
    }


    public void RemoveAllUpgrades()
    {

        blockUpgrades.Clear();

        searchReplacementUpgrade = null;
        searchModifierUpgrades.Clear();
        eligibilityUpgrades.Clear();
        selectionSortUpgrade = null;
        selectionCountUpgrades.Clear();
        targetModifierUpgrades.Clear();
        hitConditionUpgrades.Clear();
        hitModifierUpgrades.Clear();
        receiveHitModifierUpgrades.Clear();
        attackerHitOutcomeModifierUpgrades.Clear();
        defenderHitOutcomeModifierUpgrades.Clear();
        postHitUpgrades.Clear();
        postAttackUpgrades.Clear();

    }


    #region Old system
    /*
    public void RemoveUpgrade(BlockUpgrade upgrade)
    {
        if (!blockUpgrades.Contains(upgrade)) // if the upgrade is not in the list of upgrades then return
        {
            return;
        }

        blockUpgrades.Remove(upgrade);

        // Remove from specific upgrade type lists

        if (upgrade is ITurnStartUpgrade turnStartUpgrade)
        {
            turnStartUpgrades.Remove(turnStartUpgrade);
        }
        if (upgrade is ITurnEndUpgrade turnEndUpgrade)
        {
            turnEndUpgrades.Remove(turnEndUpgrade);
        }


        if (upgrade is IPlaceUpgrade placeUpgrade)
        {
            placeUpgrades.Remove(placeUpgrade);
        }

        if (upgrade is ITargetReplacementUpgrade tarRepUpgrade) 
        {
            targetReplacementUpgrade = null; 
        }

        if (upgrade is ITargetUpgrade targetUpgrade)
        {
            targetUpgrades.Remove(targetUpgrade);
        }

        if (upgrade is IAttackUpgrade attackUpgrade)
        {
            attackUpgrades.Remove(attackUpgrade);
        }


        if (upgrade is IAttackConditionUpgrade attackConditionUpgrade)
        {
            attackConditionUpgrades.Remove(attackConditionUpgrade);
        }

        if (upgrade is IOnHitUpgrade onHitUpgrade)
        {
            onHitUpgrades.Remove(onHitUpgrade);
        }

        if (upgrade is IGetHitUpgrade getHitUpgrade)
        {
            getHitUpgrades.Remove(getHitUpgrade);
        }
    }

    /// <summary>
    /// Removes all upgrades from main and sub lists
    /// </summary>
    public void RemoveAllUpgrades()
    {
        blockUpgrades.Clear();

        turnStartUpgrades.Clear();
        turnEndUpgrades.Clear();
        placeUpgrades.Clear();
        targetReplacementUpgrade = null;
        targetUpgrades.Clear();
        attackUpgrades.Clear();
        attackConditionUpgrades.Clear();
        onHitUpgrades.Clear();
        getHitUpgrades.Clear();

    }

    

    public void CheckTurnStartUpgrades(GameTypes.Turn turn)
    {
        foreach(ITurnStartUpgrade turnStartUpgrade in turnStartUpgrades.ToList()) // the .ToList() creates a copy so that any changes to the original list will not prevent this from running, this allows for upgrades to be deleted, but still counted the final time
        {
            if (turnStartUpgrade.isCurrentlyTrackingTurnStart)
            {
                turnStartUpgrade.TurnStartBehaviour(turn);
            }

        }
    }

    public void CheckTurnEndUpgrades(GameTypes.Turn turn)
    {
        foreach (ITurnEndUpgrade turnEndUpgrade in turnEndUpgrades.ToList())
        {
            if (turnEndUpgrade.isCurrentlyTrackingTurnEnd)
            {
                turnEndUpgrade.TurnEndBehaviour(turn);
            }

        }
    }


    /// <summary>
    /// Returns true if the block can proceed to targeting
    /// </summary>
    /// <returns></returns>
    public bool CheckPlaceUpgrades()
    {
        bool preventInitialTargeting = false; //this is the invers of what will be returned

        foreach(IPlaceUpgrade placeUpgrade in placeUpgrades.ToList())
        {
            if (placeUpgrade.preventInitialTargeting)
            {
                preventInitialTargeting = true;
            }

            placeUpgrade.PlaceBehaviour();

        }

        return !preventInitialTargeting;

    }

    public void CheckTargetReplacementUpgrades() // Atm this is only checks target replacement
    {
        if(targetReplacementUpgrade != null)
        {
            // do the new target technique
            targetReplacementUpgrade.Target(blockController);
        }
        else
        {
            blockController.BaseTarget();
        }
    }

    public void CheckAttackUpgrades() // Atm this does nothing, as there are no attack upgrades
    {
        if (attackUpgrades.Count == 0) // if there are no upgrades
        {
            return;
        }
        else
        {
            print("There is an attack upgrade"); // figure this part out
        }

    }

    /// <summary>
    /// Returns true if all attack conditons within the upgrades have been met
    /// </summary>
    /// <param name="targetBlockController"></param>
    /// <returns></returns>
    public bool CheckAttackConditionUpgrades(BlockController targetBlockController) // I may choose to separate atack conditions so that they arte not a subset of attackUpgrades as i suspect they will be handled completly differently
    {

        foreach (IAttackConditionUpgrade conditionUpgrade in attackConditionUpgrades.ToList())
        {

            //print(conditionUpgrade.OverwriteAllyCheck);
            if (conditionUpgrade.OverwriteAllyCheck)
            {
                OverwriteBaseAllyCheck = true;
            }

            if (conditionUpgrade.OverwriteNilPowerCheck)
            {
                OverwriteBaseNilPowerCheck = true;
            }


            if (!conditionUpgrade.CheckCanAttack(blockController, targetBlockController)) // if any of the checks fail, the attack will fail
            {
                return false;
            }

        }




        return true; // if it gets to this point, that means that none of the checks in the upgrades have failed
    }


    public void CheckOnHitUpgrades(bool didCapture, int attackPower, GameTypes.DirectionEnum attackDir, BlockController defender)
    {
        foreach (IOnHitUpgrade onHitUpgrade in onHitUpgrades.ToList())
        {
            onHitUpgrade.OnHitBehaviour(didCapture, attackPower, attackDir, defender);
        }
    }


    public void CheckGetHitUpgrades(bool isBeforeCapture, bool isCaptured, int attackPower, GameTypes.DirectionEnum defendDir, BlockController attacker)
    {
        foreach (IGetHitUpgrade getHitUpgrade in getHitUpgrades.ToList())
        {
            if(isBeforeCapture == getHitUpgrade.isBeforeCapture) //if the bool passed into hte function matches when the upgrade says it should apply then run the upgrade
            {
                getHitUpgrade.GetHitBehaviour(isCaptured, attackPower, defendDir, attacker);
            }
        }
    }

    */

    #endregion


}
