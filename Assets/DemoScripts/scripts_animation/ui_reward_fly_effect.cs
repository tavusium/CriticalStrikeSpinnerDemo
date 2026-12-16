
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UIRewardFlyEffect : MonoBehaviour
{
    [SerializeField] private Image _iconPrefab;
    [SerializeField] private RectTransform _effectLayer;

    private const float _burstDistance = 200f;

    public void StartFlyEffect(Sprite sprite, Vector2 start, RectTransform target, int numIcons = 6)
    {
        // TODO: Fine Tune This

        for (int i = 0; i < numIcons; i++)
        {
            Image icon = Instantiate(_iconPrefab, _effectLayer);
            RectTransform rect = icon.rectTransform;

            icon.sprite = sprite;
            rect.anchoredPosition = start;
            rect.localScale = Vector3.zero;

            Vector2 burst_vector = start + Random.insideUnitCircle * _burstDistance;

            Sequence seq = DOTween.Sequence();

            seq.Append(rect.DOAnchorPos(burst_vector, 0.5f).SetEase(Ease.OutSine).SetLink(gameObject));
            seq.Join(rect.DOScale(1.25f, 0.3f).SetEase(Ease.OutSine).SetLink(gameObject));
            seq.Join(rect.DOAnchorPos(_effectLayer.InverseTransformPoint(target.position), 0.8f).SetEase(Ease.InOutSine).SetDelay(0.3f + i * 0.04f).SetLink(gameObject));

            //seq.AppendInterval(i * 0.04f); // Each icon will have a slight delay before moving to the target

            seq.Join(rect.DOScale(0.4f, 0.5f).SetDelay(0.2f).SetLink(gameObject));
            seq.Join(icon.DOFade(0f, 0.5f).SetDelay(0.2f).SetLink(gameObject));

            seq.OnComplete(() => Destroy(icon.gameObject));
        }
    }
}
