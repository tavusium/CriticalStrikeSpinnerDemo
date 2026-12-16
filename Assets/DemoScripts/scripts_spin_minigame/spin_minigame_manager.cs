using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class spin_minigame_manager : MonoBehaviour
{

    [Header("External Managers")]
    [SerializeField] private spin_zone_manager ref_spin_zone_manager;
    [SerializeField] private spin_counter_manager ref_spin_counter_manager;

    [Header("Reward Lists")]
    [SerializeField] private spin_wheel_zone_reward_list bronze_wheel_rewards;

    [SerializeField] private spin_wheel_zone_reward_list silver_wheel_rewards;

    [SerializeField] private spin_wheel_zone_reward_list gold_wheel_rewards;



    // Minigame variables
    private SpinWheelZoneType current_zone_type = SpinWheelZoneType.RiskZone;
    private int current_spin_round = 1;
    private spin_wheel_zone_reward_list current_rewards;

    private int safe_per_rounds = 3; // Every 5 rounds, the player enters a safe zone
    private int super_per_rounds = 9; // Every 30 rounds, the player enters a super zone

    private RewardEntry pendingPresentationReward;


    private void OnValidate()
    {
        if (ValidateRewardList(bronze_wheel_rewards) == false)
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
        current_rewards = bronze_wheel_rewards; // Default to bronze awards

        ref_spin_counter_manager.ResetSpinCounter(safe_per_rounds, super_per_rounds);
    }


    private void HandleSpinLanded(int landedIndex)
    {
        if (current_rewards == null ||
            landedIndex < 0 ||
            landedIndex >= current_rewards.reward_list.Length)
        {
            return;
        }

        RewardEntry landedReward = current_rewards.reward_list[landedIndex];

        if (landedReward.item_data.reward_type == SpinRewardType.Bomb)
        {
            SpinEvents.RaiseBombLanded();
            TriggerLose();
            return;
        }

        pendingPresentationReward = ScaledReward(landedReward);

        SpinEvents.RaiseRewardCollectionRequested(
        ScaledReward(landedReward)
    );
    }

    private void HandleRewardEntryReady(RectTransform target)
    {
        SpinEvents.RaiseRewardPresentationRequested(
            pendingPresentationReward,
            target
        );
    }

    private void HandleRewardPresentationCompleted()
    {
        IncreaseSpinRound();

        SpinEvents.RaiseSpinButtonAvailabilityChanged(true);
    }





    public void IncreaseSpinRound() //This is always called after a spin is completed.
    {
        current_spin_round++;

        SpinWheelZoneType next_zone_type;

        if (current_spin_round % super_per_rounds == 0)
        {
            // Super Zone
            next_zone_type = SpinWheelZoneType.SuperZone;
            current_rewards = gold_wheel_rewards;
        }
        else if (current_spin_round % safe_per_rounds == 0)
        {
            // Safe Zone
            next_zone_type = SpinWheelZoneType.SafeZone;
            current_rewards = silver_wheel_rewards;
        }
        else
        {
            // Risk Zone
            next_zone_type = SpinWheelZoneType.RiskZone;
            current_rewards = bronze_wheel_rewards;
        }

        // Safe Zone X | Super Zone X boxes. Top-Right
        ref_spin_zone_manager.UpdateZoneBoxes(next_zone_type, current_spin_round, safe_per_rounds, super_per_rounds);

        // Update The Zone counter bar on the Top of the screen.
        ref_spin_counter_manager.Increment(current_spin_round, safe_per_rounds, super_per_rounds);


        SetZone(next_zone_type, true);
    }



    /// <summary>
    /// Sets the period for safe and super rounds.
    /// Only call this before HandleStartMinigame, when necessary.
    /// </summary>
    /// <param name="safeRounds">Safe round period.</param>
    /// <param name="superRounds">Super round period.</param>
    public void SetPeriod(int safeRounds, int superRounds)
    {
        safe_per_rounds = safeRounds;
        super_per_rounds = superRounds;
    }



    private void SetZone(SpinWheelZoneType zone_type, bool forceSet = false)
    {
        if (current_zone_type == zone_type && !forceSet) return;

        current_zone_type = zone_type;

        SpinEvents.RaiseZoneChanged(
        zone_type,
        ScaledRewardList(current_rewards),
        forceSet
    );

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

    private RewardEntry ScaledReward(RewardEntry reward)
    {
        return new RewardEntry
        {
            item_data = reward.item_data,
            amount = Mathf.Max(1, Mathf.FloorToInt(reward.amount * current_spin_round / 2.2f)) // Scale the reward based on the current spin round.
        };
    }

    private spin_wheel_zone_reward_list ScaledRewardList(spin_wheel_zone_reward_list reward_list)
    {
        spin_wheel_zone_reward_list scaled_list = ScriptableObject.CreateInstance<spin_wheel_zone_reward_list>();

        for (int i = 0; i < reward_list.reward_list.Length; i++)
        {
            scaled_list.reward_list[i] = ScaledReward(reward_list.reward_list[i]);
        }

        return scaled_list;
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

        ref_spin_counter_manager.ResetSpinCounter(safe_per_rounds, super_per_rounds);


        // If the last played round is silver or gold, when the player 
        // starts the second time, it shows silver or gold then changes.
        // We want to prevent that.
        SetZone(SpinWheelZoneType.RiskZone, true);


    }

    public void HandleStartMinigame()
    {
        // Reset the minigame state
        current_spin_round = 1;
        current_zone_type = SpinWheelZoneType.RiskZone;
        current_rewards = bronze_wheel_rewards;

        // Clear any previous collected items and UI entries. NOT ACTUALLY NECESSARY
        SpinEvents.RaiseEconomyResetRequested();
        SpinEvents.RaiseMinigameStarted();

        ref_spin_zone_manager.UpdateZoneBoxes(SpinWheelZoneType.RiskZone, 0, safe_per_rounds, super_per_rounds);
        SetZone(SpinWheelZoneType.RiskZone, true);
        SpinEvents.RaiseSpinButtonAvailabilityChanged(true);
        ref_spin_counter_manager.ResetSpinCounter(safe_per_rounds, super_per_rounds);

    }


    // Validation

    bool ValidateRewardList(spin_wheel_zone_reward_list reward_list)
    {
        if (reward_list.reward_list.Length != 8)
        {
            return false;
        }

        int bomb_count = 0;
        foreach (var reward in reward_list.reward_list)
        {
            if (reward.item_data == null)
            {
                return false;
            }

            if (reward.item_data.reward_type == SpinRewardType.Bomb)
            {
                bomb_count++;
            }

        }

        if (bomb_count != 1)
        {
            return false;
        }

        return true;
    }

}
