using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

// Decoration for the main menu: a ball that hops across three islands forever and flips color on the mint one.
public class MenuHero : MonoBehaviour
{
    private static readonly Vector2 ShadowOffset = new Vector2(0, -34);
    private RectTransform ballRt, shadowRt;
    private Image ballImg;
    private bool black;

    private void Start()
    {
        var root = (RectTransform)transform;
        Vector2[] spots = { new Vector2(-290, 0), new Vector2(0, 0), new Vector2(290, 0) };
        Color[] colors = { UiKit.Ivory, UiKit.Mint, new Color32(22, 27, 40, 255) };
        for (int i = 0; i < 3; i++)
        {
            var shade = UiKit.Box("Shade", root, spots[i] + new Vector2(0, -8), new Vector2(170, 112)).gameObject.AddComponent<IslandShape>();
            shade.rotation = i * .83f;
            shade.sides = 9;
            shade.color = new Color32(8, 12, 22, 150);
            shade.rim = shade.color;
            shade.raycastTarget = false;
            var tile = UiKit.Box("Island", root, spots[i], new Vector2(170, 112)).gameObject.AddComponent<IslandShape>();
            tile.rotation = i * .83f;
            tile.sides = 9;
            tile.color = colors[i];
            tile.rim = UiKit.Muted;
            tile.border = .04f;
            tile.raycastTarget = false;
            Fx.PopIn(tile.rectTransform, .2f + i * .12f);
            Fx.PopIn(shade.rectTransform, .2f + i * .12f);
        }
        shadowRt = UiKit.Picture("BallShadow", root, "UI_Ball_Shadow", spots[0] + new Vector2(0, 16) + ShadowOffset, new Vector2(110, 44), Color.white).rectTransform;
        ballImg = UiKit.Picture("Ball", root, "UI_Ball_White", spots[0] + new Vector2(0, 16), new Vector2(62, 62));
        ballRt = ballImg.rectTransform;
        StartCoroutine(Loop(spots));
    }

    private IEnumerator Loop(Vector2[] spots)
    {
        int[] route = { 1, 2, 1, 0 };
        int at = 0;
        yield return new WaitForSecondsRealtime(1.1f);
        while (true)
        {
            foreach (int next in route)
            {
                bool landed = false;
                Fx.Hop(ballRt, shadowRt, spots[at] + new Vector2(0, 16), spots[next] + new Vector2(0, 16), ShadowOffset, 80f, .42f,
                    () => Sfx.Play("hop", .9f, .35f),
                    () =>
                    {
                        landed = true;
                        Sfx.Play("land", 1f, .35f);
                        Fx.Ripple((RectTransform)transform, spots[next], black ? UiKit.Mint : UiKit.Ivory, 120f);
                        if (next == 1)
                        {
                            black = !black;
                            ballImg.sprite = UiKit.Sprite(black ? "UI_Ball_Black" : "UI_Ball_White");
                            Fx.Burst((RectTransform)transform, spots[1] + new Vector2(0, 16), UiKit.Mint, 10, 110f, 18f);
                            Sfx.Play("flip", 1f, .35f);
                        }
                    });
                at = next;
                while (!landed) yield return null;
                yield return new WaitForSecondsRealtime(.7f);
            }
        }
    }
}
