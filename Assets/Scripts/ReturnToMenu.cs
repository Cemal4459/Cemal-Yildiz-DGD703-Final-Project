using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMenu : MonoBehaviour
{
    [SerializeField] private float clickDelay = 0.3f;

    public void Load()
    {
        DOVirtual.DelayedCall(clickDelay, () => SceneManager.LoadScene("MainMenu"))
            .SetLink(gameObject);
    }
}
