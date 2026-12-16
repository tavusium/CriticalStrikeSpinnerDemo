using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class Spin_Manager : MonoBehaviour
{

    [Header("Spin Settings")]
    [SerializeField] private float spin_duration = 2.3f;

    [Header("Appearance")]
    [SerializeField] private spin_wheel_zone_appearence wheel_sprites;

    [Header("Audio")]
    [SerializeField] private AudioSource ref_audio_source;

    [SerializeField] private AudioClip sfx_barrel_spin;
    [SerializeField] private AudioClip sfx_revolver_clicks;
    [SerializeField] private AudioClip sfx_gunshot;
    [SerializeField] private AudioClip sfx_collect_cash;
    [SerializeField] private AudioClip sfx_collect_gold;
    [SerializeField] private AudioClip sfx_collect_item;
    [SerializeField] private AudioClip sfx_outcome_item;
    [SerializeField] private AudioClip sfx_outcome_item_valuable;
    [SerializeField] private AudioClip sfx_zone_safe_super;


    [Header("UI References")]
    [SerializeField] private GameObject ref_wheel_collection;
    [SerializeField] private GameObject ref_wheel_barrel;
    [SerializeField] private spin_wheel_barrel ref_wheel_barrel_component;
    [SerializeField] private TMP_Text ref_wheel_title_tmp;
    [SerializeField] private TMP_Text ref_wheel_description_tmp;
    [SerializeField] private Image ref_wheel_indicator_image;
    [SerializeField] private Button ref_spin_button; // offload this to minigame manager
    [SerializeField] private Button ref_ui_rewards_leave_button;

    private ui_reward_fly_effect ref_ui_reward_fly_effect;


    // Lists of item IDs for different sound effects
    // There can be better ways to do this, but for now, this is a simple approach.
    private List<SpinRewardType> cash_sfx_id_list = new List<SpinRewardType>
    { SpinRewardType.Cash, SpinRewardType.PointsArmor, SpinRewardType.PointsKnife, SpinRewardType.PointsPistol, SpinRewardType.PointsRifle,
        SpinRewardType.PointsShotgun, SpinRewardType.PointsSniper, SpinRewardType.PointsSMG, SpinRewardType.PointsVest, SpinRewardType.PointsSubmachine };
    private List<SpinRewardType> gold_sfx_id_list = new List<SpinRewardType>
    { SpinRewardType.Gold, SpinRewardType.GrenadeM26, SpinRewardType.GrenadeM67, SpinRewardType.Molotov, SpinRewardType.Healthshot2Regenerator, SpinRewardType.Healthshot2Neurostim };


    // Wheel states
    private SpinWheelZoneType current_zone_type = SpinWheelZoneType.RiskZone;
    private bool is_spinning = false;
    private int landed_index = 0;




    // Editor-only validation method to get the button references
    private void OnValidate()
    {
        if (ref_spin_button == null)
            ref_spin_button = GameObject.Find("UI_button_spin").GetComponent<Button>();

        if (ref_wheel_collection == null)
            ref_wheel_collection = GameObject.Find("UI_wheel_collection");

        if (ref_wheel_barrel == null)
            ref_wheel_barrel = GameObject.Find("UI_wheel_barrel");

        if (ref_wheel_barrel_component == null)
            ref_wheel_barrel_component = ref_wheel_barrel.GetComponent<spin_wheel_barrel>();

        if (ref_wheel_title_tmp == null)
            ref_wheel_title_tmp = GameObject.Find("UI_wheel_title_value").GetComponent<TMP_Text>();

        if (ref_wheel_description_tmp == null)
            ref_wheel_description_tmp = GameObject.Find("UI_wheel_description_value").GetComponent<TMP_Text>();

        if (ref_wheel_indicator_image == null)
            ref_wheel_indicator_image = GameObject.Find("UI_wheel_indicator").GetComponent<Image>();

        if (ref_ui_rewards_leave_button == null)
            ref_ui_rewards_leave_button = GameObject.Find("UI_rewards_button_leave").GetComponent<Button>();

        if (ref_audio_source == null)
            ref_audio_source = GameObject.Find("audiosource_sfx").GetComponent<AudioSource>();


    }

    private void OnEnable()
    {
        ref_spin_button.onClick.AddListener(SpinWheel);

        SpinEvents.ZoneChanged += HandleZoneChanged;
        SpinEvents.BombLanded += HandleBombLanded;
        SpinEvents.RewardPresentationRequested += HandleRewardPresentationRequested;
        SpinEvents.SpinButtonAvailabilityChanged += HandleSpinButtonAvailabilityChanged;

        ref_ui_reward_fly_effect = GetComponent<ui_reward_fly_effect>();
    }

    private void OnDisable()
    {
        ref_spin_button.onClick.RemoveListener(SpinWheel);

        SpinEvents.ZoneChanged -= HandleZoneChanged;
        SpinEvents.BombLanded -= HandleBombLanded;
        SpinEvents.RewardPresentationRequested -= HandleRewardPresentationRequested;
        SpinEvents.SpinButtonAvailabilityChanged -= HandleSpinButtonAvailabilityChanged;
    }


    private void HandleZoneChanged(
    SpinWheelZoneType zone_type,
    spin_wheel_zone_reward_list rewards,
    bool is_silent)
    {
        current_zone_type = zone_type;

        if (is_silent)
        {
            // Update the wheel's appearance and data based on the zone type
            ref_wheel_barrel_component.ReconstructBarrel(rewards);
            SwitchWheelZoneUI(zone_type);
            UpdateLeaveButtonState();
            return;
        }



        // Update the wheel's appearance and data based on the zone type
        DisableSpinButton();

        ref_audio_source.PlayOneShot(sfx_revolver_clicks, 0.5f);

        if (zone_type == SpinWheelZoneType.SafeZone || zone_type == SpinWheelZoneType.SuperZone)
        {
            ref_audio_source.PlayOneShot(sfx_zone_safe_super, 0.8f);
        }


        ref_wheel_collection.transform.DOLocalRotate(new Vector3(0, 180f, 0), 0.5f, RotateMode.FastBeyond360).SetLink(gameObject)
        .SetRelative()
        .SetEase(Ease.InSine)
        .OnComplete(() =>
        {
            SwitchWheelZoneUI(zone_type);

            // Change slot contents while the wheel is flipped
            // Timing and Animation of this reconstruction can be adjusted for better visual effect.
            // But this version feels enough for now.
            ref_wheel_barrel_component.ReconstructBarrel(rewards);


            ref_wheel_collection.transform.DOLocalRotate(new Vector3(0, 180f, 0), 0.5f, RotateMode.FastBeyond360).SetLink(gameObject)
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
        if (is_spinning) return;
        is_spinning = true;


        // Generate a random number of steps to move forward
        int forward_index = Random.Range(0, 8); // How many steps from the current index to move forward
        landed_index = (forward_index + landed_index) % 8;

        // Spin to the current index plus 3-4 full rotations to cause the wheel to spin multiple times.
        float spin_angle = 45f * forward_index + 1080f; // Each index spans 45 degrees.

        DisableSpinButton();
        UpdateLeaveButtonState();

        // Play the spin sound effect
        ref_audio_source.PlayOneShot(sfx_barrel_spin);

        // Animate the wheel spinning with a shake effect
        ref_wheel_barrel.transform.DOShakeScale(1f, 0.025f, 10, 90, false).SetLink(gameObject);
        ref_wheel_barrel.transform.DORotate(new Vector3(0, 0, spin_angle), spin_duration, RotateMode.FastBeyond360).SetLink(gameObject)
        .SetRelative(true)
        .SetEase(Ease.OutSine)
        .OnComplete(() =>
        {
            is_spinning = false;


            DOVirtual.DelayedCall(0.15f, () =>
            {
                SpinEvents.RaiseSpinLanded(landed_index);
            }).SetLink(gameObject);

        });



    }



    /*
    private void ProcessSpinRoundOutcome(RewardEntry landed_reward)
    {

        if (landed_reward.item_data.reward_type != SpinRewardType.Bomb)
        {
            // Update the round.
            ui_comp_reward_entry entry = ref_spin_minigame_manager.AcquireRewardAtIndex(landed_index); // This will be animated

            // Spawn flying effects based on the landed reward amount.
            int num_of_fly_effects = landed_reward.amount < 10 ? landed_reward.amount : 15;

            if (landed_reward.amount == 1 || landed_reward.item_data.reward_type == SpinRewardType.Gold) // Valuable Outcome
            {
                ref_audio_source.PlayOneShot(sfx_outcome_item_valuable, 1f);
            }
            else
            {
                ref_audio_source.PlayOneShot(sfx_outcome_item, 1f);
            }


            ref_ui_reward_fly_effect.StartFlyEffect(landed_reward.item_data.item_icon,
                                                        new Vector2(0, 200),
                                                            entry.GetComponent<RectTransform>(), num_of_fly_effects);

            android_vibration.Medium();


            DOVirtual.DelayedCall(1f, () =>
            {
                if (cash_sfx_id_list.Contains(landed_reward.item_data.reward_type))
                {
                    ref_audio_source.PlayOneShot(sfx_collect_cash, 1f);
                }
                else if (gold_sfx_id_list.Contains(landed_reward.item_data.reward_type))
                {
                    ref_audio_source.PlayOneShot(sfx_collect_gold, 1f);
                }
                else
                {
                    ref_audio_source.PlayOneShot(sfx_collect_item, 1f);
                }



            }).SetLink(gameObject);

            DOVirtual.DelayedCall(1.75f, () =>
            {
                ref_spin_minigame_manager.IncreaseSpinRound();
                UpdateLeaveButtonState();
                EnableSpinButton();
            }).SetLink(gameObject);



        }
        else
        {
            // Handle bomb outcome
            ref_audio_source.PlayOneShot(sfx_gunshot, 1f);
            android_vibration.Heavy();
            ref_spin_minigame_manager.TriggerLose();
        }
    }

    */


    private void HandleRewardPresentationRequested(
        RewardEntry landed_reward,
        RectTransform target)
    {
        int num_of_fly_effects =
            landed_reward.amount < 10 ? landed_reward.amount : 15;

        if (landed_reward.amount == 1 ||
            landed_reward.item_data.reward_type == SpinRewardType.Gold)
        {
            ref_audio_source.PlayOneShot(sfx_outcome_item_valuable, 1f);
        }
        else
        {
            ref_audio_source.PlayOneShot(sfx_outcome_item, 1f);
        }

        ref_ui_reward_fly_effect.StartFlyEffect(
            landed_reward.item_data.item_icon,
            new Vector2(0, 200),
            target,
            num_of_fly_effects
        );

        android_vibration.Medium();

        DOVirtual.DelayedCall(1f, () =>
        {
            if (cash_sfx_id_list.Contains(landed_reward.item_data.reward_type))
            {
                ref_audio_source.PlayOneShot(sfx_collect_cash, 1f);
            }
            else if (gold_sfx_id_list.Contains(landed_reward.item_data.reward_type))
            {
                ref_audio_source.PlayOneShot(sfx_collect_gold, 1f);
            }
            else
            {
                ref_audio_source.PlayOneShot(sfx_collect_item, 1f);
            }
        }).SetLink(gameObject);

        DOVirtual.DelayedCall(1.75f, () =>
        {
            SpinEvents.RaiseRewardPresentationCompleted();
        }).SetLink(gameObject);
    }

    private void HandleBombLanded()
    {
        ref_audio_source.PlayOneShot(sfx_gunshot, 1f);
        android_vibration.Heavy();
    }

    private void HandleSpinButtonAvailabilityChanged(bool available)
    {
        if (available)
            EnableSpinButton();
        else
            DisableSpinButton();
    }


    private void SwitchWheelZoneUI(SpinWheelZoneType zone_type)
    {
        switch (zone_type)
        {
            case SpinWheelZoneType.RiskZone:
                ref_wheel_barrel.GetComponent<Image>().sprite = wheel_sprites.risk_zone_wheel_sprite;
                ref_wheel_indicator_image.sprite = wheel_sprites.risk_zone_indicator_sprite;
                ref_wheel_title_tmp.text = wheel_sprites.risk_zone_title_text;
                ref_wheel_title_tmp.color = wheel_sprites.risk_zone_title_color;
                ref_wheel_description_tmp.text = wheel_sprites.risk_zone_description_text;
                ref_wheel_description_tmp.color = wheel_sprites.risk_zone_description_color;
                break;
            case SpinWheelZoneType.SafeZone:
                ref_wheel_barrel.GetComponent<Image>().sprite = wheel_sprites.safe_zone_wheel_sprite;
                ref_wheel_indicator_image.sprite = wheel_sprites.safe_zone_indicator_sprite;
                ref_wheel_title_tmp.text = wheel_sprites.safe_zone_title_text;
                ref_wheel_title_tmp.color = wheel_sprites.safe_zone_title_color;
                ref_wheel_description_tmp.text = wheel_sprites.safe_zone_description_text;
                ref_wheel_description_tmp.color = wheel_sprites.safe_zone_description_color;
                break;
            case SpinWheelZoneType.SuperZone:
                ref_wheel_barrel.GetComponent<Image>().sprite = wheel_sprites.super_zone_wheel_sprite;
                ref_wheel_indicator_image.sprite = wheel_sprites.super_zone_indicator_sprite;
                ref_wheel_title_tmp.text = wheel_sprites.super_zone_title_text;
                ref_wheel_title_tmp.color = wheel_sprites.super_zone_title_color;
                ref_wheel_description_tmp.text = wheel_sprites.super_zone_description_text;
                ref_wheel_description_tmp.color = wheel_sprites.super_zone_description_color;
                break;
        }
    }


    private void UpdateLeaveButtonState()
    {
        bool shouldEnable =
            !is_spinning &&
            (current_zone_type == SpinWheelZoneType.SafeZone ||
             current_zone_type == SpinWheelZoneType.SuperZone);

        if (ref_ui_rewards_leave_button.interactable == shouldEnable)
            return;

        ref_ui_rewards_leave_button.interactable = shouldEnable;
        ref_ui_rewards_leave_button.image.DOFade(
            shouldEnable ? 1f : 0.5f, 0.2f).SetLink(gameObject);
    }




    public void DisableSpinButton()
    {
        ref_spin_button.interactable = false;
        ref_spin_button.image.DOFade(0.5f, 0.2f).SetLink(gameObject);
    }

    public void EnableSpinButton()
    {
        ref_spin_button.interactable = true;
        ref_spin_button.image.DOFade(1f, 0.2f).SetLink(gameObject);
    }

}
