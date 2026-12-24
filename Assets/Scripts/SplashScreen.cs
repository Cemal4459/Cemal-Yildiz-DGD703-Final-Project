using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SplashScreen : MonoBehaviour
{
    [SerializeField] private Image loadingFill;
    [SerializeField] private Transform loadingBar;
    [SerializeField] private CanvasGroup logo;
    [SerializeField] private CanvasGroup screen;
    [SerializeField] private RectTransform logoBall;
    [SerializeField] private float loadTime = 2f;

    private void Start()
    {
        loadingFill.fillAmount = 0f;
        logo.alpha = 0f;
        logo.transform.localScale = Vector3.one * 0.78f;

        // The logo ball bounces while the bar fills.
        Tween bounce = null;
        if (logoBall)
        {
            float rest = logoBall.anchoredPosition.y;
            bounce = logoBall.DOAnchorPosY(rest + 70f, 0.34f).SetEase(Ease.OutQuad).SetLoops(-1, LoopType.Yoyo)
                .SetLink(gameObject);
        }

        // Runs on game time, which Unity caps per frame, so a slow first frame cannot skip the animation.
        DOTween.Sequence()
            // 1. The logo scales up and fades in while the loading bar fills.
            .Append(logo.DOFade(1f, 0.45f))
            .Join(logo.transform.DOScale(1f, 0.6f).SetEase(Ease.OutBack))
            .Join(loadingFill.DOFillAmount(1f, loadTime).SetEase(Ease.InOutQuad))
            // 2. "Done" reaction: the bar and the ball punch.
            .AppendCallback(() =>
            {
                bounce?.Kill();
                Sfx.Play("finish");
                if (logoBall) logoBall.DOPunchScale(Vector3.one * 0.35f, 0.5f).SetLink(gameObject);
            })
            .Append(loadingBar.DOPunchScale(Vector3.one * 0.12f, 0.4f))
            // 3. The screen fades out and the Main Menu opens by itself.
            .Append(screen.DOFade(0f, 0.45f))
            .AppendCallback(() => SceneManager.LoadScene("MainMenu"))
            .SetLink(gameObject);
    }
}
