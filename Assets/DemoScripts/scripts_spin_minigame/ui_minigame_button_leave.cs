using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class UIMinigameButtonLeave : MonoBehaviour
{
    [SerializeField, FormerlySerializedAs("ref_spin_minigame_manager")] private SpinMinigameManager _refSpinMinigameManager;

    [SerializeField, FormerlySerializedAs("ref_leave_button")] private Button _refLeaveButton;

    private void OnValidate()
    {
        if (_refLeaveButton == null)
            _refLeaveButton = GetComponent<Button>();


        if (_refSpinMinigameManager == null)
            _refSpinMinigameManager = GameObject.Find("spin_minigame_manager").GetComponent<SpinMinigameManager>();


    }



    private void OnEnable()
    {
        _refLeaveButton.onClick.AddListener(OnClickLeaveButton);
    }

    private void OnDisable()
    {
        _refLeaveButton.onClick.RemoveListener(OnClickLeaveButton);
    }

    private void OnClickLeaveButton()
    {
        _refSpinMinigameManager.HandleLeaveButton();
    }
}