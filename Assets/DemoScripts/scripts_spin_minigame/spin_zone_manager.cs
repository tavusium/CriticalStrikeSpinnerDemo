using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.Serialization;


// Two zone indicator boxes on the Top-Right of the minigame screen.
// Safe X and Super X, where X is the next round number that will trigger the respective zone.


public class SpinZoneManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField, FormerlySerializedAs("ref_spin_minigame_manager")] private SpinMinigameManager _refSpinMinigameManager;
    [SerializeField, FormerlySerializedAs("ref_safe_zone_box")] private GameObject _refSafeZoneBox;
    [SerializeField, FormerlySerializedAs("ref_super_zone_box")] private GameObject _refSuperZoneBox;

    [SerializeField, FormerlySerializedAs("ref_safe_zone_value")] private TMP_Text _refSafeZoneValue;
    [SerializeField, FormerlySerializedAs("ref_super_zone_value")] private TMP_Text _refSuperZoneValue;




    public void UpdateZoneBoxes(
        SpinWheelZoneType _zoneType,
        int _currentRound,
        int _safePerRounds,
        int _superPerRounds)
    {
        int _nextSafeRound =
            ((_currentRound - 1) / _safePerRounds + 1) * _safePerRounds;

        int _nextSuperRound =
            ((_currentRound - 1) / _superPerRounds + 1) * _superPerRounds;

        if (_nextSafeRound == _nextSuperRound)
            _nextSafeRound += _safePerRounds;

        DOTween.To(() => int.Parse(_refSafeZoneValue.text),
            _x => _refSafeZoneValue.text = _x.ToString(),
            _nextSafeRound, 3f).SetLink(gameObject);

        DOTween.To(() => int.Parse(_refSuperZoneValue.text),
            _x => _refSuperZoneValue.text = _x.ToString(),
            _nextSuperRound, 3f).SetLink(gameObject);

    }

}