using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class SpinEconomyManager : MonoBehaviour
{
    [Header("Currency")]
    [FormerlySerializedAs("ref_player_currency_manager")]
    [SerializeField] private PlayerCurrenyManager _refPlayerCurrencyManager;

    [Header("Revive Settings")]
    [FormerlySerializedAs("base_revive_cost")]
    [SerializeField] private int _baseReviveCost = 25;

    [FormerlySerializedAs("revive_cost_multiplier")]
    [SerializeField] private int _reviveCostMultiplier = 2;

    [FormerlySerializedAs("collected_items")]
    private readonly List<RewardEntry> _collectedItems = new();

    [FormerlySerializedAs("num_revives")]
    private int _numRevives = 0;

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

    private void HandleRewardCollectionRequested(RewardEntry _reward)
    {
        int _possibleIndex = _collectedItems.FindIndex(
            _item => _item.item_data.item_id == _reward.item_data.item_id
        );

        bool _isNew = _possibleIndex == -1;

        if (_isNew)
        {
            _collectedItems.Add(new RewardEntry
            {
                item_data = _reward.item_data,
                amount = _reward.amount
            });

            _possibleIndex = _collectedItems.Count - 1;
        }
        else
        {
            _collectedItems[_possibleIndex].amount += _reward.amount;
        }

        SpinRewardCollectionResult _result =
            new SpinRewardCollectionResult(
                _possibleIndex,
                _collectedItems[_possibleIndex],
                _isNew
            );

        SpinEvents.RaiseRewardCollected(_result);
    }

    // Claim rewards

    private void HandleRewardsClaimRequested()
    {
        foreach (RewardEntry _item in _collectedItems)
        {
            _refPlayerCurrencyManager.AddToPlayerInventory(
                _item.item_data.reward_type,
                _item.amount
            );
        }

        _collectedItems.Clear();
    }

    // Reset

    private void HandleEconomyResetRequested()
    {
        _collectedItems.Clear();
        _numRevives = 0;
    }

    // Revive

    private int CalculateReviveCost()
    {
        return _baseReviveCost *
               (int)Mathf.Pow(_reviveCostMultiplier, _numRevives);
    }

    private void HandleRevivePurchaseRequested()
    {
        int _playerGold = _refPlayerCurrencyManager.GetPlayerGold();
        int _reviveCost = CalculateReviveCost();

        if (_playerGold < _reviveCost)
        {
            SpinEvents.RaiseRevivePurchaseCompleted(false);
            return;
        }

        _refPlayerCurrencyManager.UpdatePlayerGold(
            _playerGold - _reviveCost
        );

        _numRevives++;

        SpinEvents.RaiseRevivePurchaseCompleted(true);
    }
}