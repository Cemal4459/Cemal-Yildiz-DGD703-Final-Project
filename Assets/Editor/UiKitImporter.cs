using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

// Slices the Figma sprite atlas (Assets/Resources/UI/UI_Kit.png) into named sprites with 9-slice borders.
public static class UiKitImporter
{
    private const string AtlasPath = "Assets/Resources/UI/UI_Kit.png";
    private const int AtlasHeight = 1200;

    // name, x, y (top-left, as drawn in Figma), width, height, 9-slice border
    private static readonly (string name, int x, int y, int w, int h, int border)[] Sprites =
    {
        ("btn_ivory", 16, 16, 480, 136, 60), ("btn_mint", 528, 16, 480, 136, 60),
        ("btn_ink", 1040, 16, 480, 136, 60), ("btn_ghost", 1552, 16, 480, 136, 60),
        ("panel", 16, 184, 800, 560, 120), ("pill", 848, 184, 420, 96, 46),
        ("iconbtn", 1300, 184, 128, 128, 0), ("iconbtn_hi", 1460, 184, 128, 128, 0),
        ("slider_bg", 848, 312, 600, 32, 15), ("slider_fill", 848, 360, 600, 32, 15),
        ("knob", 1480, 312, 72, 72, 0), ("toggle_box", 1568, 312, 80, 80, 0),
        ("toggle_check", 1664, 312, 80, 80, 0), ("dropdown_bg", 848, 416, 520, 88, 40),
        ("arrow", 1400, 416, 48, 48, 0), ("star_on", 1480, 416, 96, 96, 0), ("star_off", 1600, 416, 96, 96, 0),
        ("icon_pause", 16, 776, 96, 96, 0), ("icon_restart", 144, 776, 96, 96, 0),
        ("icon_undo", 272, 776, 96, 96, 0), ("icon_hint", 400, 776, 96, 96, 0),
        ("icon_home", 528, 776, 96, 96, 0), ("icon_gear", 656, 776, 96, 96, 0),
        ("icon_back", 784, 776, 96, 96, 0), ("icon_close", 912, 776, 96, 96, 0),
        ("ball_white", 16, 912, 160, 160, 0), ("ball_black", 208, 912, 160, 160, 0),
        ("shadow", 400, 912, 200, 80, 0), ("ring", 632, 912, 256, 256, 0), ("dot", 920, 912, 64, 64, 0),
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
        importer.maxTextureSize = 4096;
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
