using UnityEngine;
using UnityEngine.EventSystems;

// Tiny helper so code-built widgets can react to the mouse entering and leaving them.
public class PointerHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public System.Action onEnter;
    public System.Action onExit;

    public void OnPointerEnter(PointerEventData eventData) => onEnter?.Invoke();
    public void OnPointerExit(PointerEventData eventData) => onExit?.Invoke();
}
