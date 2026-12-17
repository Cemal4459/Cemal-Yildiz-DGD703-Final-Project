using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Gives every button the same feel: grow on hover, sink on press, punch and click sound on click.
[RequireComponent(typeof(Button))]
public class ButtonPunch : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float strength = 0.15f;
    [SerializeField] private float duration = 0.3f;
    [SerializeField] private float hoverScale = 1.06f;

    private Button button;
    private Vector3 baseScale = Vector3.one;
    private bool hovering;

    private void Awake()
    {
        button = GetComponent<Button>();
        baseScale = transform.localScale;
        button.onClick.AddListener(Punch);
    }

    private void OnDisable()
    {
        transform.DOKill();
        transform.localScale = baseScale;
        hovering = false;
    }

    private void ScaleTo(float factor, float time)
    {
        transform.DOKill();
        transform.DOScale(baseScale * factor, time).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable) return;
        hovering = true;
        ScaleTo(hoverScale, 0.12f);
        Sfx.Play("hover");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovering = false;
        ScaleTo(1f, 0.12f);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (button.interactable) ScaleTo(0.94f, 0.06f);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (button.interactable) ScaleTo(hovering ? hoverScale : 1f, 0.08f);
    }

    private void Punch()
    {
        Sfx.Play("click");
        // Finish any running tween first so fast clicks never leave the button scaled.
        transform.DOKill(true);
        transform.DOPunchScale(Vector3.one * strength, duration)
            .SetUpdate(true)
            .SetLink(gameObject);
    }
}
