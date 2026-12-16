using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class UISpinLastchanceBox : MonoBehaviour
{
    [FormerlySerializedAs("ref_spin_minigame_manager")]
    [SerializeField] private SpinMinigameManager _refSpinMinigameManager;

    [FormerlySerializedAs("ref_button_lastchance_lose")]
    [SerializeField] private Button _refButtonLastchanceLose;

    [FormerlySerializedAs("ref_button_lastchance_goback")]
    [SerializeField] private Button _refButtonLastchanceGoback;

    private void OnValidate()
    {
        if (_refButtonLastchanceLose == null)
            _refButtonLastchanceLose = GameObject.Find("UI_lastchance_button_lose").GetComponent<Button>();

        if (_refButtonLastchanceGoback == null)
            _refButtonLastchanceGoback = GameObject.Find("UI_lastchance_button_goback").GetComponent<Button>();
    }

    private void OnEnable()
    {
        _refButtonLastchanceLose.onClick.AddListener(OnLoseClicked);
        _refButtonLastchanceGoback.onClick.AddListener(OnGoBackClicked);
    }

    private void OnDisable()
    {
        _refButtonLastchanceLose.onClick.RemoveListener(OnLoseClicked);
        _refButtonLastchanceGoback.onClick.RemoveListener(OnGoBackClicked);
    }

    private void OnLoseClicked()
    {
        _refSpinMinigameManager.HandleLastChanceGiveUp();
    }

    private void OnGoBackClicked()
    {
        _refSpinMinigameManager.HandleLastChanceGoBack();
    }
}