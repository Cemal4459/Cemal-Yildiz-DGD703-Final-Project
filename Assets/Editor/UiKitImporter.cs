using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Slices the Figma sprite atlas (Assets/Art/UI/Resources/UI_Kit.png) into named sprites with 9-slice borders.
public static class UiKitImporter
{
    private const string AtlasPath = "Assets/Art/UI/Resources/UI_Kit.png";
    private const int AtlasHeight = 1200;

    // name, x, y (top-left, as drawn in Figma), width, height, 9-slice border
    private static readonly (string name, int x, int y, int w, int h, int border)[] Sprites =
    {
        ("UI_Button_Ivory", 16, 16, 480, 136, 60), ("UI_Button_Mint", 528, 16, 480, 136, 60),
        ("UI_Button_Ink", 1040, 16, 480, 136, 60), ("UI_Button_Ghost", 1552, 16, 480, 136, 60),
        ("UI_Panel_Window", 16, 184, 800, 560, 120), ("UI_Panel_Pill", 848, 184, 420, 96, 46),
        ("UI_Button_Icon", 1300, 184, 128, 128, 0), ("UI_Button_IconHighlight", 1460, 184, 128, 128, 0),
        ("UI_Slider_Background", 848, 312, 600, 32, 15), ("UI_Slider_Fill", 848, 360, 600, 32, 15),
        ("UI_Slider_Knob", 1480, 312, 72, 72, 0), ("UI_Toggle_Box", 1568, 312, 80, 80, 0),
        ("UI_Toggle_Check", 1664, 312, 80, 80, 0), ("UI_Dropdown_Background", 848, 416, 520, 88, 40),
        ("UI_Icon_Arrow", 1400, 416, 48, 48, 0), ("UI_Icon_StarOn", 1480, 416, 96, 96, 0), ("UI_Icon_StarOff", 1600, 416, 96, 96, 0),
        ("UI_Icon_Pause", 16, 776, 96, 96, 0), ("UI_Icon_Restart", 144, 776, 96, 96, 0),
        ("UI_Icon_Undo", 272, 776, 96, 96, 0), ("UI_Icon_Hint", 400, 776, 96, 96, 0),
        ("UI_Icon_Home", 528, 776, 96, 96, 0), ("UI_Icon_Gear", 656, 776, 96, 96, 0),
        ("UI_Icon_Back", 784, 776, 96, 96, 0), ("UI_Icon_Close", 912, 776, 96, 96, 0),
        ("UI_Ball_White", 16, 912, 160, 160, 0), ("UI_Ball_Black", 208, 912, 160, 160, 0),
        ("UI_Ball_Shadow", 400, 912, 200, 80, 0), ("UI_Effect_Ring", 632, 912, 256, 256, 0), ("UI_Effect_Dot", 920, 912, 64, 64, 0),
    };

    [MenuItem("Shadow Hop/Slice UI Kit")]
    public static void Slice()
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(AtlasPath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Multiple;
        importer.alphaIsTransparency = true;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.maxTextureSize = 2048;
        importer.spritePixelsPerUnit = 100;

        var sheet = new List<SpriteMetaData>();
        foreach (var s in Sprites)
        {
            sheet.Add(new SpriteMetaData
            {
                name = s.name,
                rect = new Rect(s.x, AtlasHeight - s.y - s.h, s.w, s.h),
                alignment = (int)SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f),
                border = new Vector4(s.border, s.border, s.border, s.border),
            });
        }
#pragma warning disable CS0618
        importer.spritesheet = sheet.ToArray();
#pragma warning restore CS0618
        importer.SaveAndReimport();
    }
}
