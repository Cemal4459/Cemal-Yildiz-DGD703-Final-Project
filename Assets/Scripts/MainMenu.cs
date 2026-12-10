using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private float clickDelay = 0.3f;

    public void Play()
    {
        AfterPunch(() => SceneManager.LoadScene("Game"));
    }

    public void OpenSettings()
    {
        AfterPunch(() => settingsPanel.SetActive(true));
    }

    public void CloseSettings()
    {
        AfterPunch(() => settingsPanel.SetActive(false));
    }

    public void Quit()
    {
        AfterPunch(() =>
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        });
    }

    // Waits for the button punch to be visible before doing the action.
    private void AfterPunch(TweenCallback action)
    {
        DOVirtual.DelayedCall(clickDelay, action).SetLink(gameObject);
    }
}
