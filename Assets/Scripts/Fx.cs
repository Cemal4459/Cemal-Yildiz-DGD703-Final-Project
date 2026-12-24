using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Reusable "juice": particle bursts, ripples, confetti, shakes and the squash-and-stretch ball hop.
public static class Fx
{
    // Share of the particles to spawn: Low 1/3, Medium 2/3, High all of them.
    public static float Detail => (QualitySettings.GetQualityLevel() + 1f) / QualitySettings.names.Length;

    private static Image Spawn(RectTransform parent, string sprite, Vector2 pos, Vector2 size, Color color)
    {
        var img = UiKit.Picture("Fx", parent, sprite, pos, size, color);
        return img;
    }

    private static void FadeAndDestroy(Image img, float time)
    {
        var rt = img.rectTransform;
        img.DOFade(0f, time).SetUpdate(true).SetLink(rt.gameObject).OnComplete(() =>
        {
            if (rt) Object.Destroy(rt.gameObject);
        });
    }

    public static void Burst(RectTransform parent, Vector2 pos, Color color, int count = 10, float distance = 120f, float size = 22f)
    {
        count = Mathf.CeilToInt(count * Detail);
        for (int i = 0; i < count; i++)
        {
            float angle = (i + Random.value) / count * Mathf.PI * 2f;
            float travel = distance * Random.Range(.55f, 1.1f);
            float time = Random.Range(.35f, .6f);
            var img = Spawn(parent, "UI_Effect_Dot", pos, Vector2.one * size * Random.Range(.6f, 1.3f), color);
            var rt = img.rectTransform;
            rt.DOAnchorPos(pos + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * travel, time)
                .SetEase(Ease.OutCubic).SetUpdate(true).SetLink(rt.gameObject);
            rt.DOScale(0.2f, time).SetEase(Ease.InQuad).SetUpdate(true).SetLink(rt.gameObject);
            FadeAndDestroy(img, time);
        }
    }

    public static void Ripple(RectTransform parent, Vector2 pos, Color color, float size = 150f)
    {
        var img = Spawn(parent, "UI_Effect_Ring", pos, Vector2.one * size, color);
        var rt = img.rectTransform;
        rt.localScale = Vector3.one * .3f;
        rt.DOScale(1.35f, .55f).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(rt.gameObject);
        FadeAndDestroy(img, .55f);
    }

    public static void Trail(RectTransform parent, Vector2 pos, Color color)
    {
        var img = Spawn(parent, "UI_Effect_Dot", pos, Vector2.one * 30f, color);
        var rt = img.rectTransform;
        rt.DOScale(.2f, .4f).SetUpdate(true).SetLink(rt.gameObject);
        FadeAndDestroy(img, .4f);
    }

    public static void Confetti(RectTransform parent, float width, float top, float bottom, int count = 70)
    {
        count = Mathf.CeilToInt(count * Detail);
        Color[] palette = { UiKit.Mint, UiKit.Ivory, UiKit.Gold, new Color32(120, 170, 255, 255) };
        for (int i = 0; i < count; i++)
        {
            bool star = Random.value < .22f;
            var color = palette[Random.Range(0, palette.Length)];
            float x = Random.Range(-width / 2f, width / 2f);
            var img = star
                ? Spawn(parent, "UI_Icon_StarOn", new Vector2(x, top + Random.Range(0, 200)), Vector2.one * Random.Range(26, 42), color)
                : Spawn(parent, "UI_Effect_Dot", new Vector2(x, top + Random.Range(0, 200)), Vector2.one * Random.Range(14, 28), color);
            var rt = img.rectTransform;
            float time = Random.Range(1.6f, 2.8f);
            float delay = Random.Range(0f, .5f);
            rt.DOAnchorPos(new Vector2(x + Random.Range(-160f, 160f), bottom), time).SetDelay(delay)
                .SetEase(Ease.InQuad).SetUpdate(true).SetLink(rt.gameObject);
            rt.DORotate(new Vector3(0, 0, Random.Range(-540f, 540f)), time, RotateMode.FastBeyond360).SetDelay(delay)
                .SetUpdate(true).SetLink(rt.gameObject);
            img.DOFade(0f, .5f).SetDelay(delay + time - .5f).SetUpdate(true).SetLink(rt.gameObject)
                .OnComplete(() => { if (rt) Object.Destroy(rt.gameObject); });
        }
    }

    public static void Shake(RectTransform target, float strength = 16f, float time = .32f)
    {
        target.DOKill(true);
        target.DOShakeAnchorPos(time, new Vector2(strength, strength * .35f), 28, 90f, false, true)
            .SetUpdate(true).SetLink(target.gameObject);
    }

    public static void PopIn(RectTransform target, float delay = 0f, float time = .38f)
    {
        target.localScale = Vector3.zero;
        target.DOScale(1f, time).SetDelay(delay).SetEase(Ease.OutBack).SetUpdate(true).SetLink(target.gameObject);
    }

    // A ball hop with anticipation squash, mid-air stretch, a shadow that shrinks with height and a landing squash.
    public static Sequence Hop(RectTransform ball, RectTransform shadow, Vector2 from, Vector2 to, Vector2 shadowOffset,
        float height, float duration, System.Action onTakeoff, System.Action onLand,
        RectTransform trailParent = null, Color trailColor = default)
    {
        ball.DOKill();
        ball.localScale = Vector3.one;
        float lastTrail = 0f;
        var seq = DOTween.Sequence().SetUpdate(true).SetLink(ball.gameObject);
        seq.Append(ball.DOScale(new Vector3(1.2f, .76f, 1f), .05f).SetEase(Ease.OutQuad));
        seq.AppendCallback(() => onTakeoff?.Invoke());
        seq.Append(DOVirtual.Float(0f, 1f, duration, t =>
        {
            float lift = Mathf.Sin(t * Mathf.PI);
            Vector2 ground = Vector2.Lerp(from, to, t);
            ball.anchoredPosition = ground + Vector2.up * (lift * height);
            ball.localScale = new Vector3(1f - .14f * lift, 1f + .22f * lift, 1f);
            if (shadow)
            {
                shadow.anchoredPosition = ground + shadowOffset;
                float k = 1f - .45f * lift;
                shadow.localScale = new Vector3(k, k, 1f);
            }
            if (trailParent && t - lastTrail > .08f)
            {
                lastTrail = t;
                Trail(trailParent, ball.anchoredPosition, trailColor);
            }
        }).SetEase(Ease.Linear));
        seq.AppendCallback(() =>
        {
            ball.anchoredPosition = to;
            if (shadow)
            {
                shadow.anchoredPosition = to + shadowOffset;
                shadow.localScale = Vector3.one;
            }
        });
        seq.Append(ball.DOScale(new Vector3(1.28f, .7f, 1f), .04f).SetEase(Ease.OutQuad));
        seq.AppendCallback(() => onLand?.Invoke());
        seq.Append(ball.DOScale(Vector3.one, .32f).SetEase(Ease.OutElastic));
        return seq;
    }

    public static void CountUp(TMPro.TMP_Text text, int from, int to, string prefix, float time = .45f)
    {
        DOVirtual.Float(from, to, time, v => text.text = prefix + Mathf.RoundToInt(v).ToString("0000"))
            .SetUpdate(true).SetLink(text.gameObject);
    }
}
