using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class UISpinLoseviewBox : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [FormerlySerializedAs("ref_spin_minigame_manager")]
    [SerializeField] private SpinMinigameManager _refSpinMinigameManager;

    [FormerlySerializedAs("ref_button_loseview_giveup")]
    [SerializeField] private Button _refButtonLoseviewGiveup;

    [FormerlySerializedAs("ref_button_loseview_revive_gold")]
    [SerializeField] private Button _refButtonLoseviewReviveGold;

    [FormerlySerializedAs("ref_text_loseview_revive_cost_text")]
    [SerializeField] private TMP_Text _refTextLoseviewReviveCostText;

    [FormerlySerializedAs("ref_loseview_text_box")]
    [SerializeField] private GameObject _refLoseviewTextBox;

    [FormerlySerializedAs("ref_loseview_card")]
    [SerializeField] private GameObject _refLoseviewCard;

    private void OnValidate()
    {
        if (_refButtonLoseviewGiveup == null)
            _refButtonLoseviewGiveup = GameObject.Find("UI_loseview_button_giveup").GetComponent<Button>();

        if (_refButtonLoseviewReviveGold == null)
            _refButtonLoseviewReviveGold = GameObject.Find("UI_loseview_button_revive_gold").GetComponent<Button>();

        if (_refTextLoseviewReviveCostText == null)
            _refTextLoseviewReviveCostText = GameObject.Find("UI_loseview_button_revive_gold_value").GetComponent<TMP_Text>();

        if (_refLoseviewTextBox == null)
            _refLoseviewTextBox = GameObject.Find("UI_loseview_text_box");

        if (_refLoseviewCard == null)
            _refLoseviewCard = GameObject.Find("UI_loseview_center_image_box");
    }

    private void OnEnable()
    {
        _refButtonLoseviewGiveup.onClick.AddListener(OnGiveUpClicked);
        _refButtonLoseviewReviveGold.onClick.AddListener(OnReviveGoldClicked);
        _refTextLoseviewReviveCostText.text = _refSpinMinigameManager
                                                    .CalculateReviveCost().ToString();
    }

    private void OnDisable()
    {
        _refButtonLoseviewGiveup.onClick.RemoveListener(OnGiveUpClicked);
        _refButtonLoseviewReviveGold.onClick.RemoveListener(OnReviveGoldClicked);
    }

    private void AnimateShow()
    {
        GetComponent<Image>().DOFade(1f, 0.25f).SetLink(gameObject)
            .SetEase(Ease.Linear);

        _refLoseviewCard.GetComponent<Image>().DOFade(1f, 0.10f).SetLink(gameObject)
            .SetEase(Ease.Linear);

        _refLoseviewTextBox.transform.SetLocalPositionAndRotation(new Vector3(0, 1600, 0), Quaternion.identity);
        _refLoseviewTextBox.GetComponent<RectTransform>().DOAnchorPos(new Vector3(0, -120f, 0), 0.75f).SetLink(gameObject)
            .SetEase(Ease.OutSine);

        _refLoseviewCard.transform.SetLocalPositionAndRotation(new Vector3(0, -1600f, 0), Quaternion.identity);
        _refLoseviewCard.GetComponent<RectTransform>().DOAnchorPos(new Vector3(0, -30f, 0), 0.15f).SetLink(gameObject)
            .SetEase(Ease.Linear);
    }

    public void AnimateHide()
    {
        GetComponent<Image>().DOFade(0f, 0.35f)
            .SetEase(Ease.Linear);

        _refLoseviewTextBox.GetComponent<RectTransform>().DOAnchorPos(new Vector3(0, 1600, 0), 0.75f).SetLink(gameObject)
            .SetEase(Ease.InSine);

        _refLoseviewCard.GetComponent<Image>().DOFade(0f, 0.10f).SetLink(gameObject)
            .SetEase(Ease.Linear);

        _refLoseviewCard.GetComponent<RectTransform>().DOAnchorPos(new Vector3(0, -1600f, 0), 0.15f).SetLink(gameObject)
            .SetEase(Ease.Linear)
            .OnComplete(() =>
            {
                gameObject.SetActive(false);
                UpdateReviveCostText();
            });
    }

    public void ShowLoseView()
    {
        gameObject.SetActive(true);
        AnimateShow();
        UpdateReviveCostText();
    }

    public void UpdateReviveCostText()
    {
        _refTextLoseviewReviveCostText.text = _refSpinMinigameManager
                                                    .CalculateReviveCost().ToString();
    }

    private void OnGiveUpClicked()
    {
        _refSpinMinigameManager.HandleGiveUp();
    }

    private void OnReviveGoldClicked()
    {
        _refSpinMinigameManager.HandleReviveWithGold();
    }
}