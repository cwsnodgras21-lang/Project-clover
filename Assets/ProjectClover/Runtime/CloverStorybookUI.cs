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
        public static float Scale => Mathf.Max(1f, Screen.height / 900f);

        public static void Panel(Rect rect)
        {
            var edge = 4f * Scale;
            Fill(new Rect(rect.x - edge, rect.y - edge, rect.width + edge * 2f, rect.height + edge * 2f), Edge);
            Fill(rect, Paper);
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
