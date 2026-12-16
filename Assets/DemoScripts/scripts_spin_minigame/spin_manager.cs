using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.Serialization;

public class SpinManager : MonoBehaviour
{
    [Header("Spin Settings")]
    [FormerlySerializedAs("spin_duration")]
    [SerializeField] private const float _spinDuration = 2.3f;

    [Header("Appearance")]
    [FormerlySerializedAs("wheel_sprites")]
    [SerializeField] private spin_wheel_zone_appearence _wheelSprites;

    [Header("Audio")]
    [FormerlySerializedAs("ref_audio_source")]
    [SerializeField] private AudioSource _refAudioSource;

    [FormerlySerializedAs("sfx_barrel_spin")]
    [SerializeField] private AudioClip _sfxBarrelSpin;

    [FormerlySerializedAs("sfx_revolver_clicks")]
    [SerializeField] private AudioClip _sfxRevolverClicks;

    [FormerlySerializedAs("sfx_gunshot")]
    [SerializeField] private AudioClip _sfxGunshot;

    [FormerlySerializedAs("sfx_collect_cash")]
    [SerializeField] private AudioClip _sfxCollectCash;

    [FormerlySerializedAs("sfx_collect_gold")]
    [SerializeField] private AudioClip _sfxCollectGold;

    [FormerlySerializedAs("sfx_collect_item")]
    [SerializeField] private AudioClip _sfxCollectItem;

    [FormerlySerializedAs("sfx_outcome_item")]
    [SerializeField] private AudioClip _sfxOutcomeItem;

    [FormerlySerializedAs("sfx_outcome_item_valuable")]
    [SerializeField] private AudioClip _sfxOutcomeItemValuable;

    [FormerlySerializedAs("sfx_zone_safe_super")]
    [SerializeField] private AudioClip _sfxZoneSafeSuper;

    [Header("UI References")]
    [FormerlySerializedAs("ref_wheel_collection")]
    [SerializeField] private GameObject _refWheelCollection;

    [FormerlySerializedAs("ref_wheel_barrel")]
    [SerializeField] private GameObject _refWheelBarrel;

    [FormerlySerializedAs("ref_wheel_barrel_component")]
    [SerializeField] private SpinWheelBarrel _refWheelBarrelComponent;

    [FormerlySerializedAs("ref_wheel_title_tmp")]
    [SerializeField] private TMP_Text _refWheelTitleTmp;

    [FormerlySerializedAs("ref_wheel_description_tmp")]
    [SerializeField] private TMP_Text _refWheelDescriptionTmp;

    [FormerlySerializedAs("ref_wheel_indicator_image")]
    [SerializeField] private Image _refWheelIndicatorImage;

    [FormerlySerializedAs("ref_spin_button")]
    [SerializeField] private Button _refSpinButton; // offload this to minigame manager

    [FormerlySerializedAs("ref_ui_rewards_leave_button")]
    [SerializeField] private Button _refUiRewardsLeaveButton;

    private UIRewardFlyEffect _refUiRewardFlyEffect;

    // Lists of item IDs for different sound effects
    // There can be better ways to do this, but for now, this is a simple approach.
    private List<SpinRewardType> _cashSfxIdList = new List<SpinRewardType>
    {
        SpinRewardType.Cash, SpinRewardType.PointsArmor, SpinRewardType.PointsKnife,
        SpinRewardType.PointsPistol, SpinRewardType.PointsRifle,
        SpinRewardType.PointsShotgun, SpinRewardType.PointsSniper,
        SpinRewardType.PointsSMG, SpinRewardType.PointsVest, SpinRewardType.PointsSubmachine
    };

    private List<SpinRewardType> _goldSfxIdList = new List<SpinRewardType>
    {
        SpinRewardType.Gold, SpinRewardType.GrenadeM26, SpinRewardType.GrenadeM67,
        SpinRewardType.Molotov, SpinRewardType.Healthshot2Regenerator,
        SpinRewardType.Healthshot2Neurostim
    };

    // Wheel states
    private SpinWheelZoneType _currentZoneType = SpinWheelZoneType.RiskZone;
    private bool _isSpinning = false;
    private int _landedIndex = 0;

    // Editor-only validation method to get the button references
    private void OnValidate()
    {
        if (_refSpinButton == null)
            _refSpinButton = GameObject.Find("UI_button_spin").GetComponent<Button>();

        if (_refWheelCollection == null)
            _refWheelCollection = GameObject.Find("UI_wheel_collection");

        if (_refWheelBarrel == null)
            _refWheelBarrel = GameObject.Find("UI_wheel_barrel");

        if (_refWheelBarrelComponent == null)
            _refWheelBarrelComponent = _refWheelBarrel.GetComponent<SpinWheelBarrel>();

        if (_refWheelTitleTmp == null)
            _refWheelTitleTmp = GameObject.Find("UI_wheel_title_value").GetComponent<TMP_Text>();

        if (_refWheelDescriptionTmp == null)
            _refWheelDescriptionTmp = GameObject.Find("UI_wheel_description_value").GetComponent<TMP_Text>();

        if (_refWheelIndicatorImage == null)
            _refWheelIndicatorImage = GameObject.Find("UI_wheel_indicator").GetComponent<Image>();

        if (_refUiRewardsLeaveButton == null)
            _refUiRewardsLeaveButton = GameObject.Find("UI_rewards_button_leave").GetComponent<Button>();

        if (_refAudioSource == null)
            _refAudioSource = GameObject.Find("audiosource_sfx").GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        _refSpinButton.onClick.AddListener(SpinWheel);

        SpinEvents.ZoneChanged += HandleZoneChanged;
        SpinEvents.BombLanded += HandleBombLanded;
        SpinEvents.RewardPresentationRequested += HandleRewardPresentationRequested;
        SpinEvents.SpinButtonAvailabilityChanged += HandleSpinButtonAvailabilityChanged;

        _refUiRewardFlyEffect = GetComponent<UIRewardFlyEffect>();
    }

    private void OnDisable()
    {
        _refSpinButton.onClick.RemoveListener(SpinWheel);

        SpinEvents.ZoneChanged -= HandleZoneChanged;
        SpinEvents.BombLanded -= HandleBombLanded;
        SpinEvents.RewardPresentationRequested -= HandleRewardPresentationRequested;
        SpinEvents.SpinButtonAvailabilityChanged -= HandleSpinButtonAvailabilityChanged;
    }

    private void HandleZoneChanged(
        SpinWheelZoneType _zoneType,
        spin_wheel_zone_reward_list _rewards,
        bool _isSilent)
    {
        _currentZoneType = _zoneType;

        if (_isSilent)
        {
            // Update the wheel's appearance and data based on the zone type
            _refWheelBarrelComponent.ReconstructBarrel(_rewards);
            SwitchWheelZoneUI(_zoneType);
            UpdateLeaveButtonState();
            return;
        }

        // Update the wheel's appearance and data based on the zone type
        DisableSpinButton();

        _refAudioSource.PlayOneShot(_sfxRevolverClicks, 0.5f);

        if (_zoneType == SpinWheelZoneType.SafeZone || _zoneType == SpinWheelZoneType.SuperZone)
        {
            _refAudioSource.PlayOneShot(_sfxZoneSafeSuper, 0.8f);
        }

        _refWheelCollection.transform.DOLocalRotate(new Vector3(0, 180f, 0), 0.5f, RotateMode.FastBeyond360).SetLink(gameObject)
        .SetRelative()
        .SetEase(Ease.InSine)
        .OnComplete(() =>
        {
            SwitchWheelZoneUI(_zoneType);

            // Change slot contents while the wheel is flipped
            // Timing and Animation of this reconstruction can be adjusted for better visual effect.
            // But this version feels enough for now.
            _refWheelBarrelComponent.ReconstructBarrel(_rewards);

            _refWheelCollection.transform.DOLocalRotate(new Vector3(0, 180f, 0), 0.5f, RotateMode.FastBeyond360).SetLink(gameObject)
            .SetRelative()
            .SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                EnableSpinButton();
                UpdateLeaveButtonState();
            });
        });
    }

    public void SpinWheel()
    {
        if (_isSpinning) return;
        _isSpinning = true;

        // Generate a random number of steps to move forward
        int _forwardIndex = Random.Range(0, 8); // How many steps from the current index to move forward
        _landedIndex = (_forwardIndex + _landedIndex) % 8;

        // Spin to the current index plus 3-4 full rotations to cause the wheel to spin multiple times.
        float _spinAngle = 45f * _forwardIndex + 1080f; // Each index spans 45 degrees.

        DisableSpinButton();
        UpdateLeaveButtonState();

        // Play the spin sound effect
        _refAudioSource.PlayOneShot(_sfxBarrelSpin);

        // Animate the wheel spinning with a shake effect
        _refWheelBarrel.transform.DOShakeScale(1f, 0.025f, 10, 90, false).SetLink(gameObject);
        _refWheelBarrel.transform.DORotate(new Vector3(0, 0, _spinAngle), _spinDuration, RotateMode.FastBeyond360).SetLink(gameObject)
        .SetRelative(true)
        .SetEase(Ease.OutSine)
        .OnComplete(() =>
        {
            _isSpinning = false;

            DOVirtual.DelayedCall(0.15f, () =>
            {
                SpinEvents.RaiseSpinLanded(_landedIndex);
            }).SetLink(gameObject);
        });
    }

    private void HandleRewardPresentationRequested(
        RewardEntry _landedReward,
        RectTransform _target)
    {
        int _numOfFlyEffects =
            _landedReward.amount < 10 ? _landedReward.amount : 15;

        if (_landedReward.amount == 1 ||
            _landedReward.item_data.reward_type == SpinRewardType.Gold)
        {
            _refAudioSource.PlayOneShot(_sfxOutcomeItemValuable, 1f);
        }
        else
        {
            _refAudioSource.PlayOneShot(_sfxOutcomeItem, 1f);
        }

        _refUiRewardFlyEffect.StartFlyEffect(
            _landedReward.item_data.item_icon,
            new Vector2(0, 200),
            _target,
            _numOfFlyEffects
        );

        android_vibration.Medium();

        DOVirtual.DelayedCall(1f, () =>
        {
            if (_cashSfxIdList.Contains(_landedReward.item_data.reward_type))
            {
                _refAudioSource.PlayOneShot(_sfxCollectCash, 1f);
            }
            else if (_goldSfxIdList.Contains(_landedReward.item_data.reward_type))
            {
                _refAudioSource.PlayOneShot(_sfxCollectGold, 1f);
            }
            else
            {
                _refAudioSource.PlayOneShot(_sfxCollectItem, 1f);
            }
        }).SetLink(gameObject);

        DOVirtual.DelayedCall(1.75f, () =>
        {
            SpinEvents.RaiseRewardPresentationCompleted();
        }).SetLink(gameObject);
    }

    private void HandleBombLanded()
    {
        _refAudioSource.PlayOneShot(_sfxGunshot, 1f);
        android_vibration.Heavy();
    }

    private void HandleSpinButtonAvailabilityChanged(bool _available)
    {
        if (_available)
            EnableSpinButton();
        else
            DisableSpinButton();
    }

    private void SwitchWheelZoneUI(SpinWheelZoneType _zoneType)
    {
        switch (_zoneType)
        {
            case SpinWheelZoneType.RiskZone:
                _refWheelBarrel.GetComponent<Image>().sprite = _wheelSprites.risk_zone_wheel_sprite;
                _refWheelIndicatorImage.sprite = _wheelSprites.risk_zone_indicator_sprite;
                _refWheelTitleTmp.text = _wheelSprites.risk_zone_title_text;
                _refWheelTitleTmp.color = _wheelSprites.risk_zone_title_color;
                _refWheelDescriptionTmp.text = _wheelSprites.risk_zone_description_text;
                _refWheelDescriptionTmp.color = _wheelSprites.risk_zone_description_color;
                break;

            case SpinWheelZoneType.SafeZone:
                _refWheelBarrel.GetComponent<Image>().sprite = _wheelSprites.safe_zone_wheel_sprite;
                _refWheelIndicatorImage.sprite = _wheelSprites.safe_zone_indicator_sprite;
                _refWheelTitleTmp.text = _wheelSprites.safe_zone_title_text;
                _refWheelTitleTmp.color = _wheelSprites.safe_zone_title_color;
                _refWheelDescriptionTmp.text = _wheelSprites.safe_zone_description_text;
                _refWheelDescriptionTmp.color = _wheelSprites.safe_zone_description_color;
                break;

            case SpinWheelZoneType.SuperZone:
                _refWheelBarrel.GetComponent<Image>().sprite = _wheelSprites.super_zone_wheel_sprite;
                _refWheelIndicatorImage.sprite = _wheelSprites.super_zone_indicator_sprite;
                _refWheelTitleTmp.text = _wheelSprites.super_zone_title_text;
                _refWheelTitleTmp.color = _wheelSprites.super_zone_title_color;
                _refWheelDescriptionTmp.text = _wheelSprites.super_zone_description_text;
                _refWheelDescriptionTmp.color = _wheelSprites.super_zone_description_color;
                break;
        }
    }

    private void UpdateLeaveButtonState()
    {
        bool _shouldEnable =
            !_isSpinning &&
            (_currentZoneType == SpinWheelZoneType.SafeZone ||
             _currentZoneType == SpinWheelZoneType.SuperZone);

        if (_refUiRewardsLeaveButton.interactable == _shouldEnable)
            return;

        _refUiRewardsLeaveButton.interactable = _shouldEnable;
        _refUiRewardsLeaveButton.image.DOFade(
            _shouldEnable ? 1f : 0.5f, 0.2f).SetLink(gameObject);
    }

    public void DisableSpinButton()
    {
        _refSpinButton.interactable = false;
        _refSpinButton.image.DOFade(0.5f, 0.2f).SetLink(gameObject);
    }

    public void EnableSpinButton()
    {
        _refSpinButton.interactable = true;
        _refSpinButton.image.DOFade(1f, 0.2f).SetLink(gameObject);
    }
}