using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private CanvasGroup settingsGroup;
    [SerializeField] private Transform settingsWindow;
    [SerializeField] private Selectable firstControl;
    [SerializeField] private Button settingsButton;
    [SerializeField] private CanvasGroup menuButtons;
    [SerializeField] private float clickDelay = 0.3f;

    private bool transitioning;

    private System.Action returnToPause;

    private void Start()
    {
        // The menu fades in after the splash screen (or after a scene change).
        menuButtons.alpha = 0f;
        menuButtons.DOFade(1f, 0.4f).SetUpdate(true).SetLink(gameObject);
    }

    public void OpenFromPause(System.Action onBack)
    {
        returnToPause = onBack;
        transitioning = true;
        AnimateSettings(true);
    }

    public void Play()
    {
        if (!settingsPanel.activeSelf)
            AfterPunch(() => SceneFader.Go("Game"));
    }

    public void OpenSettings()
    {
        if (settingsPanel.activeSelf) return;
        AfterPunch(() => AnimateSettings(true));
    }

    public void CloseSettings()
    {
        if (settingsPanel.activeSelf)
            AfterPunch(() => AnimateSettings(false));
    }

    private void AnimateSettings(bool open)
    {
        menuButtons.interactable = false;
        settingsGroup.interactable = false;
        EventSystem.current.SetSelectedGameObject(null);
        if (open)
        {
            settingsGroup.alpha = 0f;
            settingsWindow.localScale = Vector3.one * 0.9f;
            settingsPanel.SetActive(true);
        }

        float duration = open ? 0.28f : 0.16f;
        DOTween.Sequence()
            .Append(settingsGroup.DOFade(open ? 1f : 0f, duration))
            .Join(settingsWindow.DOScale(open ? 1f : 0.9f, duration)
                .SetEase(open ? Ease.OutBack : Ease.InQuad))
            .OnComplete(() =>
            {
                settingsPanel.SetActive(open);
                settingsGroup.interactable = open;
                menuButtons.interactable = !open;
                transitioning = false;
                if (open) firstControl.Select();
                else
                {
                    PlayerPrefs.Save();
                    if (returnToPause != null)
                    {
                        var onBack = returnToPause;
                        returnToPause = null;
                        onBack();
                    }
                    else settingsButton.Select();
                }
            })
            .SetUpdate(true)
            .SetLink(gameObject);
    }

    public void Quit()
    {
        if (settingsPanel.activeSelf) return;
        AfterPunch(() =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
    }

    private void AfterPunch(TweenCallback action)
    {
        if (transitioning) return;
        transitioning = true;
        DOVirtual.DelayedCall(clickDelay, action).SetLink(gameObject);
    }
}
