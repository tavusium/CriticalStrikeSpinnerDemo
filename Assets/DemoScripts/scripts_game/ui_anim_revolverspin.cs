
using DG.Tweening;
using UnityEngine;

public class ui_anim_revolverspin : MonoBehaviour
{
    private Tween _rotationTween;

    private void OnEnable()
    {
        AnimateLoop();
    }

    private void OnDisable()
    {
        _rotationTween?.Kill();
        _rotationTween = null;
    }

    private void AnimateLoop()
    {
        _rotationTween?.Kill();

        _rotationTween = transform
            .DORotate(new Vector3(0, 0, 720), 2f, RotateMode.FastBeyond360)
            .SetEase(Ease.OutSine)
            .SetDelay(Random.Range(0.3f, 1.3f))
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                AnimateLoop();
            });
    }
}
