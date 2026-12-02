using UnityEngine;

namespace ProjectClover
{
    public static class CloverStorybookUI
    {
        public const float QuestCardHeight = 108f;
        public const float QuestClearance = 16f + QuestCardHeight + 12f;

        public static readonly Color Ink = new(0x69 / 255f, 0x51 / 255f, 0x3E / 255f);
        public static readonly Color Paper = new(0xFF / 255f, 0xF8 / 255f, 0xE7 / 255f, .98f);
        public static readonly Color Edge = new(0xC6 / 255f, 0xA4 / 255f, 0x7A / 255f);
        public static readonly Color Leaf = new(0x86 / 255f, 0xAC / 255f, 0x69 / 255f);
        public static readonly Color Blossom = new(0xE9 / 255f, 0xA9 / 255f, 0xB9 / 255f);
        public static readonly Color Tab = new(0xE9 / 255f, 0xA9 / 255f, 0xB9 / 255f, .98f);
        public static readonly Color PaleLeaf = new(0.86f, 0.90f, 0.80f, 1f);

        const int Shape = 96;
        const int Corner = 28;
        const int Ring = 6;

        static Texture2D pixel;
        static Texture2D circle;
        static Texture2D disc;
        static Texture2D ring;
        static Font headingFont;
        static Font bodyFont;
        static bool fontsReady;
        public static float Scale => Mathf.Max(1f, Screen.height / 900f);

        public static void Panel(Rect rect)
        {
            EnsureShapes();
            var drop = 4f * Scale;
            DrawSlices(new Rect(rect.x, rect.y + drop, rect.width, rect.height), disc, new Color(Ink.r, Ink.g, Ink.b, .16f));
            DrawSlices(rect, disc, Paper);
            DrawSlices(rect, ring, Edge);
        }

        public static void Pill(Rect rect, Color color)
        {
            EnsureShapes();
            DrawSlices(rect, disc, color);
        }

        public static void Stitch(Rect rect)
        {
            var inset = 8f * Scale;
            var x0 = rect.x + inset;
            var x1 = rect.xMax - inset;
            var y0 = rect.y + inset;
            var y1 = rect.yMax - inset;
            var step = 8f * Scale;
            var dot = 3.4f * Scale;
            for (var x = x0; x <= x1 + .1f; x += step)
            {
                Dot(x, y0, dot);
                Dot(x, y1, dot);
            }
            for (var y = y0 + step; y <= y1 - step + .1f; y += step)
            {
                Dot(x0, y, dot);
                Dot(x1, y, dot);
            }
        }

        public static void Clover(Rect rect, bool filled)
        {
            var leaf = filled ? Leaf : PaleLeaf;
            var stem = filled ? new Color(0.40f, 0.52f, 0.30f) : Edge;
            var size = Mathf.Min(rect.width, rect.height);
            var diameter = size * .48f;
            var center = rect.center;
            BlitCircle(new Rect(center.x - diameter * .5f, center.y - diameter * .78f, diameter, diameter), leaf);
            BlitCircle(new Rect(center.x - diameter, center.y - diameter * .32f, diameter, diameter), leaf);
            BlitCircle(new Rect(center.x, center.y - diameter * .32f, diameter, diameter), leaf);
            BlitCircle(new Rect(center.x - diameter * .5f, center.y + diameter * .02f, diameter, diameter), leaf);
            Fill(new Rect(center.x - size * .045f, center.y + diameter * .2f, size * .09f, size * .28f), stem);
        }

        public static void RabbitPeek(Rect rect)
        {
            var earW = rect.width * .22f;
            var earH = rect.height * .46f;
            BlitCircle(new Rect(rect.x + rect.width * .16f, rect.y - earH * .55f, earW, earH), Paper);
            BlitCircle(new Rect(rect.xMax - rect.width * .38f, rect.y - earH * .55f, earW, earH), Paper);
            BlitCircle(new Rect(rect.x + rect.width * .2f, rect.y - earH * .42f, earW * .55f, earH * .62f), Blossom);
            BlitCircle(new Rect(rect.xMax - rect.width * .32f, rect.y - earH * .42f, earW * .55f, earH * .62f), Blossom);
            BlitCircle(rect, Paper);
            var brim = new Rect(rect.x - rect.width * .08f, rect.y + rect.height * .08f, rect.width * 1.16f, rect.height * .28f);
            Fill(brim, Edge);
            BlitCircle(new Rect(rect.x + rect.width * .18f, rect.y - rect.height * .08f, rect.width * .64f, rect.height * .42f), Edge);
            Fill(new Rect(rect.x + rect.width * .28f, rect.y + rect.height * .16f, rect.width * .44f, rect.height * .08f), Blossom);
            var eye = rect.width * .08f;
            Fill(new Rect(rect.center.x - rect.width * .18f, rect.center.y, eye, eye), Ink);
            Fill(new Rect(rect.center.x + rect.width * .08f, rect.center.y, eye, eye), Ink);
        }

        public static void Circle(Rect rect)
        {
            var edge = 3f * Scale;
            BlitCircle(new Rect(rect.x - edge, rect.y - edge, rect.width + edge * 2f, rect.height + edge * 2f), Edge);
            BlitCircle(rect, Paper);
        }

        public static GUIStyle Clear(int size, TextAnchor anchor, FontStyle weight = FontStyle.Bold)
        {
            var style = Text(size, anchor, weight);
            var empty = GUIStyle.none.normal.background;
            style.normal.background = empty;
            style.hover.background = empty;
            style.active.background = empty;
            style.focused.background = empty;
            style.onNormal.background = empty;
            style.onHover.background = empty;
            style.onActive.background = empty;
            style.padding = new RectOffset(2, 2, 2, 2);
            return style;
        }

        public static void Fill(Rect rect, Color color)
        {
            if (pixel == null)
            {
                pixel = new Texture2D(1, 1);
                pixel.SetPixel(0, 0, Color.white);
                pixel.Apply();
            }
            Blit(rect, pixel, color);
        }

        static void Dot(float x, float y, float size)
        {
            BlitCircle(new Rect(x - size * .5f, y - size * .5f, size, size), Edge);
        }

        static void BlitCircle(Rect rect, Color color)
        {
            if (circle == null)
            {
                const int n = 64;
                circle = new Texture2D(n, n, TextureFormat.ARGB32, false) { hideFlags = HideFlags.HideAndDontSave };
                var pixels = new Color[n * n];
                var center = (n - 1) * .5f;
                var radius = center - .5f;
                for (var y = 0; y < n; y++)
                for (var x = 0; x < n; x++)
                {
                    var distance = Mathf.Sqrt((x - center) * (x - center) + (y - center) * (y - center));
                    pixels[y * n + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(radius - distance + .5f));
                }
                circle.SetPixels(pixels);
                circle.Apply();
            }
            Blit(rect, circle, color);
        }

        static void Blit(Rect rect, Texture2D texture, Color color)
        {
            var previous = GUI.color;
            GUI.color = color * previous;
            GUI.DrawTexture(rect, texture);
            GUI.color = previous;
        }

        static void EnsureShapes()
        {
            if (disc != null) return;
            disc = ShapeTexture(false);
            ring = ShapeTexture(true);
        }

        static Texture2D ShapeTexture(bool border)
        {
            var texture = new Texture2D(Shape, Shape, TextureFormat.ARGB32, false) { hideFlags = HideFlags.HideAndDontSave };
            var pixels = new Color[Shape * Shape];
            for (var y = 0; y < Shape; y++)
            for (var x = 0; x < Shape; x++)
            {
                var distance = RoundedDistance(x, y);
                var cover = Mathf.Clamp01(.8f - distance);
                var alpha = border ? Mathf.Clamp01(cover - Mathf.Clamp01(.8f - (distance + Ring))) : cover;
                pixels[y * Shape + x] = new Color(1f, 1f, 1f, alpha);
            }
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        static float RoundedDistance(int x, int y)
        {
            var px = Mathf.Abs(x + .5f - Shape * .5f);
            var py = Mathf.Abs(y + .5f - Shape * .5f);
            var box = Shape * .5f - Corner;
            var qx = px - box;
            var qy = py - box;
            var outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f));
            return outside + Mathf.Min(Mathf.Max(qx, qy), 0f) - Corner;
        }

        static void DrawSlices(Rect rect, Texture2D texture, Color color)
        {
            var corner = Mathf.Min(22f * Scale, rect.width * .5f, rect.height * .5f);
            if (corner < 1f) return;
            var u = Corner / (float)Shape;
            var previous = GUI.color;
            GUI.color = color * previous;
            Patch(new Rect(rect.x, rect.y, corner, corner), new Rect(0f, 1f - u, u, u), texture);
            Patch(new Rect(rect.xMax - corner, rect.y, corner, corner), new Rect(1f - u, 1f - u, u, u), texture);
            Patch(new Rect(rect.x, rect.yMax - corner, corner, corner), new Rect(0f, 0f, u, u), texture);
            Patch(new Rect(rect.xMax - corner, rect.yMax - corner, corner, corner), new Rect(1f - u, 0f, u, u), texture);
            Patch(new Rect(rect.x + corner, rect.y, rect.width - corner * 2f, corner), new Rect(u, 1f - u, 1f - u * 2f, u), texture);
            Patch(new Rect(rect.x + corner, rect.yMax - corner, rect.width - corner * 2f, corner), new Rect(u, 0f, 1f - u * 2f, u), texture);
            Patch(new Rect(rect.x, rect.y + corner, corner, rect.height - corner * 2f), new Rect(0f, u, u, 1f - u * 2f), texture);
            Patch(new Rect(rect.xMax - corner, rect.y + corner, corner, rect.height - corner * 2f), new Rect(1f - u, u, u, 1f - u * 2f), texture);
            Patch(new Rect(rect.x + corner, rect.y + corner, rect.width - corner * 2f, rect.height - corner * 2f), new Rect(u, u, 1f - u * 2f, 1f - u * 2f), texture);
            GUI.color = previous;
        }

        static void Patch(Rect dest, Rect uv, Texture2D texture)
        {
            if (dest.width <= 0f || dest.height <= 0f) return;
            GUI.DrawTextureWithTexCoords(dest, texture, uv);
        }

        public static GUIStyle Text(int size, TextAnchor anchor, FontStyle weight = FontStyle.Bold, Color? color = null)
        {
            if (!fontsReady)
            {
                headingFont = Resources.Load<Font>("Fonts/Fredoka-SemiBold");
                bodyFont = Resources.Load<Font>("Fonts/Nunito-Regular");
                fontsReady = true;
            }
            var face = weight == FontStyle.Normal ? bodyFont : headingFont;
            var style = new GUIStyle(GUI.skin.label)
            {
                font = face != null ? face : GUI.skin.font,
                fontSize = Mathf.RoundToInt(size * Scale),
                alignment = anchor,
                fontStyle = FontStyle.Normal,
                wordWrap = true
            };
            style.normal.textColor = color ?? Ink;
            return style;
        }
    }
}
