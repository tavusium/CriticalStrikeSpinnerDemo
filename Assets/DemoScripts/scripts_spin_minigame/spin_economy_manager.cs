
using System.Collections.Generic;
using UnityEngine;

public class SpinEconomyManager : MonoBehaviour
{
    [Header("Currency")]
    [SerializeField] private player_currency_manager ref_player_currency_manager;

    [Header("Revive Settings")]
    [SerializeField] private int base_revive_cost = 25;
    [SerializeField] private int revive_cost_multiplier = 2;

    private readonly List<RewardEntry> collected_items = new();

    private int num_revives = 0;


    private void OnEnable()
    {
        SpinEvents.RewardCollectionRequested += HandleRewardCollectionRequested;
        SpinEvents.RewardsClaimRequested += HandleRewardsClaimRequested;
        SpinEvents.EconomyResetRequested += HandleEconomyResetRequested;
        SpinEvents.RevivePurchaseRequested += HandleRevivePurchaseRequested;
        SpinEvents.ReviveCostRequested += CalculateReviveCost;
    }


    private void OnDisable()
    {
        SpinEvents.RewardCollectionRequested -= HandleRewardCollectionRequested;
        SpinEvents.RewardsClaimRequested -= HandleRewardsClaimRequested;
        SpinEvents.EconomyResetRequested -= HandleEconomyResetRequested;
        SpinEvents.RevivePurchaseRequested -= HandleRevivePurchaseRequested;
        SpinEvents.ReviveCostRequested -= CalculateReviveCost;
    }


    // Reward collection

    private void HandleRewardCollectionRequested(RewardEntry reward)
    {
        int possibleIndex = collected_items.FindIndex(
            item => item.item_data.item_id == reward.item_data.item_id
        );

        bool isNew = possibleIndex == -1;

        if (isNew)
        {
            collected_items.Add(new RewardEntry
            {
                item_data = reward.item_data,
                amount = reward.amount
            });

            possibleIndex = collected_items.Count - 1;
        }
        else
        {
            collected_items[possibleIndex].amount += reward.amount;
        }

        SpinRewardCollectionResult result =
            new SpinRewardCollectionResult(
                possibleIndex,
                collected_items[possibleIndex],
                isNew
            );

        SpinEvents.RaiseRewardCollected(result);
    }


    // Claim rewards

    private void HandleRewardsClaimRequested()
    {
        foreach (RewardEntry item in collected_items)
        {
            ref_player_currency_manager.AddToPlayerInventory(
                item.item_data.reward_type,
                item.amount
            );
        }

        collected_items.Clear();
    }


    // Reset

    private void HandleEconomyResetRequested()
    {
        collected_items.Clear();
        num_revives = 0;
    }


    // Revive

    private int CalculateReviveCost()
    {
        return base_revive_cost *
               (int)Mathf.Pow(revive_cost_multiplier, num_revives);
    }


    private void HandleRevivePurchaseRequested()
    {
        int playerGold = ref_player_currency_manager.GetPlayerGold();
        int reviveCost = CalculateReviveCost();

        if (playerGold < reviveCost)
        {
            SpinEvents.RaiseRevivePurchaseCompleted(false);
            return;
        }

        ref_player_currency_manager.UpdatePlayerGold(
            playerGold - reviveCost
        );

        num_revives++;

        SpinEvents.RaiseRevivePurchaseCompleted(true);
    }
}
