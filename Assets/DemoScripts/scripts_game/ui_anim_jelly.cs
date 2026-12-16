using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;

public class UIAnimJelly : MonoBehaviour
{
    [FormerlySerializedAs("rotationSpeed")]
    [SerializeField] private float _rotationSpeed = 20f;

    private void Start()
    {
        transform.DORotate(new Vector3(0, 0, 360), _rotationSpeed, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart)
            .SetLink(gameObject);
    }
}