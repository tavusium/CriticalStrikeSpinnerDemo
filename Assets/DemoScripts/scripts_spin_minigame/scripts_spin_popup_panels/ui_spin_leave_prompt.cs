using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class UISpinLeavePrompt : MonoBehaviour
{
    [FormerlySerializedAs("ref_spin_minigame_manager")]
    [SerializeField] private SpinMinigameManager _refSpinMinigameManager;

    [FormerlySerializedAs("ref_button_leave_claim")]
    [SerializeField] private Button _refButtonLeaveClaim;

    [FormerlySerializedAs("ref_button_leave_goback")]
    [SerializeField] private Button _refButtonLeaveGoback;

    private void OnValidate()
    {
        if (_refButtonLeaveClaim == null)
            _refButtonLeaveClaim = GameObject.Find("UI_leave_prompt_button_claim").GetComponent<Button>();

        if (_refButtonLeaveGoback == null)
            _refButtonLeaveGoback = GameObject.Find("UI_leave_prompt_button_goback").GetComponent<Button>();
    }

    private void OnEnable()
    {
        _refButtonLeaveClaim.onClick.AddListener(OnClaimClicked);
        _refButtonLeaveGoback.onClick.AddListener(OnGoBackClicked);
    }

    private void OnDisable()
    {
        _refButtonLeaveClaim.onClick.RemoveListener(OnClaimClicked);
        _refButtonLeaveGoback.onClick.RemoveListener(OnGoBackClicked);
    }

    private void OnClaimClicked()
    {
        _refSpinMinigameManager.HandleClaimRewardsAndExit();
    }

    private void OnGoBackClicked()
    {
        _refSpinMinigameManager.HandleLeaveGoBack();
    }
}