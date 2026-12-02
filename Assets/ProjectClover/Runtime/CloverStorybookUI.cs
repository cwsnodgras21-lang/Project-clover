using UnityEngine;

namespace ProjectClover
{
    public static class CloverStorybookUI
    {
        public static readonly Color Ink = new(.26f, .18f, .12f);
        public static readonly Color Paper = new(1f, .96f, .90f, .96f);
        public static readonly Color Edge = new(.62f, .45f, .30f, 1f);
        public static readonly Color Tab = new(.95f, .78f, .58f, .98f);

        static Texture2D pixel;
        static Texture2D circle;
        public static float Scale => Mathf.Max(1f, Screen.height / 900f);

        public static void Panel(Rect rect)
        {
            var edge = 4f * Scale;
            Fill(new Rect(rect.x - edge, rect.y - edge, rect.width + edge * 2f, rect.height + edge * 2f), Edge);
            Fill(rect, Paper);
        }

        public static void Circle(Rect rect)
        {
            var edge = 4f * Scale;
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
            var previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, pixel);
            GUI.color = previous;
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
            var previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, circle);
            GUI.color = previous;
        }

        public static GUIStyle Text(int size, TextAnchor anchor, FontStyle weight = FontStyle.Bold)
        {
            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.RoundToInt(size * Scale),
                alignment = anchor,
                fontStyle = weight,
                wordWrap = true
            };
            style.normal.textColor = Ink;
            return style;
        }
    }
}
