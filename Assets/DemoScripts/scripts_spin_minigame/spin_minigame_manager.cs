using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class SpinMinigameManager : MonoBehaviour
{

    [Header("External Managers")]
    [SerializeField, FormerlySerializedAs("ref_spin_zone_manager")] private SpinZoneManager _refSpinZoneManager;
    [SerializeField, FormerlySerializedAs("ref_spin_counter_manager")] private SpinCounterManager _refSpinCounterManager;

    [Header("Reward Lists")]
    [SerializeField, FormerlySerializedAs("bronze_wheel_rewards")] private spin_wheel_zone_reward_list _bronzeWheelRewards;

    [SerializeField, FormerlySerializedAs("silver_wheel_rewards")] private spin_wheel_zone_reward_list _silverWheelRewards;

    [SerializeField, FormerlySerializedAs("gold_wheel_rewards")] private spin_wheel_zone_reward_list _goldWheelRewards;



    // Minigame variables
    private SpinWheelZoneType _currentZoneType = SpinWheelZoneType.RiskZone;
    private int _currentSpinRound = 1;
    private spin_wheel_zone_reward_list _currentRewards;

    private int _safePerRounds = 3; // Every 5 rounds, the player enters a safe zone
    private int _superPerRounds = 9; // Every 30 rounds, the player enters a super zone

    private const float _reward_scaling_divisor = 2.2f; // This is used to scale the rewards based on the current spin round.
    private const int _expectedRewardListLength = 8; // Each zone should have exactly 8 rewards, including one bomb.
    private const int _expectedBombCount = 1; // Each zone should have exactly one bomb.

    private RewardEntry _pendingPresentationReward;


    private void OnValidate()
    {
        if (ValidateRewardList(_bronzeWheelRewards) == false)
        {
            // Risk Zone rewards must have exactly 8 items, with one bomb.
            // If this block runs, something is wrong with the bronze_wheel_rewards list. Please check the inspector.

        }
    }

    private void OnEnable()
    {
        SpinEvents.SpinLanded += HandleSpinLanded;
        SpinEvents.RewardPresentationCompleted += HandleRewardPresentationCompleted;
        SpinEvents.RewardEntryReady += HandleRewardEntryReady;
    }

    private void OnDisable()
    {
        SpinEvents.SpinLanded -= HandleSpinLanded;
        SpinEvents.RewardPresentationCompleted -= HandleRewardPresentationCompleted;
        SpinEvents.RewardEntryReady -= HandleRewardEntryReady;
    }



    private void Awake()
    {
        _currentRewards = _bronzeWheelRewards; // Default to bronze awards

        _refSpinCounterManager.ResetSpinCounter(_safePerRounds, _superPerRounds);
    }


    private void HandleSpinLanded(int _landedIndex)
    {
        if (_currentRewards == null ||
            _landedIndex < 0 ||
            _landedIndex >= _currentRewards.reward_list.Length)
        {
            return;
        }

        RewardEntry _landedReward = _currentRewards.reward_list[_landedIndex];

        if (_landedReward.item_data.reward_type == SpinRewardType.Bomb)
        {
            SpinEvents.RaiseBombLanded();
            TriggerLose();
            return;
        }

        _pendingPresentationReward = ScaledReward(_landedReward);

        SpinEvents.RaiseRewardCollectionRequested(
        ScaledReward(_landedReward)
    );
    }

    private void HandleRewardEntryReady(RectTransform _target)
    {
        SpinEvents.RaiseRewardPresentationRequested(
            _pendingPresentationReward,
            _target
        );
    }

    private void HandleRewardPresentationCompleted()
    {
        bool isZoneChanged = IncreaseSpinRound();
        if (!isZoneChanged)
        {
            SpinEvents.RaiseSpinButtonAvailabilityChanged(true);
        }
    }





    public bool IncreaseSpinRound() //This is always called after a spin is completed.
    {
        _currentSpinRound++;

        SpinWheelZoneType _nextZoneType;

        if (_currentSpinRound % _superPerRounds == 0)
        {
            // Super Zone
            _nextZoneType = SpinWheelZoneType.SuperZone;
            _currentRewards = _goldWheelRewards;
        }
        else if (_currentSpinRound % _safePerRounds == 0)
        {
            // Safe Zone
            _nextZoneType = SpinWheelZoneType.SafeZone;
            _currentRewards = _silverWheelRewards;
        }
        else
        {
            // Risk Zone
            _nextZoneType = SpinWheelZoneType.RiskZone;
            _currentRewards = _bronzeWheelRewards;
        }

        // Safe Zone X | Super Zone X boxes. Top-Right
        _refSpinZoneManager.UpdateZoneBoxes(_nextZoneType, _currentSpinRound, _safePerRounds, _superPerRounds);

        // Update The Zone counter bar on the Top of the screen.
        _refSpinCounterManager.Increment(_currentSpinRound, _safePerRounds, _superPerRounds);


        return SetZone(_nextZoneType);
    }



    /// <summary>
    /// Sets the period for safe and super rounds.
    /// Only call this before HandleStartMinigame, when necessary.
    /// </summary>
    /// <param name="safeRounds">Safe round period.</param>
    /// <param name="superRounds">Super round period.</param>
    public void SetPeriod(int _safeRounds, int _superRounds)
    {
        _safePerRounds = _safeRounds;
        _superPerRounds = _superRounds;
    }



    private bool SetZone(SpinWheelZoneType _zoneType, bool _forceSet = false)
    {
        if (_currentZoneType == _zoneType && !_forceSet) return false;

        _currentZoneType = _zoneType;

        SpinEvents.RaiseZoneChanged(
        _zoneType,
        ScaledRewardList(_currentRewards),
        _forceSet
    );
        return true;

    }

    public void TriggerLose()
    {
        // We can add additional logic for losing, such as showing a UI panel or deducting currency.
        SpinEvents.RaiseLoseViewRequested();
    }


    public int CalculateReviveCost()
    {
        return SpinEvents.RequestReviveCost();
    }

    private RewardEntry ScaledReward(RewardEntry _reward)
    {
        return new RewardEntry
        {
            item_data = _reward.item_data,
            amount = Mathf.Max(1, Mathf.FloorToInt(_reward.amount * _currentSpinRound / _reward_scaling_divisor)) // Scale the reward based on the current spin round.
        };
    }

    private spin_wheel_zone_reward_list ScaledRewardList(spin_wheel_zone_reward_list _rewardList)
    {
        spin_wheel_zone_reward_list _scaledList = ScriptableObject.CreateInstance<spin_wheel_zone_reward_list>();

        for (int _i = 0; _i < _rewardList.reward_list.Length; _i++)
        {
            _scaledList.reward_list[_i] = ScaledReward(_rewardList.reward_list[_i]);
        }

        return _scaledList;
    }



    // Popup handling methods
    public void HandleReviveWithGold()
    {
        SpinEvents.RaiseRevivePurchaseRequested();
    }


    public void HandleGiveUp()
    {
        SpinEvents.RaiseUiSoundRequested(SpinUiSound.LastChancePanel);
        SpinEvents.RaiseGiveUpPopupRequested();
    }

    public void HandleLastChanceGiveUp()
    {
        // Exit the minigame.

        // Lose effects can be handled here if needed.
        SpinEvents.RaiseUiSoundRequested(SpinUiSound.GiveUp);
        ExitMinigame();
    }

    public void HandleLeaveButton()
    {
        SpinEvents.RaiseUiSoundRequested(SpinUiSound.Leave);
        SpinEvents.RaiseLeavePopupRequested();
    }

    public void HandleLeaveGoBack()
    {
        SpinEvents.RaiseUiSoundRequested(SpinUiSound.GoBack);
        SpinEvents.RaiseLeavePopupClosed();
    }

    public void HandleLastChanceGoBack()
    {
        SpinEvents.RaiseUiSoundRequested(SpinUiSound.GoBack);
        SpinEvents.RaiseLastChancePopupClosed();
    }

    public void HandleClaimRewardsAndExit()
    {
        SpinEvents.RaiseRewardsClaimRequested();

        SpinEvents.RaiseUiSoundRequested(SpinUiSound.Leave);

        ExitMinigame();
    }

    // Exit and Start Methods can be optimized. But causes no issues for now. So we can leave it as is.

    private void ExitMinigame()
    {
        // Clear the collected items and reset the UI
        SpinEvents.RaiseEconomyResetRequested();
        SpinEvents.RaiseMinigameExited();

        _refSpinCounterManager.ResetSpinCounter(_safePerRounds, _superPerRounds);


        // If the last played round is silver or gold, when the player 
        // starts the second time, it shows silver or gold then changes.
        // We want to prevent that.
        SetZone(SpinWheelZoneType.RiskZone, true);


    }

    public void HandleStartMinigame()
    {
        // Reset the minigame state
        _currentSpinRound = 1;
        _currentZoneType = SpinWheelZoneType.RiskZone;
        _currentRewards = _bronzeWheelRewards;

        // Clear any previous collected items and UI entries. NOT ACTUALLY NECESSARY
        SpinEvents.RaiseEconomyResetRequested();
        SpinEvents.RaiseMinigameStarted();

        _refSpinZoneManager.UpdateZoneBoxes(SpinWheelZoneType.RiskZone, 0, _safePerRounds, _superPerRounds);
        SetZone(SpinWheelZoneType.RiskZone, true);
        SpinEvents.RaiseSpinButtonAvailabilityChanged(true);
        _refSpinCounterManager.ResetSpinCounter(_safePerRounds, _superPerRounds);

    }


    // Validation

    bool ValidateRewardList(spin_wheel_zone_reward_list _rewardList)
    {
        if (_rewardList.reward_list.Length != _expectedRewardListLength)
        {
            return false;
        }

        int _bombCount = 0;
        foreach (var _reward in _rewardList.reward_list)
        {
            if (_reward.item_data == null)
            {
                return false;
            }

            if (_reward.item_data.reward_type == SpinRewardType.Bomb)
            {
                _bombCount++;
            }

        }

        if (_bombCount != _expectedBombCount)
        {
            return false;
        }

        return true;
    }

}