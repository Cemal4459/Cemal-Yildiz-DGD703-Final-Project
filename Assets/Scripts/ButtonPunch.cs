using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour
{
    [SerializeField] private float strength = 0.15f;
    [SerializeField] private float duration = 0.3f;

    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(Punch);
    }

    private void Punch()
    {
        // Finish any running punch first so fast clicks never leave the button scaled.
        transform.DOKill(true);
        transform.DOPunchScale(Vector3.one * strength, duration)
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}
