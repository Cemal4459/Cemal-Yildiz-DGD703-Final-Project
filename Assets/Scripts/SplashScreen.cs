using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashScreen : MonoBehaviour
{
    [SerializeField] private Image loadingFill;
    [SerializeField] private Transform loadingBar;
    [SerializeField] private float loadTime = 2f;

    private void Start()
    {
        loadingFill.fillAmount = 0f;

        DOTween.Sequence()
            .Append(loadingFill.DOFillAmount(1f, loadTime).SetEase(Ease.InOutQuad))
            .Append(loadingBar.DOPunchScale(Vector3.one * 0.12f, 0.4f))
            .AppendCallback(() => SceneManager.LoadScene("MainMenu"))
            .SetLink(gameObject);
    }
}
