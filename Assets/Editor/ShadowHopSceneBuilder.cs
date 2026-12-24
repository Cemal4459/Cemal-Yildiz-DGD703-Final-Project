using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UImage = UnityEngine.UI.Image;

// Applies the Figma UI kit to the Splash, Main Menu and Game scenes so every screen shares one look.
public static class ShadowHopSceneBuilder
{
    private static TMP_FontAsset body, display;

    [MenuItem("Shadow Hop/Apply UI Kit To Scenes")]
    public static void ApplyAll()
    {
        body = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/NunitoSDF.asset");
        display = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Fonts/CinzelDecorativeBoldSDF.asset");
        Menu();
        Splash();
        Game();
        EditorSceneManager.OpenScene("Assets/Scenes/Splash.unity", OpenSceneMode.Single);
    }

    private static Sprite K(string name) => UiKit.Sprite(name);

    private static void Rect(Transform t, Vector2 pos, Vector2 size)
    {
        var rt = (RectTransform)t;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        PrefabUtility.RecordPrefabInstancePropertyModifications(rt);
    }

    private static void Picture(Transform t, string sprite, bool sliced = true, bool filled = false)
    {
        var img = t.GetComponent<UImage>();
        img.sprite = K(sprite);
        img.color = Color.white;
        img.type = filled ? UImage.Type.Filled : sliced ? UImage.Type.Sliced : UImage.Type.Simple;
        if (filled)
        {
            img.fillMethod = UImage.FillMethod.Horizontal;
            img.fillOrigin = 0;
        }
        EditorUtility.SetDirty(img);
        PrefabUtility.RecordPrefabInstancePropertyModifications(img);
    }

    private static void Text(Transform t, string text, float size, Color color, TMP_FontAsset font,
        TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = false)
    {
        var tmp = t.GetComponent<TMP_Text>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.color = color;
        tmp.font = font;
        tmp.alignment = align;
        tmp.fontStyle = bold ? FontStyles.Bold : FontStyles.Normal;
        EditorUtility.SetDirty(tmp);
        PrefabUtility.RecordPrefabInstancePropertyModifications(tmp);
    }

    // The big title fills the width of the screen and shrinks when the window is too narrow for it.
    private static void FitTitle(Transform t, float y)
    {
        var rt = (RectTransform)t;
        rt.anchorMin = new Vector2(.06f, .5f);
        rt.anchorMax = new Vector2(.94f, .5f);
        rt.offsetMin = new Vector2(0, y - 100);
        rt.offsetMax = new Vector2(0, y + 100);
        var tmp = t.GetComponent<TMP_Text>();
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.enableAutoSizing = true;
        tmp.fontSizeMin = 40;
        tmp.fontSizeMax = 150;
    }

    // Covers the whole screen without stretching the picture.
    private static void CoverScreen(Transform background)
    {
        var fitter = background.GetComponent<AspectRatioFitter>();
        if (!fitter) fitter = background.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = 16f / 9f;
    }

    private static void MenuButton(Transform canvas, string name, string sprite, Vector2 pos, Vector2 size, Color label, string text)
    {
        var t = canvas.Find(name);
        Rect(t, pos, size);
        Picture(t, sprite);
        var button = t.GetComponent<Button>();
        button.transition = Selectable.Transition.None;
        var l = t.Find("Label");
        l.gameObject.SetActive(true);
        Rect(l, new Vector2(0, 6), new Vector2(size.x - 40, size.y - 30));
        Text(l, text, size.y > 120 ? 58 : 50, label, body, TextAlignmentOptions.Center, true);
        EditorUtility.SetDirty(button);
    }

    private static void Menu()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity", OpenSceneMode.Single);
        var canvas = GameObject.Find("MainMenuCanvas").transform;
        Picture(canvas.Find("Background"), "UI_Background_Shadow", false);
        canvas.Find("Background").GetComponent<UImage>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Background_Shadow.png");

        var title = canvas.Find("TitleText");
        Rect(title, new Vector2(0, 350), new Vector2(1600, 200));
        Text(title, "SHADOW <color=#76E8C2>HOP</color>", 150, UiKit.Ivory, display);
        FitTitle(title, 350);
        CoverScreen(canvas.Find("Background"));

        if (!canvas.Find("MenuHero"))
        {
            var hero = new GameObject("MenuHero", typeof(RectTransform), typeof(MenuHero));
            hero.transform.SetParent(canvas, false);
            Rect(hero.transform, new Vector2(0, 165), new Vector2(900, 200));
            hero.transform.SetSiblingIndex(2);
        }

        MenuButton(canvas, "PlayButton", "UI_Button_Mint", new Vector2(0, 15), new Vector2(480, 136), UiKit.Ink, "PLAY");
        MenuButton(canvas, "SettingsButton", "UI_Button_Ivory", new Vector2(0, -140), new Vector2(480, 136), UiKit.Ink, "SETTINGS");
        MenuButton(canvas, "QuitButton", "UI_Button_Ink", new Vector2(0, -295), new Vector2(480, 136), UiKit.Ivory, "QUIT");

        // Settings panel
        var panel = canvas.Find("SettingsPanel");
        panel.GetComponent<UImage>().color = new Color(.04f, .06f, .1f, .72f);
        var window = panel.Find("SettingsWindow");
        Rect(window, Vector2.zero, new Vector2(1000, 780));
        Picture(window, "UI_Panel_Window");
        Rect(window.Find("SettingsTitleText"), new Vector2(0, 262), new Vector2(800, 120));
        Text(window.Find("SettingsTitleText"), "SETTINGS", 84, UiKit.Ivory, display);

        var back = window.Find("BackButton");
        Rect(back, new Vector2(0, -250), new Vector2(400, 113));
        Picture(back, "UI_Button_Mint");
        back.GetComponent<UImage>().pixelsPerUnitMultiplier = 1.2f;
        back.GetComponent<Button>().transition = Selectable.Transition.None;
        var backLabel = back.Find("Label");
        backLabel.gameObject.SetActive(true);
        Rect(backLabel, new Vector2(0, 5), new Vector2(360, 80));
        Text(backLabel, "BACK", 50, UiKit.Ink, body, TextAlignmentOptions.Center, true);

        foreach (var (caption, y, label) in new[] { ("VolumeCaption", 120f, "Volume"), ("MusicCaption", 5f, "Music"), ("QualityCaption", -110f, "Quality") })
        {
            Rect(window.Find(caption), new Vector2(-265, y), new Vector2(230, 60));
            Text(window.Find(caption), label, 42, UiKit.Ivory, body, TextAlignmentOptions.MidlineLeft, true);
        }
        Rect(window.Find("VolumeValue"), new Vector2(325, 120), new Vector2(110, 60));
        Text(window.Find("VolumeValue"), "70%", 40, UiKit.Mint, body, TextAlignmentOptions.MidlineRight, true);

        StyleSlider(window.Find("VolumeSlider"), new Vector2(60, 120));
        StyleToggle(window.Find("MusicToggle"), new Vector2(-100, 5));
        StyleDropdown(window.Find("QualityDropdown"), new Vector2(120, -110));

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void StyleSlider(Transform slider, Vector2 pos)
    {
        Rect(slider, pos, new Vector2(400, 72));
        var bg = slider.Find("Background");
        var rt = (RectTransform)bg;
        rt.anchorMin = new Vector2(0, .5f); rt.anchorMax = new Vector2(1, .5f);
        rt.sizeDelta = new Vector2(0, 32); rt.anchoredPosition = Vector2.zero;
        Picture(bg, "UI_Slider_Background");

        var fillArea = (RectTransform)slider.Find("Fill Area");
        fillArea.anchorMin = new Vector2(0, .5f); fillArea.anchorMax = new Vector2(1, .5f);
        fillArea.sizeDelta = new Vector2(0, 32); fillArea.anchoredPosition = Vector2.zero;
        Picture(fillArea.Find("Fill"), "UI_Slider_Fill");

        var handleArea = (RectTransform)slider.Find("Handle Slide Area");
        handleArea.sizeDelta = new Vector2(-72, 0); handleArea.anchoredPosition = Vector2.zero;
        var handle = (RectTransform)handleArea.Find("Handle");
        handle.sizeDelta = new Vector2(72, 0);
        Picture(handle, "UI_Slider_Knob", false);
        var s = slider.GetComponent<Slider>();
        s.transition = Selectable.Transition.None;
        EditorUtility.SetDirty(s);
    }

    private static void StyleToggle(Transform toggle, Vector2 pos)
    {
        Rect(toggle, pos, new Vector2(80, 80));
        var bg = toggle.Find("Background");
        Rect(bg, Vector2.zero, new Vector2(80, 80));
        Picture(bg, "UI_Toggle_Box", false);
        var check = bg.Find("Checkmark");
        Rect(check, Vector2.zero, new Vector2(80, 80));
        Picture(check, "UI_Toggle_Check", false);
        toggle.GetComponent<Toggle>().transition = Selectable.Transition.None;
    }

    private static void StyleDropdown(Transform dropdown, Vector2 pos)
    {
        Rect(dropdown, pos, new Vector2(520, 88));
        Picture(dropdown, "UI_Dropdown_Background");
        dropdown.GetComponent<TMP_Dropdown>().transition = Selectable.Transition.None;
        var label = (RectTransform)dropdown.Find("Label");
        label.anchorMin = Vector2.zero; label.anchorMax = Vector2.one;
        label.offsetMin = new Vector2(32, 8); label.offsetMax = new Vector2(-90, -8);
        Text(label, "High", 40, UiKit.Ivory, body, TextAlignmentOptions.MidlineLeft, true);
        var arrow = dropdown.Find("Arrow");
        Rect(arrow, new Vector2(-48, 0), new Vector2(40, 40));
        Picture(arrow, "UI_Icon_Arrow", false);

        var template = (RectTransform)dropdown.Find("Template");
        template.sizeDelta = new Vector2(0, 280);
        template.anchoredPosition = new Vector2(0, -6);
        Picture(template, "UI_Dropdown_Background");
        var item = (RectTransform)template.Find("Viewport/Content/Item");
        item.sizeDelta = new Vector2(0, 76);
        ((RectTransform)item.parent).sizeDelta = new Vector2(0, 84);
        var itemBg = item.Find("Item Background").GetComponent<UImage>();
        itemBg.sprite = null;
        itemBg.color = Color.white;
        var toggle = item.GetComponent<Toggle>();
        var colors = toggle.colors;
        colors.normalColor = new Color(.11f, .14f, .21f, 0f);
        colors.highlightedColor = new Color(.46f, .91f, .76f, .22f);
        colors.pressedColor = new Color(.46f, .91f, .76f, .4f);
        colors.selectedColor = new Color(.46f, .91f, .76f, .16f);
        colors.fadeDuration = .1f;
        toggle.colors = colors;
        var itemCheck = item.Find("Item Checkmark");
        Rect(itemCheck, new Vector2(34, 0), new Vector2(34, 34));
        Picture(itemCheck, "UI_Toggle_Check", false);
        var itemLabel = (RectTransform)item.Find("Item Label");
        itemLabel.offsetMin = new Vector2(66, 4); itemLabel.offsetMax = new Vector2(-20, -4);
        Text(itemLabel, "Option", 36, UiKit.Ivory, body, TextAlignmentOptions.MidlineLeft, true);
        var scrollbar = template.Find("Scrollbar");
        scrollbar.GetComponent<UImage>().color = new Color(1, 1, 1, .15f);
        scrollbar.Find("Sliding Area/Handle").GetComponent<UImage>().color = UiKit.Muted;
        EditorUtility.SetDirty(dropdown);
    }

    private static void Splash()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Splash.unity", OpenSceneMode.Single);
        var canvas = GameObject.Find("SplashCanvas").transform;
        canvas.Find("Background").GetComponent<UImage>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/UI/UI_Background_Shadow.png");

        var logo = canvas.Find("LogoText");
        Rect(logo, new Vector2(0, 40), new Vector2(1600, 200));
        Text(logo, "SHADOW <color=#76E8C2>HOP</color>", 150, UiKit.Ivory, display);
        FitTitle(logo, 40);
        CoverScreen(canvas.Find("Background"));

        var ball = logo.Find("LogoBall");
        if (!ball)
        {
            var go = new GameObject("LogoBall", typeof(RectTransform), typeof(UImage));
            go.transform.SetParent(logo, false);
            ball = go.transform;
        }
        Rect(ball, new Vector2(0, 205), new Vector2(120, 120));
        var ballImage = ball.GetComponent<UImage>();
        ballImage.sprite = K("UI_Ball_White");
        ballImage.raycastTarget = false;

        Rect(canvas.Find("LoadingText"), new Vector2(0, -125), new Vector2(600, 60));
        Text(canvas.Find("LoadingText"), "Loading...", 40, UiKit.Muted, body, TextAlignmentOptions.Center, true);

        var bar = canvas.Find("LoadingBar");
        Rect(bar, new Vector2(0, -215), new Vector2(760, 44));
        Picture(bar, "UI_Slider_Background");
        var fill = bar.Find("LoadingFill");
        Rect(fill, Vector2.zero, new Vector2(752, 36));
        Picture(fill, "UI_Slider_Fill", false, true);
        fill.GetComponent<UImage>().fillAmount = 0f;

        var splash = Object.FindFirstObjectByType<SplashScreen>();
        var so = new SerializedObject(splash);
        so.FindProperty("logoBall").objectReferenceValue = ball;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    private static void Game()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Scenes/Game.unity", OpenSceneMode.Single);
        var game = Object.FindFirstObjectByType<ShadowHop>();
        var so = new SerializedObject(game);
        so.FindProperty("font").objectReferenceValue = body;
        so.FindProperty("titleFont").objectReferenceValue = display;
        CoverScreen(GameObject.Find("GameCanvas").transform.Find("Background"));
        so.FindProperty("music").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/ShadowTheme.wav");
        so.ApplyModifiedProperties();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }
}
