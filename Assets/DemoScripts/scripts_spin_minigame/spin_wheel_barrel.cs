using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SpinWheelBarrel : MonoBehaviour
{

    private List<Image> _slotImages = new List<Image>();

    private List<TMP_Text> _slotAmountTexts = new List<TMP_Text>();


    private void Awake()
    {
        GetSlotComponents();
    }

    private void GetSlotComponents()
    {
        _slotImages.Clear();

        foreach (Transform _child in transform)
        {

            Image _img = _child.GetComponent<Image>();
            if (_img != null)
            {
                _slotImages.Add(_img);
                TMP_Text _amountText = _child.GetComponentInChildren<TMP_Text>();
                if (_amountText != null)
                {
                    _slotAmountTexts.Add(_amountText);
                }
            }
        }
    }


    public void ReconstructBarrel(spin_wheel_zone_reward_list _rewardList)
    {
        for (int _i = 0; _i < _rewardList.reward_list.Length; _i++)
        {
            RewardEntry _reward = _rewardList.reward_list[_i];
            _slotImages[_i].sprite = _reward.item_data.item_icon;
            _slotAmountTexts[_i].text = _reward.item_data.reward_type == SpinRewardType.Bomb ? "" : "x" + _reward.amount.ToString();
        }

    }
}