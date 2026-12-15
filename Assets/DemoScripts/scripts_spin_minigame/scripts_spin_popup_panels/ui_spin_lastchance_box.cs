using UnityEngine;
using UnityEngine.UI;

public class ui_spin_lastchance_box : MonoBehaviour
{
    [SerializeField] private spin_minigame_manager ref_spin_minigame_manager;
    [SerializeField] private Button ref_button_lastchance_lose;
    [SerializeField] private Button ref_button_lastchance_goback;


    private void OnValidate()
    {
        if (ref_button_lastchance_lose == null)
            ref_button_lastchance_lose = GameObject.Find("UI_lastchance_button_lose").GetComponent<Button>();
        if (ref_button_lastchance_goback == null)
            ref_button_lastchance_goback = GameObject.Find("UI_lastchance_button_goback").GetComponent<Button>();
    }


    private void OnEnable()
    {
        ref_button_lastchance_lose.onClick.AddListener(OnLoseClicked);
        ref_button_lastchance_goback.onClick.AddListener(OnGoBackClicked);
    }

    private void OnDisable()
    {
        ref_button_lastchance_lose.onClick.RemoveListener(OnLoseClicked);
        ref_button_lastchance_goback.onClick.RemoveListener(OnGoBackClicked);
    }

    private void OnLoseClicked()
    {
        ref_spin_minigame_manager.HandleLastChanceGiveUp();
    }

    private void OnGoBackClicked()
    {
        ref_spin_minigame_manager.HandleLastChanceGoBack();
    }


}
