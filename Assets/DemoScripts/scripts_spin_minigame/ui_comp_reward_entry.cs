using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class UICompRewardEntry : MonoBehaviour
{
    [SerializeField, FormerlySerializedAs("icon")] private Image _icon;
    //[SerializeField] private TMP_Text nameText;
    [SerializeField, FormerlySerializedAs("amount_text")] private TMP_Text _amountText;

    private int _amountValue = 0;

    public void Setup(spin_reward_item_data _data, int _amount)
    {
        _icon.sprite = _data.item_icon;
        _amountText.text = "0";

        DOVirtual.Int(0, _amount, 1f,
        _value => _amountText.text = _value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture))
        .SetEase(Ease.InOutSine)
        .SetDelay(1f)
        .SetLink(gameObject);

        _amountValue = _amount;

    }

    public void UpdateAmount(int _newAmount)
    {
        DOVirtual.Int(_amountValue, _newAmount, 1f,
        _value => _amountText.text = _value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture))
        .SetEase(Ease.InOutSine)
        .SetDelay(1f)
        .SetLink(gameObject);

        _amountValue = _newAmount;
    }





}