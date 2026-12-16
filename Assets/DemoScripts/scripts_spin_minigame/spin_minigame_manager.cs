using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class spin_minigame_manager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject ref_content_panel;
    [SerializeField] private GameObject ref_loseview_popup;
    [SerializeField] private GameObject ref_lastchance_popup;
    [SerializeField] private GameObject ref_leave_popup;
    [SerializeField] private GameObject ref_ui_minigame;

    [Header("External Managers")]
    [SerializeField] private spin_zone_manager ref_spin_zone_manager;
    [SerializeField] private spin_counter_manager ref_spin_counter_manager;
    [SerializeField] private UI_mainscreen_manager ref_ui_mainscreen_manager;

    [Header("Prefab References")]
    [SerializeField] private ui_comp_reward_entry prefab_content_entry;


    [Header("Reward Lists")]
    [SerializeField] private spin_wheel_zone_reward_list bronze_wheel_rewards;

    [SerializeField] private spin_wheel_zone_reward_list silver_wheel_rewards;

    [SerializeField] private spin_wheel_zone_reward_list gold_wheel_rewards;


    [Header("Audio")]
    [SerializeField] private AudioSource ref_audio_source;

    [SerializeField] private AudioClip sfx_revive;
    [SerializeField] private AudioClip sfx_giveup;
    [SerializeField] private AudioClip sfx_leave;
    [SerializeField] private AudioClip sfx_goback;
    [SerializeField] private AudioClip sfx_lastchance_panel;








    // Minigame variables
    private SpinWheelZoneType current_zone_type = SpinWheelZoneType.RiskZone;
    private int current_spin_round = 1;
    private spin_wheel_zone_reward_list current_rewards;

    private int safe_per_rounds = 3; // Every 5 rounds, the player enters a safe zone
    private int super_per_rounds = 9; // Every 30 rounds, the player enters a super zone

    private RewardEntry pendingPresentationReward;


    private void OnValidate()
    {
        if (ref_audio_source == null)
            ref_audio_source = GameObject.Find("audiosource_sfx").GetComponent<AudioSource>();


        if (ValidateRewardList(bronze_wheel_rewards) == false)
        {
            // Risk Zone rewards must have exactly 8 items, with one bomb.
            // Something is wrong with the bronze_wheel_rewards list. Please check the inspector.

        }

    }

    private void OnEnable()
    {
        SpinEvents.SpinLanded += HandleSpinLanded;
        SpinEvents.RewardPresentationCompleted += HandleRewardPresentationCompleted;
        SpinEvents.RewardCollected += HandleRewardCollected;
        SpinEvents.RevivePurchaseCompleted += HandleRevivePurchaseCompleted;
    }

    private void OnDisable()
    {
        SpinEvents.SpinLanded -= HandleSpinLanded;
        SpinEvents.RewardPresentationCompleted -= HandleRewardPresentationCompleted;
        SpinEvents.RewardCollected -= HandleRewardCollected;
        SpinEvents.RevivePurchaseCompleted -= HandleRevivePurchaseCompleted;
    }



    private void Awake()
    {
        current_rewards = bronze_wheel_rewards; // Default to bronze awards

        ref_loseview_popup.SetActive(false);
        ref_lastchance_popup.SetActive(false);
        ref_leave_popup.SetActive(false);
        ref_ui_minigame.SetActive(false);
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

        pendingPresentationReward = landedReward;

        SpinEvents.RaiseRewardCollectionRequested(
        ScaledReward(landedReward)
    );
    }

    private void HandleRewardCollected(SpinRewardCollectionResult result)
    {
        ui_comp_reward_entry entry;

        if (result.is_new)
        {
            entry = Instantiate(
                prefab_content_entry,
                ref_content_panel.transform
            );

            entry.Setup(
                result.reward.item_data,
                result.reward.amount
            );

            LayoutRebuilder.ForceRebuildLayoutImmediate(
                ref_content_panel.GetComponent<RectTransform>()
            );
        }
        else
        {
            entry = ref_content_panel.transform
                .GetChild(result.index)
                .GetComponent<ui_comp_reward_entry>();

            entry.UpdateAmount(result.reward.amount);
        }

        // Presentation receives the original, unscaled reward,
        // preserving the previous fly-effect behavior.
        SpinEvents.RaiseRewardPresentationRequested(
            pendingPresentationReward,
            entry.GetComponent<RectTransform>()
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
        ref_loseview_popup.GetComponent<ui_spin_loseview_box>().ShowLoseView();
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

    private void HandleRevivePurchaseCompleted(bool success)
    {
        if (!success)
        {
            // TODO: Show insufficient currency message.
            return;
        }

        ref_loseview_popup
            .GetComponent<ui_spin_loseview_box>()
            .AnimateHide();

        ref_audio_source.PlayOneShot(sfx_revive, 1f);

        SpinEvents.RaiseSpinButtonAvailabilityChanged(true);
    }


    public void HandleGiveUp()
    {
        ref_audio_source.PlayOneShot(sfx_lastchance_panel, 1f);
        ref_lastchance_popup.SetActive(true);
    }

    public void HandleLastChanceGiveUp()
    {
        // Exit the minigame.

        // Lose effects can be handled here if needed.
        ref_audio_source.PlayOneShot(sfx_giveup, 1f);
        ExitMinigame();
    }

    public void HandleLeaveButton()
    {
        ref_audio_source.PlayOneShot(sfx_leave, 1f);
        ref_leave_popup.SetActive(true);
    }

    public void HandleLeaveGoBack()
    {
        ref_audio_source.PlayOneShot(sfx_goback, 1f);
        ref_leave_popup.SetActive(false);
    }

    public void HandleLastChanceGoBack()
    {
        ref_audio_source.PlayOneShot(sfx_goback, 1f);
        ref_lastchance_popup.SetActive(false);
    }

    public void HandleClaimRewardsAndExit() // Leave button used.
    {
        // Here we handle the logic for claiming the rewards.
        SpinEvents.RaiseRewardsClaimRequested();

        ref_audio_source.PlayOneShot(sfx_leave, 1f);
        ExitMinigame();

    }

    // Exit and Start Methods can be optimized. But causes no issues for now. So we can leave it as is.

    private void ExitMinigame()
    {
        // Clear the collected items and reset the UI
        SpinEvents.RaiseEconomyResetRequested();
        foreach (Transform child in ref_content_panel.transform)
        {
            Destroy(child.gameObject);
        }
        ref_ui_minigame.SetActive(false); // Hide the minigame UI
        ref_loseview_popup.SetActive(false); // Hide the loseview popup
        ref_lastchance_popup.SetActive(false); // Hide the lastchance popup
        ref_leave_popup.SetActive(false); // Hide the leave popup
        ref_spin_counter_manager.ResetSpinCounter(safe_per_rounds, super_per_rounds);
        ref_ui_mainscreen_manager.ShowMainScreen(); // Show the main screen UI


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
        foreach (Transform child in ref_content_panel.transform)
        {
            Destroy(child.gameObject);
        }

        ref_spin_zone_manager.UpdateZoneBoxes(SpinWheelZoneType.RiskZone, 0, safe_per_rounds, super_per_rounds);
        ref_ui_minigame.SetActive(true);
        SetZone(SpinWheelZoneType.RiskZone, true);
        SpinEvents.RaiseSpinButtonAvailabilityChanged(true);
        ref_ui_mainscreen_manager.HideMainScreen(); // Hide the main screen UI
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
