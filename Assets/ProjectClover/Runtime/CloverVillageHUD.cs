using UnityEngine;

namespace ProjectClover
{
    public sealed class CloverVillageHUD : MonoBehaviour
    {
        [SerializeField] int totalClovers = 5;
        string speaker;
        string message;
        float messageUntil;
        bool speech;
        public int TotalClovers => totalClovers;
        public int CollectedCount { get; private set; }
        public bool QuestAccepted { get; private set; }
        public bool RewardClaimed { get; private set; }
        public bool HasSpeech => speech && Time.time < messageUntil;

        void Awake()
        {
            var save = CloverSaveSystem.Current;
            QuestAccepted = save.questAccepted;
            RewardClaimed = save.rewardClaimed;
            CollectedCount = Mathf.Min(totalClovers, save.collectedClovers.Count);
            if (!QuestAccepted) ShowToast("Follow the stones to the Bluebell shop.");
        }

        void OnEnable() { CloverCollectible.Collected += Collect; }
        void OnDisable() { CloverCollectible.Collected -= Collect; }
        void Collect() { RegisterCollection(); }

        public void RegisterCollection()
        {
            CollectedCount = Mathf.Min(totalClovers, CollectedCount + 1);
            if (CollectedCount == totalClovers) ShowSpeech("Clover", "That's the last one. Saffron is waiting by the shop.");
            else ShowToast($"A lucky clover. {CollectedCount} of {totalClovers}.");
        }

        public void BeginQuest(string text) { QuestAccepted = true; CloverSaveSystem.Current.questAccepted = true; CloverSaveSystem.Save(); ShowSpeech("Saffron", text); }
        public void ClaimReward(string text) { RewardClaimed = true; CloverSaveSystem.Current.rewardClaimed = true; CloverSaveSystem.Save(); ShowSpeech("Saffron", text); }
        public void ShowSpeech(string name, string text) { speaker = name; message = text; speech = true; messageUntil = Time.time + 7.5f; }
        public void ShowToast(string text)
        {
            if (HasSpeech) return;
            speaker = null; message = text; speech = false; messageUntil = Time.time + 3.2f;
        }
        public void ShowMessage(string text) { ShowSpeech("Saffron", text); }

        void OnGUI()
        {
            if (Time.timeScale == 0f) return;
            var scale = CloverStorybookUI.Scale;
            var safe = Screen.safeArea;
            if (QuestAccepted)
            {
                var chip = new Rect(safe.xMin + 16 * scale, Screen.height - safe.yMax + 16 * scale, Mathf.Min(260 * scale, safe.width * .62f), 58 * scale);
                CloverStorybookUI.Panel(chip);
                var title = RewardClaimed ? "Daisy Pin" : "Clover Errand";
                var detail = RewardClaimed ? "Pinned on your hat" : $"{CollectedCount}  of  {totalClovers}";
                GUI.Label(new Rect(chip.x + 14 * scale, chip.y + 4 * scale, chip.width - 22 * scale, 26 * scale), title, CloverStorybookUI.Text(17, TextAnchor.MiddleLeft));
                GUI.Label(new Rect(chip.x + 14 * scale, chip.y + 28 * scale, chip.width - 22 * scale, 22 * scale), detail, CloverStorybookUI.Text(15, TextAnchor.MiddleLeft, FontStyle.Normal));
            }
            if (string.IsNullOrEmpty(message) || Time.time >= messageUntil) return;
            var place = CloverPhoneChrome.Place(Screen.width, Screen.height, safe, scale);
            var height = speech ? 108 * scale : 68 * scale;
            var width = place.Landscape ? Mathf.Min(480f * scale, place.Dock.x - place.Picnic.xMax - 28f * scale) : safe.width - 120 * scale;
            var card = place.SpeechCard(width, height, 14f * scale);
            var alpha = Mathf.Clamp01((messageUntil - Time.time) / .45f);
            var previous = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            CloverStorybookUI.Panel(card);
            if (speech)
            {
                var tab = new Rect(card.x + 16 * scale, card.y - 16 * scale, 140 * scale, 26 * scale);
                CloverStorybookUI.Fill(tab, CloverStorybookUI.Tab);
                GUI.Label(tab, "  " + speaker, CloverStorybookUI.Text(14, TextAnchor.MiddleLeft));
            }
            GUI.Label(new Rect(card.x + 16 * scale, card.y + 12 * scale, card.width - 32 * scale, card.height - 20 * scale), message, CloverStorybookUI.Text(speech ? 20 : 17, TextAnchor.MiddleCenter));
            GUI.color = previous;
        }
    }
}
