using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Fades the whole screen to ink black, loads a scene, then fades back in.
public static class SceneFader
{
    private static CanvasGroup group;
    private static bool busy;
    private static bool hooked;

    private static void Ensure()
    {
        if (group) return;
        var go = new GameObject("SceneFader", typeof(Canvas), typeof(CanvasGroup));
        Object.DontDestroyOnLoad(go);
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;
        group = go.GetComponent<CanvasGroup>();
        group.alpha = 0f;
        group.blocksRaycasts = false;

        var fill = new GameObject("Fade", typeof(RectTransform), typeof(UnityEngine.UI.Image));
        fill.transform.SetParent(go.transform, false);
        var rt = (RectTransform)fill.transform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        fill.GetComponent<UnityEngine.UI.Image>().color = new Color32(11, 15, 24, 255);

        if (!hooked)
        {
            hooked = true;
            SceneManager.sceneLoaded += (scene, mode) =>
            {
                if (!group || mode != LoadSceneMode.Single || group.alpha <= 0f) return;
                group.DOFade(0f, 0.35f).SetUpdate(true).OnComplete(() =>
                {
                    if (group) group.blocksRaycasts = false;
                    busy = false;
                });
            };
        }
    }

    public static void Go(string sceneName, float fadeOut = 0.3f)
    {
        Ensure();
        if (busy) return;
        busy = true;
        group.blocksRaycasts = true;
        group.DOFade(1f, fadeOut).SetUpdate(true).OnComplete(() =>
        {
            SceneManager.LoadScene(sceneName);
        });
    }
}
