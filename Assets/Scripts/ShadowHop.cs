using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Shadow Hop: hop a color-changing ball across islands before the moves run out.
// The playfield, HUD and dialogs are built from the Figma sprite kit (see UiKit).
public class ShadowHop : MonoBehaviour
{
    [SerializeField] private RectTransform canvas;
    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private TMP_FontAsset titleFont;
    [SerializeField] private AudioClip music;
    [SerializeField] private Button menuButtonPrefab;
    [SerializeField] private Button iconButtonPrefab;

    private enum Ink { White, Black, Switch }
    private enum Modal { None, Pause, Result }

    private struct Land
    {
        public Vector2 position;
        public Ink ink;
        public Land(int x, int y, Ink color) { position = new Vector2(x, y); ink = color; }
    }

    private struct Level
    {
        public string name;
        public int budget;
        public Land[] lands;
    }

    private struct Snapshot
    {
        public int current, moves, score;
        public Ink ink;
    }

    private const Ink W = Ink.White, B = Ink.Black, S = Ink.Switch;
    private const float Range = 286f;
    private const string BestKey = "ShadowHop.Best", StarKey = "ShadowHop.Stars";
    private static readonly Vector2 ShadowOffset = new Vector2(0, -42);

    // First island is START, last is FINISH. Every board was checked with a breadth-first search.
    private static readonly Level[] Levels =
    {
        new Level { name = "First crossing", budget = 6, lands = new[] {
            new Land(-580,-60,W), new Land(-350,55,W), new Land(-300,-175,W), new Land(-110,145,S),
            new Land(105,25,B), new Land(320,-115,B), new Land(555,-35,B) } },
        new Level { name = "Double exposure", budget = 7, lands = new[] {
            new Land(-600,110,W), new Land(-390,-55,S), new Land(-390,200,W), new Land(-155,-160,B), new Land(-80,85,B),
            new Land(130,195,S), new Land(335,50,W), new Land(225,-185,B), new Land(575,-70,W) } },
        new Level { name = "Afterimage", budget = 9, lands = new[] {
            new Land(-625,-150,W), new Land(-435,45,W), new Land(-210,185,S), new Land(15,100,B), new Land(-85,-135,S),
            new Land(145,-245,W), new Land(360,-110,S), new Land(365,145,B), new Land(-410,-195,B), new Land(595,60,B) } },
        new Level { name = "Ink and echo", budget = 8, lands = new[] {
            new Land(-600,-73,W), new Land(-41,-138,B), new Land(135,218,B), new Land(-317,-158,B), new Land(331,-56,S),
            new Land(-520,165,S), new Land(-288,73,B), new Land(173,-214,B), new Land(97,24,B), new Land(600,-92,W) } },
        new Level { name = "Last light", budget = 10, lands = new[] {
            new Land(-600,54,W), new Land(-33,165,W), new Land(-367,19,B), new Land(425,90,S), new Land(-198,-172,W),
            new Land(134,-207,S), new Land(430,-205,W), new Land(-419,-162,S), new Land(-431,198,W), new Land(-53,-20,W),
            new Land(207,28,B), new Land(600,-20,W) } },
    };

    private RectTransform ambient, stage, board, paths, modal, ballRt, shadowRt, movesPill, guideRing, rangeRing;
    private Image ballImg, ballIndicator;
    private TMP_Text heading, scoreText, hint, watermark;
    private Image[] pips = new Image[0];
    private IslandShape[] tiles;
    private RectTransform[] islandRts;
    private Tween[] pulses;
    private Land[] lands;
    private int[] minJumps;
    private int level, current, moves, score, entryScore, shownScore, hintPenalty;
    private Ink ink;
    private bool busy, settingsOpen, pauseQueued, jumping;
    private int queued = -1;
    private Modal modalKind;
    private Sequence jump;
    private Tween guideTimer;
    private AudioSource musicSource;
    private readonly Stack<Snapshot> history = new Stack<Snapshot>();

    // ---------------------------------------------------------------- setup

    private void Start()
    {
        DOTween.SetTweensCapacity(1000, 200);
        if (!titleFont) titleFont = font;
        StartMusic();
        BuildAmbient();
        stage = UiKit.Box("Playfield", canvas, Vector2.zero, new Vector2(1560, 900));
        BuildHud();
        minJumps = new int[Levels.Length];
        for (int i = 0; i < Levels.Length; i++) minJumps[i] = Solve(Levels[i].lands, 0, Ink.White, out _);
        Begin(0);
    }

    private void StartMusic()
    {
        AudioListener.volume = Mathf.Clamp01(PlayerPrefs.GetFloat("ShadowHop.Volume", 0.7f));
        if (!music) return;
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.volume = 0.5f;
        musicSource.mute = PlayerPrefs.GetInt("ShadowHop.Music", 1) == 0;
        musicSource.Play();
    }

    private void BuildAmbient()
    {
        var layer = UiKit.Box("Ambient", canvas, Vector2.zero, Vector2.zero);
        layer.anchorMin = Vector2.zero;
        layer.anchorMax = Vector2.one;
        layer.offsetMin = layer.offsetMax = Vector2.zero;
        if (ambient)
        {
            // Rebuilt after the settings close, because the quality level sets the number of dots.
            layer.SetSiblingIndex(ambient.GetSiblingIndex());
            Destroy(ambient.gameObject);
        }
        ambient = layer;
        int count = Mathf.RoundToInt(16 * Fx.Detail);
        for (int i = 0; i < count; i++)
        {
            var start = new Vector2(Random.Range(-900f, 900f), Random.Range(-500f, 500f));
            var mote = UiKit.Picture("Mote", layer, "UI_Effect_Dot", start, Vector2.one * Random.Range(30f, 110f),
                new Color(1f, 1f, 1f, Random.Range(.04f, .1f)));
            mote.rectTransform.DOAnchorPos(start + new Vector2(Random.Range(-70f, 70f), Random.Range(60f, 150f)), Random.Range(5f, 9f))
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(mote.gameObject);
        }
    }

    private void BuildHud()
    {
        watermark = UiKit.Label("", stage, Vector2.zero, 900, 520, new Color(1f, 1f, 1f, 0f), font, TextAlignmentOptions.Center, true);
        watermark.name = "WatermarkText";
        watermark.transform.SetAsFirstSibling();

        var levelPill = UiKit.Picture("LevelPill", stage, "UI_Panel_Pill", new Vector2(-530, 395), new Vector2(480, 96));
        heading = UiKit.Label("", levelPill.rectTransform, new Vector2(0, 4), 450, 32, UiKit.Ivory, font, TextAlignmentOptions.Center, true);
        heading.name = "LevelText";

        movesPill = UiKit.Picture("MovesPill", stage, "UI_Panel_Pill", new Vector2(25, 395), new Vector2(400, 96)).rectTransform;
        ballIndicator = UiKit.Picture("BallColor", movesPill, "UI_Ball_White", Vector2.zero, new Vector2(56, 56));

        var scorePill = UiKit.Picture("ScorePill", stage, "UI_Panel_Pill", new Vector2(570, 395), new Vector2(330, 96));
        scoreText = UiKit.Label("", scorePill.rectTransform, new Vector2(0, 4), 300, 34, UiKit.Mint, font, TextAlignmentOptions.Center, true);
        scoreText.name = "ScoreText";

        hint = UiKit.Label("", stage, new Vector2(0, -336), 1450, 30, UiKit.Ivory, font);
        hint.name = "HintText";

        MakeIcon("Restart", new Vector2(-225, -412), "RESTART  R", () => Begin(level, true));
        MakeIcon("Undo", new Vector2(-75, -412), "UNDO  U", Undo);
        MakeIcon("Hint", new Vector2(75, -412), "HINT  H", Hint);
        MakeIcon("Pause", new Vector2(225, -412), "PAUSE  ESC", Pause);
    }

    private void MakeIcon(string id, Vector2 pos, string caption, UnityEngine.Events.UnityAction action)
    {
        var button = Instantiate(iconButtonPrefab, stage, false);
        button.name = id + "Button";
        ((RectTransform)button.transform).anchoredPosition = pos;
        button.onClick.AddListener(action);
        button.transform.Find("Icon").GetComponent<Image>().sprite = UiKit.Sprite("UI_Icon_" + id);
        button.GetComponentInChildren<TMP_Text>().text = caption;
    }

    private Button MakeButton(string label, string sprite, Transform parent, Vector2 pos, Vector2 size, Color labelColor,
        UnityEngine.Events.UnityAction action)
    {
        var button = Instantiate(menuButtonPrefab, parent, false);
        // "NEXT LEVEL" becomes NextLevelButton.
        button.name = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(label.ToLowerInvariant()).Replace(" ", "") + "Button";
        var rt = (RectTransform)button.transform;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        button.image.sprite = UiKit.Sprite(sprite);
        button.image.pixelsPerUnitMultiplier = Mathf.Max(1f, 480f / size.x);
        button.onClick.AddListener(action);
        var text = button.GetComponentInChildren<TMP_Text>();
        text.text = label;
        text.color = labelColor;
        text.fontSize = size.y * .36f;
        text.rectTransform.anchoredPosition = new Vector2(0, size.y * .04f);
        text.rectTransform.sizeDelta = new Vector2(size.x - 40, size.y * .576f);
        return button;
    }

    // ---------------------------------------------------------------- per frame

    private void Update()
    {
        stage.localScale = Vector3.one * Mathf.Min(canvas.rect.width / 1600f, canvas.rect.height / 1000f);
        var keys = Keyboard.current;
        if (keys == null || settingsOpen) return;
        if (keys.escapeKey.wasPressedThisFrame)
        {
            if (modalKind == Modal.Pause) CloseModal();
            else Pause();
        }
        if (pauseQueued && !busy && !modal)
        {
            pauseQueued = false;
            Pause();
        }
        if (modal || busy) return;
        if (keys.rKey.wasPressedThisFrame) Begin(level, true);
        else if (keys.uKey.wasPressedThisFrame) Undo();
        else if (keys.hKey.wasPressedThisFrame) Hint();
    }

    // ---------------------------------------------------------------- board

    private Vector2 Rest(int i) => lands[i].position + new Vector2(0, 16);

    // keepPenalty: a plain restart keeps the hint cost, so hint + restart is not a free peek.
    private void Begin(int index, bool keepPenalty = false)
    {
        jump?.Kill();
        guideTimer?.Kill();
        CloseModal();
        pauseQueued = false;
        if (board) Destroy(board.gameObject);
        if (index == 0) entryScore = 0;
        else if (index > level) entryScore = score;
        if (!keepPenalty || index != level) hintPenalty = 0;

        score = Mathf.Max(0, entryScore - hintPenalty);
        shownScore = score;
        level = index;
        lands = Levels[level].lands;
        current = 0;
        moves = Levels[level].budget;
        ink = Ink.White;
        busy = true;
        history.Clear();
        jumping = false;
        queued = -1;

        board = UiKit.Box("Islands", stage, new Vector2(0, 10), new Vector2(1500, 650));
        paths = UiKit.Box("ReachablePaths", board, Vector2.zero, new Vector2(1500, 650));
        guideRing = UiKit.Picture("Guide", board, "UI_Effect_Ring", Vector2.zero, Vector2.one * 250, UiKit.Mint).rectTransform;
        guideRing.gameObject.SetActive(false);
        rangeRing = UiKit.Picture("Range", board, "UI_Effect_Ring", Vector2.zero, Vector2.one * Range * 2f, UiKit.Mint).rectTransform;
        rangeRing.SetAsFirstSibling();
        rangeRing.gameObject.SetActive(false);

        tiles = new IslandShape[lands.Length];
        islandRts = new RectTransform[lands.Length];
        pulses = new Tween[lands.Length];
        for (int i = 0; i < lands.Length; i++)
        {
            int target = i;
            Vector2 pos = lands[i].position;
            var size = new Vector2(212 + (i % 3) * 12, 148 + (i % 2) * 20);
            float delay = .12f + i * .05f;

            var shade = UiKit.Box("IslandShadow", board, pos + new Vector2(0, -12), size).gameObject.AddComponent<IslandShape>();
            shade.rotation = i * .83f;
            shade.sides = 8 + i % 4;
            shade.color = new Color32(8, 12, 22, 150);
            shade.rim = shade.color;
            shade.raycastTarget = false;
            Fx.PopIn(shade.rectTransform, delay);

            var rt = UiKit.Box("Island" + (i + 1), board, pos, size);
            var tile = rt.gameObject.AddComponent<IslandShape>();
            tile.rotation = i * .83f;
            tile.sides = 8 + i % 4;
            tile.color = lands[i].ink == Ink.White ? UiKit.Ivory : lands[i].ink == Ink.Black ? new Color32(22, 27, 40, 255) : UiKit.Mint;
            tiles[i] = tile;
            islandRts[i] = rt;
            var button = rt.gameObject.AddComponent<Button>();
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => TryJump(target));
            var hover = rt.gameObject.AddComponent<PointerHover>();
            hover.onEnter = () => Hover(target, true);
            hover.onExit = () => Hover(target, false);
            string mark = i == 0 ? "START" : i == lands.Length - 1 ? "FINISH" : lands[i].ink == Ink.Switch ? "FLIP" : "";
            if (mark.Length > 0)
                UiKit.Label(mark, rt, new Vector2(0, i == 0 ? -40 : -29), 170, 22, lands[i].ink == Ink.Black ? UiKit.Ivory : UiKit.Ink, font,
                    TextAlignmentOptions.Center, true);
            Fx.PopIn(rt, delay);
        }

        shadowRt = UiKit.Picture("BallShadow", board, "UI_Ball_Shadow", Rest(0) + ShadowOffset, new Vector2(150, 60), Color.white).rectTransform;
        ballImg = UiKit.Picture("Ball", board, "UI_Ball_White", Rest(0), new Vector2(76, 76));
        ballRt = ballImg.rectTransform;

        BuildPips();
        heading.text = (level + 1).ToString("00") + "  /  " + Levels[level].name;
        scoreText.text = "SCORE  " + score.ToString("0000");
        UpdatePips(false);
        Refresh();

        // Level intro: big number fades in, islands pop in one after another, then the ball drops onto START.
        watermark.text = (level + 1).ToString("00");
        watermark.rectTransform.localScale = Vector3.one * 1.18f;
        watermark.rectTransform.DOScale(1f, .9f).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(watermark.gameObject);
        DOVirtual.Float(0f, .06f, .8f, v => watermark.color = new Color(1f, 1f, 1f, v)).SetUpdate(true).SetLink(watermark.gameObject);
        Sfx.Play("whoosh");

        float drop = .3f + lands.Length * .05f;
        ballRt.anchoredPosition = Rest(0) + Vector2.up * 650f;
        shadowRt.localScale = Vector3.one * .3f;
        ballRt.DOAnchorPos(Rest(0), .75f).SetDelay(drop).SetEase(Ease.OutBounce).SetUpdate(true).SetLink(ballRt.gameObject)
            .OnComplete(() =>
            {
                Sfx.Play("land");
                Fx.Ripple(board, lands[0].position, UiKit.Ivory);
                busy = false;
                Refresh();
            });
        shadowRt.DOScale(1f, .75f).SetDelay(drop).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(shadowRt.gameObject);
    }

    private void BuildPips()
    {
        foreach (var pip in pips) if (pip) Destroy(pip.gameObject);
        int count = Levels[level].budget;
        float width = 120 + count * 46;
        movesPill.sizeDelta = new Vector2(width, 96);
        ballIndicator.rectTransform.anchoredPosition = new Vector2(-width / 2f + 62, 4);
        pips = new Image[count];
        for (int i = 0; i < count; i++)
            pips[i] = UiKit.Picture("Pip", movesPill, "UI_Ball_White", new Vector2(-width / 2f + 128 + i * 46, 4), Vector2.one * 34);
    }

    private void UpdatePips(bool animate)
    {
        bool low = moves <= 2;
        for (int i = 0; i < pips.Length; i++)
        {
            bool filled = i < moves;
            pips[i].sprite = UiKit.Sprite(filled ? "UI_Ball_White" : "UI_Button_Icon");
            pips[i].color = filled ? (low ? UiKit.Danger : Color.white) : new Color(1f, 1f, 1f, .55f);
        }
        if (!animate) return;
        if (moves < pips.Length)
        {
            pips[moves].rectTransform.DOKill(true);
            pips[moves].rectTransform.DOPunchScale(Vector3.one * .7f, .35f).SetUpdate(true).SetLink(pips[moves].gameObject);
        }
        if (low)
        {
            movesPill.DOKill(true);
            movesPill.DOPunchScale(Vector3.one * .07f, .3f).SetUpdate(true).SetLink(movesPill.gameObject);
        }
    }

    private void SetScore(int value)
    {
        Fx.CountUp(scoreText, shownScore, value, "SCORE  ");
        shownScore = value;
        scoreText.transform.DOKill(true);
        scoreText.transform.DOPunchScale(Vector3.one * .14f, .25f).SetUpdate(true).SetLink(scoreText.gameObject);
    }

    private bool InRange(int from, int to) => Vector2.Distance(lands[from].position, lands[to].position) <= Range;

    private bool Legal(int target) => target != current && InRange(current, target) &&
        (lands[target].ink == ink || lands[target].ink == Ink.Switch);

    private bool HasDestination()
    {
        for (int i = 0; i < lands.Length; i++) if (Legal(i)) return true;
        return false;
    }

    private void Refresh()
    {
        string sprite = ink == Ink.White ? "UI_Ball_White" : "UI_Ball_Black";
        ballImg.sprite = UiKit.Sprite(sprite);
        ballIndicator.sprite = UiKit.Sprite(sprite);
        foreach (Transform child in paths) Destroy(child.gameObject);
        for (int i = 0; i < tiles.Length; i++)
        {
            bool legal = Legal(i);
            pulses[i]?.Kill();
            var tile = tiles[i];
            tile.rim = legal ? UiKit.Mint : UiKit.Muted;
            tile.border = legal ? .13f : .035f;
            tile.SetVerticesDirty();
            if (!legal) continue;
            pulses[i] = DOVirtual.Float(.1f, .17f, .55f, v =>
                {
                    if (!tile) return;
                    tile.border = v;
                    tile.SetVerticesDirty();
                })
                .SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(tile.gameObject);
            for (int step = 1; step <= 5; step++)
            {
                var position = Vector2.Lerp(lands[current].position, lands[i].position, step / 6f);
                UiKit.Picture("Step", paths, "UI_Effect_Dot", position, Vector2.one * 16, new Color(UiKit.Mint.r, UiKit.Mint.g, UiKit.Mint.b, .9f));
            }
        }
        ShowRange();
        hint.color = UiKit.Ivory;
        hint.text = DefaultHint();
        // Warn early instead of failing silently: no route left, or the shortest route needs more moves than remain.
        if (!busy && current != lands.Length - 1)
        {
            int need = Solve(lands, current, ink, out _);
            if (need < 0 || need > moves)
            {
                hint.color = UiKit.Danger;
                hint.text = "Dead end. Press U to undo or R to restart.";
            }
        }
        HideGuide();
        if (level == 0 && !busy && Solve(lands, current, ink, out int step0) > 0) ShowGuide(step0);
    }

    private string DefaultHint()
    {
        if (level == 0 && current == 0) return "Click the glowing island. The ball can only land on its own color.";
        if (level == 0 && lands[current].ink == Ink.Switch) return "FLIP! The ball changed color. Follow the dark islands now.";
        return "Click an outlined island.  FLIP reverses your color.";
    }

    private void Hover(int index, bool enter)
    {
        if (busy || modal) enter = false;
        var rt = islandRts[index];
        if (!rt) return;
        rt.DOKill();
        rt.DOScale(enter ? (Legal(index) ? 1.08f : 1.03f) : 1f, .12f).SetUpdate(true).SetLink(rt.gameObject);
        if (enter && Legal(index)) Sfx.Play("hover", 1.25f);
    }

    // A soft ring around the ball shows how far it can jump.
    private void ShowRange()
    {
        if (!rangeRing) return;
        rangeRing.DOKill();
        var image = rangeRing.GetComponent<Image>();
        image.DOKill();
        if (busy)
        {
            rangeRing.gameObject.SetActive(false);
            return;
        }
        rangeRing.gameObject.SetActive(true);
        rangeRing.anchoredPosition = lands[current].position;
        image.raycastTarget = false;
        image.color = new Color(UiKit.Mint.r, UiKit.Mint.g, UiKit.Mint.b, 0f);
        rangeRing.localScale = Vector3.one * .9f;
        image.DOFade(.4f, .25f).SetUpdate(true).SetLink(rangeRing.gameObject);
        rangeRing.DOScale(1f, .3f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(rangeRing.gameObject);
    }

    private void HideRange()
    {
        if (!rangeRing) return;
        rangeRing.DOKill();
        rangeRing.GetComponent<Image>().DOKill();
        rangeRing.gameObject.SetActive(false);
    }

    private void ShowGuide(int target)
    {
        guideTimer?.Kill();
        guideRing.gameObject.SetActive(true);
        guideRing.SetAsLastSibling();
        guideRing.anchoredPosition = lands[target].position;
        guideRing.DOKill();
        var image = guideRing.GetComponent<Image>();
        image.DOKill();
        image.raycastTarget = false;
        image.color = UiKit.Mint;
        guideRing.localScale = Vector3.one * .8f;
        guideRing.DOScale(1.3f, .75f).SetLoops(-1, LoopType.Restart).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(guideRing.gameObject);
        image.DOFade(0f, .75f).SetLoops(-1, LoopType.Restart).SetUpdate(true).SetLink(guideRing.gameObject);
    }

    private void HideGuide()
    {
        guideTimer?.Kill();
        if (!guideRing) return;
        guideRing.DOKill();
        guideRing.GetComponent<Image>().DOKill();
        guideRing.gameObject.SetActive(false);
    }

    // ---------------------------------------------------------------- moves

    private void TryJump(int target)
    {
        if (modal || target == current) return;
        if (busy)
        {
            // A click during a hop is remembered and played as soon as the ball lands.
            if (jumping) queued = target;
            return;
        }
        if (!Legal(target))
        {
            Reject(target);
            return;
        }

        history.Push(new Snapshot { current = current, moves = moves, score = score, ink = ink });
        HideGuide();
        HideRange();
        jump?.Kill();
        busy = true;
        jumping = true;
        moves--;
        UpdatePips(true);
        var trail = ink == Ink.White ? UiKit.Ivory : UiKit.Mint;
        jump = Fx.Hop(ballRt, shadowRt, Rest(current), Rest(target), ShadowOffset, 85f, .27f,
            () => Sfx.Play("hop", Random.Range(.95f, 1.1f)),
            () => Land_(target), board, trail);
    }

    private void Land_(int target)
    {
        current = target;
        jumping = false;
        Vector2 spot = lands[target].position;
        Sfx.Play("land");
        Fx.Ripple(board, spot, ink == Ink.White ? UiKit.Ivory : UiKit.Mint);
        Fx.Burst(board, spot, ink == Ink.White ? UiKit.Ivory : UiKit.Mint, 7, 95f, 18f);
        if (lands[target].ink == Ink.Switch) FlipBall(spot);
        islandRts[target].DOKill(true);
        islandRts[target].DOPunchScale(Vector3.one * .09f, .26f).SetUpdate(true).SetLink(islandRts[target].gameObject);
        score += 10;
        SetScore(score);
        busy = false;
        Refresh();
        if (target == lands.Length - 1) Win();
        else if (moves == 0 || !HasDestination()) Lose(moves == 0 ? "OUT OF MOVES" : "NO LANDING IN RANGE");

        int next = queued;
        queued = -1;
        // Deferred a moment: the finished hop is still running its landing squash inside this callback.
        if (next >= 0 && !busy && !modal)
            DOVirtual.DelayedCall(.01f, () => TryJump(next)).SetUpdate(true).SetLink(gameObject);
    }

    private void FlipBall(Vector2 spot)
    {
        ink = ink == Ink.White ? Ink.Black : Ink.White;
        ballImg.sprite = UiKit.Sprite(ink == Ink.White ? "UI_Ball_White" : "UI_Ball_Black");
        ballRt.DOLocalRotate(new Vector3(0, 0, 360f), .5f, RotateMode.FastBeyond360).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(ballRt.gameObject);
        Fx.Burst(board, spot + new Vector2(0, 16), UiKit.Mint, 14, 150f, 24f);
        Sfx.Play("flip");
    }

    private void Reject(int target)
    {
        Sfx.Play("error");
        bool inRange = InRange(current, target);
        hint.text = inRange
            ? "Wrong color. Land on a FLIP island to change color."
            : "Too far. Stay inside the mint ring.";
        hint.color = UiKit.Danger;
        DOVirtual.DelayedCall(2.2f, () => { if (hint) hint.color = UiKit.Ivory; }).SetUpdate(true).SetLink(gameObject);
        FloatText(inRange ? "WRONG COLOR" : "TOO FAR", lands[target].position);
        Fx.Shake(islandRts[target], 14f, .3f);
        var tile = tiles[target];
        Color original = tile.color;
        DOVirtual.Float(0f, 1f, .4f, v =>
        {
            if (tile) tile.color = Color.Lerp(UiKit.Danger, original, v);
        }).SetUpdate(true).SetLink(tile.gameObject);
    }

    // Error text right next to the island that was clicked, where the player is already looking.
    private void FloatText(string text, Vector2 at)
    {
        float dir = at.y > 100f ? -1f : 1f;
        Vector2 start = at + new Vector2(0, dir * 95f);
        var label = UiKit.Label(text, board, start, 360, 34, UiKit.Danger, font, TextAlignmentOptions.Center, true);
        var rt = label.rectTransform;
        rt.localScale = Vector3.one * .6f;
        rt.DOScale(1f, .18f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(label.gameObject);
        rt.DOAnchorPosY(start.y + dir * 55f, 1.2f).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(label.gameObject);
        DOVirtual.Float(1f, 0f, .4f, v => { if (label) label.alpha = v; }).SetDelay(.9f).SetUpdate(true)
            .SetLink(label.gameObject).OnComplete(() => { if (label) Destroy(label.gameObject); });
    }

    private void Undo()
    {
        if (busy || modal) return;
        if (history.Count == 0)
        {
            Sfx.Play("error");
            hint.text = "Nothing to undo yet.";
            return;
        }
        var snapshot = history.Pop();
        busy = true;
        HideGuide();
        Sfx.Play("undo");
        jump = Fx.Hop(ballRt, shadowRt, Rest(current), Rest(snapshot.current), ShadowOffset, 55f, .24f, null, () =>
        {
            current = snapshot.current;
            moves = snapshot.moves;
            ink = snapshot.ink;
            score = snapshot.score;
            SetScore(score);
            busy = false;
            UpdatePips(false);
            Refresh();
        });
    }

    private void Hint()
    {
        if (busy || modal) return;
        if (Solve(lands, current, ink, out int step) <= 0)
        {
            Sfx.Play("error");
            hint.text = "No route from here. Try UNDO or RESTART.";
            return;
        }
        ShowGuide(step);
        Sfx.Play("hint");
        hintPenalty += 15;
        score = Mathf.Max(0, score - 15);
        SetScore(score);
        hint.text = "Hint used  (-15 points)";
        if (level != 0) guideTimer = DOVirtual.DelayedCall(3.5f, HideGuide).SetUpdate(true).SetLink(gameObject);
    }

    // ---------------------------------------------------------------- solver (also used for hints and star ratings)

    private static bool Reaches(Land[] set, int from, int to) => Vector2.Distance(set[from].position, set[to].position) <= Range;

    private static int Solve(Land[] set, int start, Ink startInk, out int firstStep)
    {
        int n = set.Length;
        var dist = new int[n, 2];
        var first = new int[n, 2];
        for (int i = 0; i < n; i++) { dist[i, 0] = dist[i, 1] = -1; first[i, 0] = first[i, 1] = -1; }
        var queue = new Queue<(int node, int color)>();
        dist[start, (int)startInk] = 0;
        queue.Enqueue((start, (int)startInk));
        while (queue.Count > 0)
        {
            var (c, k) = queue.Dequeue();
            if (c == n - 1)
            {
                firstStep = first[c, k];
                return dist[c, k];
            }
            for (int t = 0; t < n; t++)
            {
                if (t == c || !Reaches(set, c, t)) continue;
                Ink target = set[t].ink;
                if (target != Ink.Switch && (int)target != k) continue;
                int nk = target == Ink.Switch ? 1 - k : k;
                if (dist[t, nk] >= 0) continue;
                dist[t, nk] = dist[c, k] + 1;
                first[t, nk] = dist[c, k] == 0 ? t : first[c, k];
                queue.Enqueue((t, nk));
            }
        }
        firstStep = -1;
        return -1;
    }

    // ---------------------------------------------------------------- end of a board

    private void Win()
    {
        busy = true;
        HideRange();
        int used = Levels[level].budget - moves;
        int min = minJumps[level];
        int stars = used <= min ? 3 : used <= min + 1 ? 2 : 1;
        score += 100 + moves * 25 + stars * 50;
        SetScore(score);

        int levelScore = score - entryScore;
        bool newBest = levelScore > PlayerPrefs.GetInt(BestKey + level, 0);
        if (newBest) PlayerPrefs.SetInt(BestKey + level, levelScore);
        if (stars > PlayerPrefs.GetInt(StarKey + level, 0)) PlayerPrefs.SetInt(StarKey + level, stars);
        PlayerPrefs.Save();

        Sfx.Play("finish");
        Vector2 finish = lands[lands.Length - 1].position;
        Fx.Burst(board, finish, UiKit.Mint, 20, 230f, 28f);
        Fx.Ripple(board, finish, UiKit.Mint, 260f);
        Fx.Confetti(canvas, 1900f, 620f, -620f);
        ballRt.DOPunchAnchorPos(Vector2.up * 60f, .5f, 3).SetUpdate(true).SetLink(ballRt.gameObject);
        DOVirtual.DelayedCall(1f, () => ShowResult(true, stars, used, newBest, levelScore, "")).SetUpdate(true).SetLink(gameObject);
    }

    private void Lose(string reason)
    {
        busy = true;
        HideRange();
        Sfx.Play("lose");
        Fx.Shake(board, 24f, .5f);
        ballImg.DOFade(.4f, .4f).SetUpdate(true).SetLink(ballImg.gameObject);
        DOVirtual.DelayedCall(.85f, () => ShowResult(false, 0, Levels[level].budget - moves, false, score - entryScore, reason))
            .SetUpdate(true).SetLink(gameObject);
    }

    private void ShowResult(bool won, int stars, int used, bool newBest, int levelScore, string reason)
    {
        bool last = won && level == Levels.Length - 1;
        var panel = OpenModal(Modal.Result, new Vector2(960, 820));
        string title = won ? (last ? "ALL BOARDS CLEARED" : "LEVEL CLEARED") : reason;
        UiKit.Label(title, panel, new Vector2(0, 290), 860, last ? 52 : 62, won ? UiKit.Mint : UiKit.Danger, titleFont, TextAlignmentOptions.Center, true);

        if (won)
        {
            for (int i = 0; i < 3; i++)
            {
                var star = UiKit.Picture("Star", panel, "UI_Icon_StarOff", new Vector2(-150 + i * 150, 160), Vector2.one * 130);
                if (i >= stars) continue;
                int index = i;
                DOVirtual.DelayedCall(.45f + index * .28f, () =>
                {
                    if (!star) return;
                    star.sprite = UiKit.Sprite("UI_Icon_StarOn");
                    star.rectTransform.localScale = Vector3.one * 1.7f;
                    star.rectTransform.DOScale(1f, .4f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(star.gameObject);
                    Fx.Burst(panel, star.rectTransform.anchoredPosition, UiKit.Gold, 10, 110f, 20f);
                    Sfx.Play("star", 1f + index * .12f);
                }).SetUpdate(true).SetLink(star.gameObject);
            }
            UiKit.Label("Score  " + levelScore + "      " + used + " jumps (best possible " + minJumps[level] + ")", panel,
                new Vector2(0, 55), 860, 30, UiKit.Ivory, font);
            int best = PlayerPrefs.GetInt(BestKey + level, levelScore);
            var bestLabel = UiKit.Label(newBest ? "NEW BEST!" : "Best  " + best, panel, new Vector2(0, 8), 860, 28,
                newBest ? UiKit.Gold : UiKit.Muted, font, TextAlignmentOptions.Center, newBest);
            if (newBest)
                bestLabel.transform.DOScale(1.12f, .45f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetUpdate(true).SetLink(bestLabel.gameObject);
        }
        else
        {
            string advice = moves == 0
                ? "You used every move. Try a shorter route."
                : "The ball got stuck. Try another route from the start.";
            UiKit.Label(advice, panel, new Vector2(0, 120), 860, 30, UiKit.Ivory, font);
            UiKit.Label("Score  " + levelScore, panel, new Vector2(0, 60), 860, 30, UiKit.Muted, font);
        }

        MakeButton(won ? (last ? "PLAY AGAIN" : "NEXT LEVEL") : "TRY AGAIN", "UI_Button_Mint", panel, new Vector2(0, -115), new Vector2(440, 125),
            UiKit.Ink, () => Begin(won && !last ? level + 1 : won ? 0 : level));
        if (won)
            MakeButton("REPLAY", "UI_Button_Ivory", panel, new Vector2(-205, -255), new Vector2(380, 108), UiKit.Ink, () => Begin(level));
        MakeButton("MAIN MENU", "UI_Button_Ink", panel, new Vector2(won ? 205 : 0, -255), new Vector2(380, 108), UiKit.Ivory,
            () => SceneFader.Go("MainMenu"));
    }

    // ---------------------------------------------------------------- dialogs

    private RectTransform OpenModal(Modal kind, Vector2 panelSize)
    {
        CloseModal();
        modalKind = kind;
        modal = UiKit.Box("Modal", canvas, Vector2.zero, Vector2.zero);
        modal.anchorMin = Vector2.zero;
        modal.anchorMax = Vector2.one;
        modal.offsetMin = modal.offsetMax = Vector2.zero;
        var dim = modal.gameObject.AddComponent<Image>();
        dim.color = new Color(.04f, .06f, .1f, 0f);
        dim.DOFade(.66f, .2f).SetUpdate(true).SetLink(modal.gameObject);
        var panel = UiKit.Picture("Panel", modal, "UI_Panel_Window", Vector2.zero, panelSize, Color.white, true).rectTransform;
        panel.localScale = Vector3.one * .82f;
        panel.DOScale(1f, .34f).SetEase(Ease.OutBack).SetUpdate(true).SetLink(panel.gameObject);
        Sfx.Play("whoosh");
        return panel;
    }

    private void CloseModal()
    {
        if (modal) Destroy(modal.gameObject);
        modal = null;
        modalKind = Modal.None;
    }

    private void Pause()
    {
        if (modal) return;
        if (busy)
        {
            // Pressed during a hop or the board intro: Update opens the menu as soon as the ball lands.
            pauseQueued = true;
            return;
        }
        var panel = OpenModal(Modal.Pause, new Vector2(760, 820));
        UiKit.Label("PAUSED", panel, new Vector2(0, 270), 640, 70, UiKit.Ivory, titleFont, TextAlignmentOptions.Center, true);
        MakeButton("RESUME", "UI_Button_Mint", panel, new Vector2(0, 100), new Vector2(440, 125), UiKit.Ink, CloseModal);
        MakeButton("SETTINGS", "UI_Button_Ivory", panel, new Vector2(0, -35), new Vector2(440, 125), UiKit.Ink, () =>
        {
            if (!settingsOpen) StartCoroutine(OpenPauseSettings());
        });
        MakeButton("MAIN MENU", "UI_Button_Ink", panel, new Vector2(0, -170), new Vector2(440, 125), UiKit.Ivory, () => SceneFader.Go("MainMenu"));
        UiKit.Label("R restart     U undo     H hint", panel, new Vector2(0, -275), 640, 24, UiKit.Muted, font);
    }

    private IEnumerator OpenPauseSettings()
    {
        settingsOpen = true;
        if (musicSource) musicSource.Pause();
        // The menu scene owns the three controls, their saved preferences and the theme.
        // Hide game input and rendering before enabling the menu's camera and EventSystem.
        var hidden = new List<GameObject>();
        foreach (var root in gameObject.scene.GetRootGameObjects())
        {
            if (root == gameObject || !root.activeSelf) continue;
            root.SetActive(false);
            hidden.Add(root);
        }
        yield return SceneManager.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
        Scene menuScene = SceneManager.GetSceneByName("MainMenu");
        bool done = false;
        foreach (var root in menuScene.GetRootGameObjects())
        {
            MainMenu menu = root.GetComponentInChildren<MainMenu>(true);
            if (!menu) continue;
            menu.OpenFromPause(() => done = true);
            while (!done) yield return null;
            break;
        }
        yield return SceneManager.UnloadSceneAsync(menuScene);
        foreach (var root in hidden) root.SetActive(true);
        BuildAmbient();
        if (musicSource)
        {
            musicSource.mute = PlayerPrefs.GetInt("ShadowHop.Music", 1) == 0;
            musicSource.UnPause();
        }
        settingsOpen = false;
    }
}
