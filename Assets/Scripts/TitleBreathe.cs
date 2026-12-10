using DG.Tweening;
using UnityEngine;

public class TitleBreathe : MonoBehaviour
{
    [SerializeField] private float scale = 1.07f;
    [SerializeField] private float halfCycle = 1.6f;

    private void Start()
    {
        transform.DOScale(scale, halfCycle)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}
