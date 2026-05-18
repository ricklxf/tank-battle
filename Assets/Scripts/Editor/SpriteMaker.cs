#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public static class SpriteMaker
{
    private const string OutputPath = "Assets/Resources/Sprites";

    [MenuItem("TankBattle/Generate Sprites")]
    public static void GenerateAllSprites()
    {
        Directory.CreateDirectory(OutputPath);

        SaveSprite("PlayerTank", DrawPlayerTank());
        SaveSprite("EnemyTank_Basic", DrawEnemyTank(new Color(0.3f, 0.8f, 0.3f)));
        SaveSprite("EnemyTank_Fast", DrawEnemyTank(new Color(0.8f, 0.8f, 0.2f)));
        SaveSprite("EnemyTank_Power", DrawEnemyTank(new Color(0.8f, 0.3f, 0.3f)));
        SaveSprite("EnemyTank_Armored", DrawEnemyTank(new Color(0.5f, 0.5f, 0.7f)));
        SaveSprite("Bullet", DrawBullet());
        SaveSprite("BrickWall", DrawBrickWall());
        SaveSprite("SteelWall", DrawSteelWall());
        SaveSprite("Base", DrawBase());
        SaveSprite("Explosion", DrawExplosion());
        SaveSprite("Background", DrawBackground());

        AssetDatabase.Refresh();
        Debug.Log("[TankBattle] Sprites generated in " + OutputPath);
    }

    static Texture2D DrawPlayerTank()
    {
        int s = 32;
        var tex = NewTex(s);
        Color body = new Color(0.2f, 0.6f, 1.0f);
        Color dark = new Color(0.1f, 0.3f, 0.6f);
        Color barrel = new Color(0.8f, 0.8f, 0.9f);

        FillRect(tex, 2, 4, 28, 26, body);
        FillRect(tex, 0, 8, 4, 22, dark);
        FillRect(tex, 28, 8, 32, 22, dark);
        FillRect(tex, 6, 6, 26, 26, body);
        FillRect(tex, 10, 10, 22, 22, dark);
        FillRect(tex, 14, 0, 18, 12, barrel);
        tex.Apply();
        return tex;
    }

    static Texture2D DrawEnemyTank(Color color)
    {
        int s = 32;
        var tex = NewTex(s);
        Color dark = new Color(color.r * 0.5f, color.g * 0.5f, color.b * 0.5f);
        Color barrel = new Color(0.7f, 0.7f, 0.7f);

        FillRect(tex, 2, 4, 28, 26, color);
        FillRect(tex, 0, 8, 4, 22, dark);
        FillRect(tex, 28, 8, 32, 22, dark);
        FillRect(tex, 6, 6, 26, 26, color);
        FillRect(tex, 10, 10, 22, 22, dark);
        FillRect(tex, 14, 0, 18, 12, barrel);
        tex.Apply();
        return tex;
    }

    static Texture2D DrawBullet()
    {
        int s = 8;
        var tex = NewTex(s);
        FillRect(tex, 2, 0, 6, 8, Color.yellow);
        FillRect(tex, 3, 0, 5, 8, Color.white);
        tex.Apply();
        return tex;
    }

    static Texture2D DrawBrickWall()
    {
        int s = 32;
        var tex = NewTex(s);
        Color brick = new Color(0.7f, 0.3f, 0.1f);
        Color mortar = new Color(0.5f, 0.2f, 0.05f);

        FillRect(tex, 0, 0, 32, 32, brick);
        for (int y = 0; y < 32; y += 8)
            FillRect(tex, 0, y, 32, y + 1, mortar);
        for (int x = 0; x < 32; x += 16)
            FillRect(tex, x, 0, x + 1, 16, mortar);
        for (int x = 8; x < 32; x += 16)
            FillRect(tex, x, 16, x + 1, 32, mortar);

        tex.Apply();
        return tex;
    }

    static Texture2D DrawSteelWall()
    {
        int s = 32;
        var tex = NewTex(s);
        Color steel = new Color(0.55f, 0.55f, 0.6f);
        Color light = new Color(0.75f, 0.75f, 0.8f);
        Color dark = new Color(0.35f, 0.35f, 0.4f);

        FillRect(tex, 0, 0, 32, 32, steel);
        FillRect(tex, 0, 0, 32, 2, light);
        FillRect(tex, 0, 0, 2, 32, light);
        FillRect(tex, 0, 30, 32, 32, dark);
        FillRect(tex, 30, 0, 32, 32, dark);
        FillRect(tex, 8, 8, 24, 24, dark);
        FillRect(tex, 10, 10, 22, 22, steel);

        tex.Apply();
        return tex;
    }

    static Texture2D DrawBase()
    {
        int s = 32;
        var tex = NewTex(s);
        Color gold = new Color(1f, 0.75f, 0f);
        Color dark = new Color(0.5f, 0.35f, 0f);

        FillRect(tex, 4, 4, 28, 28, gold);
        FillRect(tex, 8, 8, 24, 24, dark);
        FillRect(tex, 12, 12, 20, 20, gold);
        FillRect(tex, 0, 0, 4, 4, gold);
        FillRect(tex, 28, 0, 32, 4, gold);
        FillRect(tex, 0, 28, 4, 32, gold);
        FillRect(tex, 28, 28, 32, 32, gold);

        tex.Apply();
        return tex;
    }

    static Texture2D DrawExplosion()
    {
        int s = 64;
        var tex = NewTex(s);
        Color center = Color.white;
        Color mid = new Color(1f, 0.7f, 0f);
        Color outer = new Color(1f, 0.2f, 0f);
        Color edge = new Color(0.5f, 0.1f, 0f, 0.5f);

        DrawCircle(tex, 32, 32, 30, edge);
        DrawCircle(tex, 32, 32, 24, outer);
        DrawCircle(tex, 32, 32, 16, mid);
        DrawCircle(tex, 32, 32, 8, center);

        tex.Apply();
        return tex;
    }

    static Texture2D DrawBackground()
    {
        int s = 4;
        var tex = NewTex(s);
        FillRect(tex, 0, 0, s, s, new Color(0.08f, 0.08f, 0.08f));
        tex.Apply();
        return tex;
    }

    static Texture2D NewTex(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        var clear = new Color[size * size];
        for (int i = 0; i < clear.Length; i++) clear[i] = Color.clear;
        tex.SetPixels(clear);
        return tex;
    }

    static void FillRect(Texture2D tex, int x0, int y0, int x1, int y1, Color color)
    {
        for (int x = x0; x < x1; x++)
            for (int y = y0; y < y1; y++)
                tex.SetPixel(x, y, color);
    }

    static void DrawCircle(Texture2D tex, int cx, int cy, int r, Color color)
    {
        int size = tex.width;
        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
            {
                float dx = x - cx, dy = y - cy;
                if (dx * dx + dy * dy <= r * r)
                    tex.SetPixel(x, y, color);
            }
    }

    static void SaveSprite(string name, Texture2D tex)
    {
        string path = $"{OutputPath}/{name}.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }
}
#endif
