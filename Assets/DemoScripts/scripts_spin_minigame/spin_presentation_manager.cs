using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class SpinPresentationManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField, FormerlySerializedAs("ref_content_panel")] private GameObject _refContentPanel;
    [SerializeField, FormerlySerializedAs("ref_loseview_popup")] private GameObject _refLoseviewPopup;
    [SerializeField, FormerlySerializedAs("ref_lastchance_popup")] private GameObject _refLastchancePopup;
    [SerializeField, FormerlySerializedAs("ref_leave_popup")] private GameObject _refLeavePopup;
    [SerializeField, FormerlySerializedAs("ref_ui_minigame")] private GameObject _refUiMinigame;

    [Header("External UI Manager")]
    [SerializeField, FormerlySerializedAs("ref_ui_mainscreen_manager")] private UIMainScreenManager _refUiMainscreenManager;

    [Header("Prefab References")]
    [SerializeField, FormerlySerializedAs("prefab_content_entry")] private UICompRewardEntry _prefabContentEntry;

    [Header("Audio")]
    [SerializeField, FormerlySerializedAs("ref_audio_source")] private AudioSource _refAudioSource;
    [SerializeField, FormerlySerializedAs("sfx_revive")] private AudioClip _sfxRevive;
    [SerializeField, FormerlySerializedAs("sfx_giveup")] private AudioClip _sfxGiveup;
    [SerializeField, FormerlySerializedAs("sfx_leave")] private AudioClip _sfxLeave;
    [SerializeField, FormerlySerializedAs("sfx_goback")] private AudioClip _sfxGoback;
    [SerializeField, FormerlySerializedAs("sfx_lastchance_panel")] private AudioClip _sfxLastchancePanel;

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
        _refLoseviewPopup.SetActive(false);
        _refLastchancePopup.SetActive(false);
        _refLeavePopup.SetActive(false);
        _refUiMinigame.SetActive(false);
    }

    private void HandleRewardCollected(SpinRewardCollectionResult _result)
    {
        if (_refContentPanel == null || _prefabContentEntry == null)
            return;

        UICompRewardEntry _entry;

        if (_result.is_new)
        {
            _entry = Instantiate(
                _prefabContentEntry,
                _refContentPanel.transform
            );

            _entry.Setup(
                _result.reward.item_data,
                _result.reward.amount
            );

            LayoutRebuilder.ForceRebuildLayoutImmediate(
                _refContentPanel.GetComponent<RectTransform>()
            );
        }
        else
        {
            if (_result.index < 0 ||
                _result.index >= _refContentPanel.transform.childCount)
            {
                return;
            }

            _entry = _refContentPanel.transform
                .GetChild(_result.index)
                .GetComponent<UICompRewardEntry>();

            if (_entry == null)
                return;

            _entry.UpdateAmount(_result.reward.amount);
        }

        SpinEvents.RaiseRewardEntryReady(
            _entry.GetComponent<RectTransform>()
        );
    }

    // Popup presentation

    private void HandleLoseViewRequested()
    {
        _refLoseviewPopup
            .GetComponent<UISpinLoseviewBox>()
            .ShowLoseView();
    }

    private void HandleRevivePurchaseCompleted(bool _success)
    {
        if (!_success)
            return;

        _refLoseviewPopup
            .GetComponent<UISpinLoseviewBox>()
            .AnimateHide();

        PlaySound(SpinUiSound.Revive);

        SpinEvents.RaiseSpinButtonAvailabilityChanged(true);
    }

    private void HandleGiveUpPopupRequested()
    {
        _refLastchancePopup.SetActive(true);
    }

    private void HandleLeavePopupRequested()
    {
        _refLeavePopup.SetActive(true);
    }

    private void HandleLeavePopupClosed()
    {
        _refLeavePopup.SetActive(false);
    }

    private void HandleLastChancePopupClosed()
    {
        _refLastchancePopup.SetActive(false);
    }

    // Minigame screen presentation

    private void HandleMinigameStarted()
    {
        ClearRewardEntries();

        _refUiMinigame.SetActive(true);
        _refUiMainscreenManager.HideMainScreen();
    }

    private void HandleMinigameExited()
    {
        ClearRewardEntries();

        _refUiMinigame.SetActive(false);
        _refLoseviewPopup.SetActive(false);
        _refLastchancePopup.SetActive(false);
        _refLeavePopup.SetActive(false);

        _refUiMainscreenManager.ShowMainScreen();
    }

    private void ClearRewardEntries()
    {
        foreach (Transform _child in _refContentPanel.transform)
        {
            Destroy(_child.gameObject);
        }
    }

    // Audio presentation

    private void HandleUiSoundRequested(SpinUiSound _sound)
    {
        PlaySound(_sound);
    }

    private void PlaySound(SpinUiSound _sound)
    {
        if (_refAudioSource == null)
            return;

        AudioClip _clip = _sound switch
        {
            SpinUiSound.Revive => _sfxRevive,
            SpinUiSound.GiveUp => _sfxGiveup,
            SpinUiSound.Leave => _sfxLeave,
            SpinUiSound.GoBack => _sfxGoback,
            SpinUiSound.LastChancePanel => _sfxLastchancePanel,
            _ => null
        };

        if (_clip != null)
            _refAudioSource.PlayOneShot(_clip, 1f);
    }
}