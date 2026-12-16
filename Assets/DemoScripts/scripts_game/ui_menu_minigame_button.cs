using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class UIMenuMinigameButton : MonoBehaviour
{
    [FormerlySerializedAs("ref_spin_minigame_manager")]
    [SerializeField] private SpinMinigameManager _refSpinMinigameManager;

    [FormerlySerializedAs("ref_audio_source")]
    [SerializeField] private AudioSource _refAudioSource;

    [FormerlySerializedAs("sfx_button_click")]
    [SerializeField] private AudioClip _sfxButtonClick;

    [FormerlySerializedAs("safe_per_rounds")]
    [SerializeField] private int _safePerRounds = 3;

    [FormerlySerializedAs("super_per_rounds")]
    [SerializeField] private int _superPerRounds = 9;

    private Button _refMinigameStartButton;

    private void OnValidate()
    {
        if (_refSpinMinigameManager == null)
            _refSpinMinigameManager = GameObject.Find("spin_minigame_manager").GetComponent<SpinMinigameManager>();

        if (_refAudioSource == null)
            _refAudioSource = GameObject.Find("audiosource_sfx").GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        _refMinigameStartButton = GetComponent<Button>();
        _refMinigameStartButton.onClick.AddListener(OnClickStartButton);
    }

    private void OnDisable()
    {
        _refMinigameStartButton.onClick.RemoveListener(OnClickStartButton);
    }

    private void OnClickStartButton()
    {
        _refSpinMinigameManager.SetPeriod(_safePerRounds, _superPerRounds);
        _refAudioSource.PlayOneShot(_sfxButtonClick);
        _refSpinMinigameManager.HandleStartMinigame();
    }
}