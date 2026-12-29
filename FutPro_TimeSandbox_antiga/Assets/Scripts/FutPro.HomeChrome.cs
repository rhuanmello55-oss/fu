using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FutPro
{
    public static class HomeChrome
    {
        static Sprite goldFrame;
        static Sprite blueFrame;
        static Sprite pill;
        static Sprite circle;
        static Sprite fade;
        static TMP_FontAsset titleFont;
        static TMP_FontAsset bodyFont;
        static Font titleSource;
        static Font bodySource;
        static bool fontsReady;

        public static readonly Color Navy = new Color(0.015f, 0.045f, 0.1f, 0.94f);
        public static readonly Color NavyDeep = new Color(0.01f, 0.03f, 0.07f, 0.96f);
        public static readonly Color Gold = new Color(0.93f, 0.78f, 0.38f, 1f);
        public static readonly Color GoldHot = new Color(1f, 0.9f, 0.55f, 1f);
        public static readonly Color Ice = new Color(0.72f, 0.86f, 1f, 1f);
        public static readonly Color Mute = new Color(0.72f, 0.8f, 0.9f, 0.92f);

        public static Sprite GoldFrame() => goldFrame != null ? goldFrame : goldFrame = FrameSprite(true);
        public static Sprite BlueFrame() => blueFrame != null ? blueFrame : blueFrame = FrameSprite(false);
        public static Sprite Pill() => pill != null ? pill : pill = PillSprite();
        public static Sprite Circle() => circle != null ? circle : circle = CircleSprite();
        public static Sprite Fade() => fade != null ? fade : fade = FadeSprite();

        public static Font TitleSource()
        {
            EnsureFonts();
            return titleSource;
        }

        public static Font BodySource()
        {
            EnsureFonts();
            return bodySource;
        }

        public static TMP_FontAsset TitleFont()
        {
            EnsureFonts();
            return titleFont;
        }

        public static TMP_FontAsset BodyFont()
        {
            EnsureFonts();
            return bodyFont;
        }

        static void EnsureFonts()
        {
            if (fontsReady) return;
            fontsReady = true;
            titleSource = Resources.Load<Font>("Fonts/BarlowCondensed-SemiBold")
                ?? Resources.Load<Font>("Fonts/BebasNeue-Regular")
                ?? Resources.Load<Font>("Fonts/Oswald-Bold");
            bodySource = Resources.Load<Font>("Fonts/BarlowCondensed-SemiBold") ?? titleSource;
            titleFont = MakeTmp(titleSource);
            bodyFont = MakeTmp(bodySource) ?? titleFont;
        }

        static TMP_FontAsset MakeTmp(Font font)
        {
            if (font == null) return null;
            try { return TMP_FontAsset.CreateFontAsset(font); }
            catch { return null; }
        }

        static Sprite FrameSprite(bool gold)
        {
            const int size = 128;
            const int border = 18;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var edge = Mathf.Min(Mathf.Min(x, y), Mathf.Min(size - 1 - x, size - 1 - y));
                Color color;
                if (edge < 2) color = gold ? new Color(0.45f, 0.3f, 0.08f, 1f) : new Color(0.08f, 0.22f, 0.42f, 1f);
                else if (edge < 7)
                {
                    var shine = 0.55f + 0.45f * Mathf.Sin((x + y) * 0.18f);
                    color = gold
                        ? Color.Lerp(new Color(0.72f, 0.52f, 0.16f), new Color(1f, 0.9f, 0.52f), shine)
                        : Color.Lerp(new Color(0.18f, 0.42f, 0.78f), new Color(0.55f, 0.82f, 1f), shine);
                }
                else if (edge < 10) color = gold ? new Color(0.28f, 0.18f, 0.05f, 1f) : new Color(0.04f, 0.1f, 0.2f, 1f);
                else if (edge < 13) color = gold ? new Color(0.86f, 0.7f, 0.28f, 0.95f) : new Color(0.32f, 0.62f, 0.95f, 0.9f);
                else color = new Color(0.02f, 0.05f, 0.1f, 0.15f);
                texture.SetPixel(x, y, color);
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(border, border, border, border));
        }

        static Sprite PillSprite()
        {
            const int width = 96;
            const int height = 48;
            const int radius = 22;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            for (var y = 0; y < height; y++)
            for (var x = 0; x < width; x++)
            {
                var dx = x < radius ? radius - x : x >= width - radius ? x - (width - radius - 1) : 0;
                var dy = y < radius ? radius - y : y >= height - radius ? y - (height - radius - 1) : 0;
                var inside = dx == 0 || dy == 0 || dx * dx + dy * dy <= radius * radius;
                texture.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        }

        static Sprite CircleSprite()
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var mid = (size - 1) * 0.5f;
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var d = Vector2.Distance(new Vector2(x, y), new Vector2(mid, mid));
                var alpha = Mathf.Clamp01(mid - d);
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        static Sprite FadeSprite()
        {
            const int height = 64;
            var texture = new Texture2D(4, height, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            for (var y = 0; y < height; y++)
            {
                var t = y / (float)(height - 1);
                var alpha = Mathf.SmoothStep(0.92f, 0f, t);
                for (var x = 0; x < 4; x++) texture.SetPixel(x, y, new Color(0.01f, 0.03f, 0.07f, alpha));
            }
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, 4f, height), new Vector2(0.5f, 0.5f), 100f);
        }

        public static Sprite Icon(string kind)
        {
            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
                texture.SetPixel(x, y, Color.clear);

            var gold = GoldHot;
            if (kind == "inicio" || kind == "jogar") DrawBall(texture, gold);
            else if (kind == "mercado") DrawGavel(texture, gold);
            else if (kind == "atividades" || kind == "eventos") DrawStar(texture, gold);
            else if (kind == "treino" || kind == "elenco") DrawHouse(texture, gold);
            else if (kind == "loja") DrawBag(texture, gold);
            else if (kind == "ajustes") DrawGear(texture, gold);
            else if (kind == "clube") DrawShield(texture, gold);
            else if (kind == "divisoes" || kind == "trofeus") DrawTrophy(texture, gold);
            else if (kind == "inbox") DrawInbox(texture, gold);
            else if (kind == "energia") DrawBolt(texture, new Color(1f, 0.86f, 0.28f));
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f);
        }

        static void Plot(Texture2D texture, int x, int y, Color color)
        {
            if (x < 0 || y < 0 || x >= texture.width || y >= texture.height) return;
            texture.SetPixel(x, y, color);
        }

        static void FillRect(Texture2D texture, int x0, int y0, int x1, int y1, Color color)
        {
            for (var y = y0; y <= y1; y++)
            for (var x = x0; x <= x1; x++)
                Plot(texture, x, y, color);
        }

        static void DrawHouse(Texture2D texture, Color color)
        {
            for (var y = 28; y <= 46; y++)
            {
                var half = y - 28;
                for (var x = 32 - half; x <= 32 + half; x++) Plot(texture, x, y, color);
            }
            FillRect(texture, 20, 14, 44, 30, color);
            FillRect(texture, 28, 14, 36, 24, new Color(0.05f, 0.1f, 0.18f, 1f));
        }

        static void DrawGavel(Texture2D texture, Color color)
        {
            FillRect(texture, 18, 38, 40, 48, color);
            FillRect(texture, 36, 34, 46, 44, color);
            for (var i = 0; i < 22; i++) FillRect(texture, 28 + i / 2, 16 + i, 32 + i / 2, 18 + i, color);
        }

        static void DrawStar(Texture2D texture, Color color)
        {
            var cx = 32f;
            var cy = 32f;
            for (var y = 8; y < 56; y++)
            for (var x = 8; x < 56; x++)
            {
                var dx = x - cx;
                var dy = y - cy;
                var angle = Mathf.Atan2(dy, dx);
                var radius = Mathf.Sqrt(dx * dx + dy * dy);
                var spike = 10f + 12f * Mathf.Abs(Mathf.Cos(angle * 2.5f));
                if (radius <= spike) Plot(texture, x, y, color);
            }
        }

        static void DrawBall(Texture2D texture, Color color)
        {
            var mid = 32f;
            for (var y = 10; y < 54; y++)
            for (var x = 10; x < 54; x++)
            {
                var d = Vector2.Distance(new Vector2(x, y), new Vector2(mid, mid));
                if (d <= 20f && d >= 16.5f) Plot(texture, x, y, color);
                if (d < 16.5f && (Mathf.Abs(x - 32) < 2 || Mathf.Abs(y - 32) < 2 || Mathf.Abs(x - y) < 2 || Mathf.Abs(x + y - 64) < 2))
                    Plot(texture, x, y, color);
            }
        }

        static void DrawBag(Texture2D texture, Color color)
        {
            FillRect(texture, 18, 14, 46, 40, color);
            for (var y = 40; y <= 50; y++)
            for (var x = 24; x <= 40; x++)
            {
                var dx = x - 32;
                var dy = y - 40;
                if (dx * dx + dy * dy <= 64 && dx * dx + dy * dy >= 36) Plot(texture, x, y, color);
            }
            FillRect(texture, 28, 24, 36, 30, new Color(0.05f, 0.1f, 0.18f, 1f));
        }

        static void DrawGear(Texture2D texture, Color color)
        {
            var mid = 32f;
            for (var y = 8; y < 56; y++)
            for (var x = 8; x < 56; x++)
            {
                var dx = x - mid;
                var dy = y - mid;
                var d = Mathf.Sqrt(dx * dx + dy * dy);
                var angle = Mathf.Atan2(dy, dx);
                var tooth = Mathf.Abs(Mathf.Cos(angle * 4f)) > 0.72f;
                if (d < 10f && d > 5f) Plot(texture, x, y, color);
                if (d <= 18f && d >= 12f) Plot(texture, x, y, color);
                if (tooth && d <= 24f && d >= 16f) Plot(texture, x, y, color);
            }
        }

        static void DrawShield(Texture2D texture, Color color)
        {
            for (var y = 12; y <= 50; y++)
            for (var x = 16; x <= 48; x++)
            {
                var nx = (x - 32) / 16f;
                var ny = (y - 28) / 22f;
                var inside = y < 34 ? Mathf.Abs(nx) < 0.95f : Mathf.Abs(nx) < 0.95f - (y - 34) * 0.05f;
                if (inside && ny > -1f) Plot(texture, x, y, color);
            }
        }

        static void DrawTrophy(Texture2D texture, Color color)
        {
            FillRect(texture, 22, 28, 42, 46, color);
            FillRect(texture, 28, 18, 36, 28, color);
            FillRect(texture, 24, 14, 40, 20, color);
            FillRect(texture, 16, 32, 22, 42, color);
            FillRect(texture, 42, 32, 48, 42, color);
        }

        static void DrawBolt(Texture2D texture, Color color)
        {
            FillRect(texture, 30, 34, 42, 52, color);
            FillRect(texture, 22, 28, 40, 36, color);
            FillRect(texture, 22, 12, 34, 30, color);
        }

        static void DrawInbox(Texture2D texture, Color color)
        {
            FillRect(texture, 14, 18, 50, 42, color);
            FillRect(texture, 18, 22, 46, 38, new Color(0.05f, 0.05f, 0.05f, 1f));
            for (var i = 0; i < 16; i++)
            {
                Plot(texture, 18 + i, 38 - i / 2, color);
                Plot(texture, 46 - i, 38 - i / 2, color);
            }
        }
    }

    public class HomeIntro : MonoBehaviour
    {
        public float delay;
        CanvasGroup group;
        RectTransform rect;
        Vector2 target;
        float t;

        void Awake()
        {
            group = gameObject.GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>();
            rect = transform as RectTransform;
            target = rect != null ? rect.anchoredPosition : Vector2.zero;
            group.alpha = 0f;
            if (rect != null) rect.anchoredPosition = target + new Vector2(0f, -18f);
        }

        void Update()
        {
            t += Time.unscaledDeltaTime;
            var u = Mathf.Clamp01((t - delay) / 0.28f);
            u = 1f - (1f - u) * (1f - u);
            if (group != null) group.alpha = u;
            if (rect != null) rect.anchoredPosition = Vector2.Lerp(target + new Vector2(0f, -18f), target, u);
        }
    }

    public class HomeShine : MonoBehaviour
    {
        RectTransform rect;
        float t;

        void Awake() => rect = transform as RectTransform;

        void Update()
        {
            if (rect == null) return;
            t += Time.unscaledDeltaTime * 0.35f;
            var x = Mathf.Repeat(t, 1.6f) - 0.3f;
            rect.anchorMin = new Vector2(x, 0f);
            rect.anchorMax = new Vector2(x + 0.18f, 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
