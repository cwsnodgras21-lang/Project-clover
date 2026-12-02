using UnityEngine;

namespace ProjectClover
{
    public struct CloverPhonePlaces
    {
        public bool Landscape;
        public float ScreenWidth;
        public float ScreenHeight;
        public Rect Safe;
        public Rect Dock;
        public Rect Talk;
        public Rect Pause;
        public Rect Shop;
        public Rect Bouquet;
        public Rect Picnic;
        public Rect VillageTab;
        public Rect ShopTab;
        public Rect PacksTab;

        public Rect SpeechCard(float cardWidth, float cardHeight, float margin)
        {
            if (!Landscape) return new Rect(Safe.xMin + margin, Dock.y - cardHeight - margin, cardWidth, cardHeight);
            var left = Picnic.xMax + margin;
            var right = Dock.x - margin;
            var y = ScreenHeight - Safe.yMin - cardHeight - margin;
            return new Rect(left, y, Mathf.Max(80f, Mathf.Min(cardWidth, right - left)), cardHeight);
        }

        public bool AcceptsWalkTouch(float screenWidth, float screenHeight, Vector2 screenPoint)
        {
            var inCorner = Landscape
                ? screenPoint.x < screenWidth * .40f && screenPoint.y < screenHeight * .36f
                : screenPoint.x < screenWidth * .45f && screenPoint.y < screenHeight * .62f;
            if (!inCorner) return false;
            return !Hits(screenHeight, screenPoint, Dock) && !Hits(screenHeight, screenPoint, Talk)
                && !Hits(screenHeight, screenPoint, Pause) && !Hits(screenHeight, screenPoint, Shop)
                && !Hits(screenHeight, screenPoint, Bouquet) && !Hits(screenHeight, screenPoint, Picnic);
        }

        static bool Hits(float screenHeight, Vector2 screenPoint, Rect gui)
        {
            return new Rect(gui.x, screenHeight - gui.yMax, gui.width, gui.height).Contains(screenPoint);
        }
    }

    public sealed class CloverPhoneChrome : MonoBehaviour
    {
        public static CloverPhoneChrome Current { get; private set; }
        public string Sheet { get; private set; }
        public bool IsOpen => !string.IsNullOrEmpty(Sheet);
        public static bool BlocksPlay => Current != null && Current.IsOpen;

        void OnEnable() { Current = this; }
        void OnDisable() { if (Current == this) Current = null; Sheet = null; }

        public static string SheetBody(string sheet)
        {
            if (sheet == "Packs") return "Bouquet and Picnic are not for sale yet.";
            if (sheet == "Shop" || sheet == "Bouquet" || sheet == "Picnic") return "Not for sale yet.";
            return "";
        }

        public static CloverPhonePlaces Place(float width, float height, Rect safe, float scale)
        {
            scale = Mathf.Max(.01f, scale);
            var landscape = width > height;
            var top = height - safe.yMax;
            var pause = new Rect(safe.xMax - 72f * scale, top + 16f * scale, 56f * scale, 50f * scale);
            Rect dock, talk, shop, bouquet, picnic;
            if (!landscape)
            {
                var dockHeight = 62f * scale;
                dock = new Rect(safe.xMin + 10f * scale, height - safe.yMin - dockHeight - 8f * scale, Mathf.Max(40f, safe.width - 20f * scale), dockHeight);
                var talkSize = 84f * scale;
                talk = new Rect(safe.xMax - talkSize - 18f * scale, dock.y - talkSize - 10f * scale, talkSize, talkSize);
                var gap = 10f * scale;
                var offerTop = pause.yMax + 12f * scale;
                var size = Mathf.Min(68f * scale, Mathf.Max(36f * scale, (talk.y - 12f * scale - offerTop - gap * 2f) / 3f));
                var x = safe.xMax - size - 16f * scale;
                shop = new Rect(x, offerTop, size, size);
                bouquet = new Rect(x, offerTop + size + gap, size, size);
                picnic = new Rect(x, offerTop + (size + gap) * 2f, size, size);
            }
            else
            {
                var talkSize = 84f * scale;
                talk = new Rect(safe.xMax - talkSize - 12f * scale, height - safe.yMin - talkSize - 12f * scale, talkSize, talkSize);
                var dockWidth = 92f * scale;
                var dockTop = pause.yMax + 10f * scale;
                dock = new Rect(safe.xMax - dockWidth - 10f * scale, dockTop, dockWidth, Mathf.Max(40f, talk.y - 10f * scale - dockTop));
                var gap = 8f * scale;
                var offerTop = top + CloverStorybookUI.QuestClearance * scale;
                var size = Mathf.Min(68f * scale, Mathf.Max(28f * scale, (height * .64f - 8f * scale - offerTop - gap * 2f) / 3f));
                var x = safe.xMin + 12f * scale;
                shop = new Rect(x, offerTop, size, size);
                bouquet = new Rect(x, offerTop + size + gap, size, size);
                picnic = new Rect(x, offerTop + (size + gap) * 2f, size, size);
            }
            Split(dock, landscape, out var village, out var shopTab, out var packs);
            return new CloverPhonePlaces
            {
                Landscape = landscape, ScreenWidth = width, ScreenHeight = height, Safe = safe,
                Dock = dock, Talk = talk, Pause = pause, Shop = shop, Bouquet = bouquet, Picnic = picnic,
                VillageTab = village, ShopTab = shopTab, PacksTab = packs
            };
        }

        static void Split(Rect dock, bool vertical, out Rect first, out Rect second, out Rect third)
        {
            if (!vertical)
            {
                var span = dock.width / 3f;
                first = new Rect(dock.x, dock.y, span, dock.height);
                second = new Rect(dock.x + span, dock.y, span, dock.height);
                third = new Rect(dock.x + span * 2f, dock.y, span, dock.height);
                return;
            }
            var band = dock.height / 3f;
            first = new Rect(dock.x, dock.y, dock.width, band);
            second = new Rect(dock.x, dock.y + band, dock.width, band);
            third = new Rect(dock.x, dock.y + band * 2f, dock.width, band);
        }

        public void Open(string sheet)
        {
            Sheet = sheet == "Shop" || sheet == "Bouquet" || sheet == "Picnic" || sheet == "Packs" ? sheet : null;
        }

        public void Close() { Sheet = null; }

        void OnGUI()
        {
            if (Time.timeScale == 0f) return;
            var scale = CloverStorybookUI.Scale;
            var place = Place(Screen.width, Screen.height, Screen.safeArea, scale);
            Offer(place.Shop, "Shop");
            Offer(place.Bouquet, "Bouquet");
            Offer(place.Picnic, "Picnic");
            CloverStorybookUI.Panel(place.Dock);
            if (Tab(place.VillageTab, "Village", false)) Close();
            if (Tab(place.ShopTab, "Shop", Sheet == "Shop")) Open("Shop");
            if (Tab(place.PacksTab, "Packs", Sheet == "Packs")) Open("Packs");
            if (!IsOpen) return;
            var width = Mathf.Min(420f * scale, Screen.width * .8f);
            var height = 220f * scale;
            var card = new Rect((Screen.width - width) * .5f, (Screen.height - height) * .5f, width, height);
            CloverStorybookUI.Panel(card);
            GUI.Label(new Rect(card.x + 20f * scale, card.y + 16f * scale, card.width - 40f * scale, 40f * scale), Sheet, CloverStorybookUI.Text(24, TextAnchor.MiddleCenter));
            GUI.Label(new Rect(card.x + 24f * scale, card.y + 64f * scale, card.width - 48f * scale, 70f * scale), SheetBody(Sheet), CloverStorybookUI.Text(18, TextAnchor.MiddleCenter, FontStyle.Normal));
            var close = new Rect(card.x + 40f * scale, card.yMax - 64f * scale, card.width - 80f * scale, 46f * scale);
            CloverStorybookUI.Fill(close, CloverStorybookUI.Tab);
            if (GUI.Button(close, "Close", CloverStorybookUI.Clear(18, TextAnchor.MiddleCenter))) Close();
        }

        void Offer(Rect rect, string name)
        {
            CloverStorybookUI.Circle(rect);
            if (GUI.Button(rect, name, CloverStorybookUI.Clear(name.Length > 6 ? 11 : 13, TextAnchor.MiddleCenter))) Open(name);
        }

        static bool Tab(Rect rect, string label, bool selected)
        {
            if (selected) CloverStorybookUI.Fill(rect, CloverStorybookUI.Tab);
            return GUI.Button(rect, label, CloverStorybookUI.Clear(15, TextAnchor.MiddleCenter));
        }
    }
}
