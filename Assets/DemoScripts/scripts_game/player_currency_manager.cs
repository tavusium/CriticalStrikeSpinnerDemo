using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerCurrenyManager : MonoBehaviour
{
    [Header("Player Currency")]
    [SerializeField] private int _playerCurrencyCash = 8000;
    [SerializeField] private int _playerCurrencyGold = 500;

    [Header("UI References")]
    [FormerlySerializedAs("ref_player_cash_text")]
    [SerializeField] private TMP_Text _refPlayerCashText;

    [FormerlySerializedAs("ref_player_golds_text")]
    [SerializeField] private TMP_Text _refPlayerGoldsText;

    [Header("Audio")]
    [FormerlySerializedAs("ref_audio_source")]
    [SerializeField] private AudioSource _refAudioSource;

    [FormerlySerializedAs("sfx_update_cash")]
    [SerializeField] private AudioClip _sfxUpdateCash;

    [FormerlySerializedAs("sfx_update_gold")]
    [SerializeField] private AudioClip _sfxUpdateGold;

    [Header("Player Inventory")]
    public Dictionary<SpinRewardType, int> _playerInventory = new();

    private void OnValidate()
    {
        if (_refPlayerCashText == null)
            _refPlayerCashText = transform.Find("UI_player_currency_cash_value").GetComponent<TMP_Text>();

        if (_refPlayerGoldsText == null)
            _refPlayerGoldsText = transform.Find("UI_player_currency_gold_value").GetComponent<TMP_Text>();

        if (_refAudioSource == null)
            _refAudioSource = GameObject.Find("audiosource_sfx").GetComponent<AudioSource>();
    }

    public void UpdatePlayerCash(int _newCashAmount)
    {
        _refAudioSource.PlayOneShot(_sfxUpdateCash, 1f);

        DOVirtual.Int(_playerCurrencyCash, _newCashAmount, 1f,
        _value => _refPlayerCashText.text = _value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture))
        .SetEase(Ease.InOutSine)
        .SetLink(gameObject);

        _playerCurrencyCash = _newCashAmount;
    }

    public void UpdatePlayerGold(int _newGoldAmount)
    {
        _refAudioSource.PlayOneShot(_sfxUpdateGold, 1f);

        DOVirtual.Int(_playerCurrencyGold, _newGoldAmount, 1f,
        _value => _refPlayerGoldsText.text = _value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture))
        .SetEase(Ease.InOutSine)
        .SetLink(gameObject);

        _playerCurrencyGold = _newGoldAmount;
    }

    public bool CheckPlayerCash(int _amount)
    {
        return _playerCurrencyCash >= _amount;
    }

    public bool CheckPlayerGold(int _amount)
    {
        return _playerCurrencyGold >= _amount;
    }

    public int GetPlayerCash()
    {
        return _playerCurrencyCash;
    }

    public int GetPlayerGold()
    {
        return _playerCurrencyGold;
    }

    public void AddToPlayerInventory(SpinRewardType _itemType, int _amount)
    {
        if (_amount <= 0) return;

        else if (_itemType == SpinRewardType.Cash)
        {
            UpdatePlayerCash(_playerCurrencyCash + _amount);
            return;
        }

        else if (_itemType == SpinRewardType.Gold)
        {
            UpdatePlayerGold(_playerCurrencyGold + _amount);
            return;
        }

        else if (_playerInventory.ContainsKey(_itemType))
        {
            _playerInventory[_itemType] += _amount;
        }

        else
        {
            _playerInventory[_itemType] = _amount;
        }
    }

    // Check and Remove methods can be added here for inventory management if needed in the future.
}