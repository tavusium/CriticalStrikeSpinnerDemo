
using UnityEngine;
using UnityEngine.UI;

public class SpinPresentationManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject ref_content_panel;
    [SerializeField] private GameObject ref_loseview_popup;
    [SerializeField] private GameObject ref_lastchance_popup;
    [SerializeField] private GameObject ref_leave_popup;
    [SerializeField] private GameObject ref_ui_minigame;

    [Header("External UI Manager")]
    [SerializeField] private UI_mainscreen_manager ref_ui_mainscreen_manager;

    [Header("Prefab References")]
    [SerializeField] private ui_comp_reward_entry prefab_content_entry;

    [Header("Audio")]
    [SerializeField] private AudioSource ref_audio_source;
    [SerializeField] private AudioClip sfx_revive;
    [SerializeField] private AudioClip sfx_giveup;
    [SerializeField] private AudioClip sfx_leave;
    [SerializeField] private AudioClip sfx_goback;
    [SerializeField] private AudioClip sfx_lastchance_panel;

    private void OnEnable()
    {
        SpinEvents.RewardCollected += HandleRewardCollected;
        SpinEvents.RevivePurchaseCompleted += HandleRevivePurchaseCompleted;

        SpinEvents.UiSoundRequested += HandleUiSoundRequested;

        SpinEvents.LoseViewRequested += HandleLoseViewRequested;
        SpinEvents.GiveUpPopupRequested += HandleGiveUpPopupRequested;
        SpinEvents.LeavePopupRequested += HandleLeavePopupRequested;
        SpinEvents.LeavePopupClosed += HandleLeavePopupClosed;
        SpinEvents.LastChancePopupClosed += HandleLastChancePopupClosed;

        SpinEvents.MinigameStarted += HandleMinigameStarted;
        SpinEvents.MinigameExited += HandleMinigameExited;
    }

    private void OnDisable()
    {
        SpinEvents.RewardCollected -= HandleRewardCollected;
        SpinEvents.RevivePurchaseCompleted -= HandleRevivePurchaseCompleted;

        SpinEvents.UiSoundRequested -= HandleUiSoundRequested;

        SpinEvents.LoseViewRequested -= HandleLoseViewRequested;
        SpinEvents.GiveUpPopupRequested -= HandleGiveUpPopupRequested;
        SpinEvents.LeavePopupRequested -= HandleLeavePopupRequested;
        SpinEvents.LeavePopupClosed -= HandleLeavePopupClosed;
        SpinEvents.LastChancePopupClosed -= HandleLastChancePopupClosed;

        SpinEvents.MinigameStarted -= HandleMinigameStarted;
        SpinEvents.MinigameExited -= HandleMinigameExited;
    }

    private void Awake()
    {
        ref_loseview_popup.SetActive(false);
        ref_lastchance_popup.SetActive(false);
        ref_leave_popup.SetActive(false);
        ref_ui_minigame.SetActive(false);
    }

    private void HandleRewardCollected(SpinRewardCollectionResult result)
    {
        if (ref_content_panel == null || prefab_content_entry == null)
            return;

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
            if (result.index < 0 ||
                result.index >= ref_content_panel.transform.childCount)
            {
                return;
            }

            entry = ref_content_panel.transform
                .GetChild(result.index)
                .GetComponent<ui_comp_reward_entry>();

            if (entry == null)
                return;

            entry.UpdateAmount(result.reward.amount);
        }

        SpinEvents.RaiseRewardEntryReady(
            entry.GetComponent<RectTransform>()
        );
    }

    // Popup presentation

    private void HandleLoseViewRequested()
    {
        ref_loseview_popup
            .GetComponent<ui_spin_loseview_box>()
            .ShowLoseView();
    }

    private void HandleRevivePurchaseCompleted(bool success)
    {
        if (!success)
            return;

        ref_loseview_popup
            .GetComponent<ui_spin_loseview_box>()
            .AnimateHide();

        PlaySound(SpinUiSound.Revive);

        SpinEvents.RaiseSpinButtonAvailabilityChanged(true);
    }

    private void HandleGiveUpPopupRequested()
    {
        ref_lastchance_popup.SetActive(true);
    }

    private void HandleLeavePopupRequested()
    {
        ref_leave_popup.SetActive(true);
    }

    private void HandleLeavePopupClosed()
    {
        ref_leave_popup.SetActive(false);
    }

    private void HandleLastChancePopupClosed()
    {
        ref_lastchance_popup.SetActive(false);
    }

    // Minigame screen presentation

    private void HandleMinigameStarted()
    {
        ClearRewardEntries();

        ref_ui_minigame.SetActive(true);
        ref_ui_mainscreen_manager.HideMainScreen();
    }

    private void HandleMinigameExited()
    {
        ClearRewardEntries();

        ref_ui_minigame.SetActive(false);
        ref_loseview_popup.SetActive(false);
        ref_lastchance_popup.SetActive(false);
        ref_leave_popup.SetActive(false);

        ref_ui_mainscreen_manager.ShowMainScreen();
    }

    private void ClearRewardEntries()
    {
        foreach (Transform child in ref_content_panel.transform)
        {
            Destroy(child.gameObject);
        }
    }

    // Audio presentation

    private void HandleUiSoundRequested(SpinUiSound sound)
    {
        PlaySound(sound);
    }

    private void PlaySound(SpinUiSound sound)
    {
        if (ref_audio_source == null)
            return;

        AudioClip clip = sound switch
        {
            SpinUiSound.Revive => sfx_revive,
            SpinUiSound.GiveUp => sfx_giveup,
            SpinUiSound.Leave => sfx_leave,
            SpinUiSound.GoBack => sfx_goback,
            SpinUiSound.LastChancePanel => sfx_lastchance_panel,
            _ => null
        };

        if (clip != null)
            ref_audio_source.PlayOneShot(clip, 1f);
    }
}
