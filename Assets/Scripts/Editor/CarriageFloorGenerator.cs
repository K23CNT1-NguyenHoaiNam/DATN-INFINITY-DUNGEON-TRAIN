using System.IO;
using UnityEngine;
using UnityEditor;

namespace InfiniteDungeon.Editor
{
    public static class CarriageFloorGenerator
    {
        private const int WIDTH = 256;
        private const int HEIGHT = 512;

        [MenuItem("Infinite Dungeon/Tạo Texture Sàn Toa Tàu Bao Trọn (Full Floor 256x512)")]
        public static void GenerateAllFullFloors()
        {
            GenerateFloor("tile_floor", Theme.DEFAULT);
            GenerateFloor("tile_floor_jungle", Theme.JUNGLE);
            GenerateFloor("tile_floor_beach", Theme.BEACH);
            GenerateFloor("tile_floor_frozen", Theme.FROZEN);
            GenerateFloor("tile_floor_halloween", Theme.HALLOWEEN);
            GenerateFloor("tile_floor_hell", Theme.HELL);

            AssetDatabase.Refresh();
            Debug.Log("<color=#55FF77><b>[CarriageFloorGenerator]</b> Đã tạo thành công 6 bộ Texture Sàn Toa Tàu Bao Trọn 256x512 cho tất cả Biome!</color>");
        }

        private enum Theme
        {
            DEFAULT,
            JUNGLE,
            BEACH,
            FROZEN,
            HALLOWEEN,
            HELL
        }

        private static void GenerateFloor(string fileName, Theme theme)
        {
            var tex = new Texture2D(WIDTH, HEIGHT, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;

            Color[] pixels = new Color[WIDTH * HEIGHT];

            for (int y = 0; y < HEIGHT; y++)
            {
                float ny = (float)y / HEIGHT;
                for (int x = 0; x < WIDTH; x++)
                {
                    float nx = (float)x / WIDTH;
                    pixels[y * WIDTH + x] = GetPixelColor(nx, ny, x, y, theme);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();

            byte[] pngData = tex.EncodeToPNG();
            Object.DestroyImmediate(tex);

            // Save to Resources/Sprites
            string resPath = $"Assets/Resources/Sprites/{fileName}.png";
            File.WriteAllBytes(resPath, pngData);

            // Save copy to Art/Sprites
            string artPath = $"Assets/Art/Sprites/{fileName}.png";
            if (Directory.Exists("Assets/Art/Sprites"))
            {
                File.WriteAllBytes(artPath, pngData);
            }

            ConfigureTextureImporter(resPath);
            if (File.Exists(artPath)) ConfigureTextureImporter(artPath);
        }

        private static Color GetPixelColor(float nx, float ny, int x, int y, Theme theme)
        {
            // Outer train edge borders (Left: x < 20, Right: x > 235)
            bool isOuterBorder = x < 18 || x > 237;
            bool isRivet = (x == 9 || x == 246) && (y % 32 >= 14 && y % 32 <= 17);

            // Central runner / aisle (x between 80 and 175)
            bool isAisle = x >= 80 && x <= 175;
            bool isAisleBorder = (x >= 76 && x <= 80) || (x >= 175 && x <= 179);

            // Subtle plank lines horizontally every 32 pixels
            bool isPlankLine = (y % 32 == 0);

            switch (theme)
            {
                case Theme.DEFAULT:
                {
                    if (isRivet) return new Color(0.85f, 0.85f, 0.9f);
                    if (isOuterBorder) return new Color(0.18f, 0.19f, 0.22f);
                    if (isAisleBorder) return new Color(0.88f, 0.72f, 0.25f); // Gold carpet trim
                    if (isAisle)
                    {
                        // Royal red carpet with subtle diamond lattice
                        bool lattice = ((x + y) % 24 == 0) || ((x - y + 1000) % 24 == 0);
                        return lattice ? new Color(0.62f, 0.12f, 0.16f) : new Color(0.52f, 0.08f, 0.12f);
                    }
                    if (isPlankLine) return new Color(0.12f, 0.08f, 0.06f);
                    // Polished mahogany wood planks
                    float grain = ((x * 7 + y * 3) % 17) * 0.008f;
                    return new Color(0.28f + grain, 0.16f + grain, 0.11f + grain);
                }

                case Theme.JUNGLE:
                {
                    if (isRivet) return new Color(0.35f, 0.55f, 0.3f);
                    if (isOuterBorder) return new Color(0.12f, 0.22f, 0.12f);
                    if (isAisleBorder) return new Color(0.25f, 0.65f, 0.35f); // Mossy border
                    if (isAisle)
                    {
                        // Overgrown stone pathway
                        bool stoneLine = (x % 32 == 0) || (y % 32 == 0);
                        if (stoneLine) return new Color(0.15f, 0.26f, 0.18f);
                        float moss = ((x * 13 + y * 19) % 23) * 0.01f;
                        return new Color(0.22f + moss, 0.38f + moss * 1.5f, 0.25f + moss);
                    }
                    if (isPlankLine) return new Color(0.1f, 0.18f, 0.1f);
                    // Forest bark planks
                    float bark = ((x * 5 + y * 11) % 19) * 0.009f;
                    return new Color(0.24f + bark, 0.22f + bark, 0.15f + bark);
                }

                case Theme.BEACH:
                {
                    if (isRivet) return new Color(0.95f, 0.85f, 0.6f);
                    if (isOuterBorder) return new Color(0.32f, 0.26f, 0.18f);
                    if (isAisleBorder) return new Color(0.85f, 0.7f, 0.4f); // Golden sand / rope border
                    if (isAisle)
                    {
                        // Sun-bleached wooden deck runner
                        bool seam = (x == 128);
                        if (seam) return new Color(0.55f, 0.45f, 0.32f);
                        float sandGrain = ((x * 11 + y * 7) % 21) * 0.008f;
                        return new Color(0.78f + sandGrain, 0.68f + sandGrain, 0.52f + sandGrain);
                    }
                    if (isPlankLine) return new Color(0.35f, 0.28f, 0.2f);
                    // Weathered ship deck oak
                    float oak = ((x * 3 + y * 13) % 17) * 0.008f;
                    return new Color(0.55f + oak, 0.42f + oak, 0.3f + oak);
                }

                case Theme.FROZEN:
                {
                    if (isRivet) return new Color(0.85f, 0.95f, 1f);
                    if (isOuterBorder) return new Color(0.15f, 0.25f, 0.35f);
                    if (isAisleBorder) return new Color(0.4f, 0.8f, 0.95f); // Ice crystal trim
                    if (isAisle)
                    {
                        // Blue frozen ice lake runner with crystal fractures
                        bool frost = ((x * 17 ^ y * 23) % 37) == 0;
                        if (frost) return new Color(0.8f, 0.95f, 1f);
                        float ice = ((x * 5 + y * 7) % 19) * 0.009f;
                        return new Color(0.2f + ice, 0.45f + ice * 1.2f, 0.7f + ice);
                    }
                    if (isPlankLine) return new Color(0.12f, 0.2f, 0.3f);
                    // Rime-covered dark timber
                    float rime = ((x * 7 + y * 5) % 17) * 0.008f;
                    return new Color(0.2f + rime, 0.28f + rime, 0.38f + rime);
                }

                case Theme.HALLOWEEN:
                {
                    if (isRivet) return new Color(0.95f, 0.55f, 0.15f); // Pumpkin orange rivet
                    if (isOuterBorder) return new Color(0.12f, 0.08f, 0.16f);
                    if (isAisleBorder) return new Color(0.85f, 0.45f, 0.12f); // Orange border
                    if (isAisle)
                    {
                        // Dark purple velvet Gothic carpet with web details
                        bool spiderWeb = ((x * 19 + y * 31) % 43) == 0;
                        if (spiderWeb) return new Color(0.45f, 0.35f, 0.55f);
                        float velvet = ((x * 3 + y * 9) % 19) * 0.008f;
                        return new Color(0.28f + velvet, 0.12f + velvet, 0.35f + velvet);
                    }
                    if (isPlankLine) return new Color(0.08f, 0.06f, 0.1f);
                    // Blackened graveyard stone planks
                    float stone = ((x * 7 + y * 13) % 23) * 0.007f;
                    return new Color(0.16f + stone, 0.14f + stone, 0.18f + stone);
                }

                case Theme.HELL:
                {
                    if (isRivet) return new Color(1f, 0.4f, 0.1f);
                    if (isOuterBorder) return new Color(0.18f, 0.05f, 0.05f);
                    if (isAisleBorder) return new Color(1f, 0.55f, 0.15f); // Molten gold/lava border
                    if (isAisle)
                    {
                        // Magma fissure runner
                        bool fissure = (Mathf.Abs(x - 128 + Mathf.Sin(ny * 18f) * 12f) < 5f);
                        if (fissure) return new Color(1f, 0.75f, 0.2f);
                        bool hotRock = (Mathf.Abs(x - 128 + Mathf.Sin(ny * 18f) * 12f) < 18f);
                        if (hotRock) return new Color(0.7f, 0.2f, 0.1f);
                        return new Color(0.25f, 0.06f, 0.06f);
                    }
                    if (isPlankLine) return new Color(0.12f, 0.03f, 0.03f);
                    // Scorched dark obsidian plates
                    float magma = ((x * 9 + y * 17) % 29) * 0.007f;
                    return new Color(0.2f + magma, 0.08f + magma * 0.5f, 0.08f);
                }
            }

            return Color.gray;
        }

        private static void ConfigureTextureImporter(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.filterMode = FilterMode.Point;
            importer.spritePixelsPerUnit = 32f;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
    }
}
