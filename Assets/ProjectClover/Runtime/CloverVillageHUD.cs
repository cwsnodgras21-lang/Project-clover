using UnityEngine;

namespace ProjectClover
{
    public sealed class CloverVillageHUD : MonoBehaviour
    {
        [SerializeField] int totalClovers = 5;
        AudioSource chime;
        string speaker;
        string message;
        float messageUntil;
        float messageStart;
        bool speech;
        public int TotalClovers => totalClovers;
        public int CollectedCount { get; private set; }
        public int BerryCount { get; private set; }
        public bool QuestAccepted { get; private set; }
        public bool RewardClaimed { get; private set; }
        public bool BerryQuestAccepted { get; private set; }
        public bool BerryRewardClaimed { get; private set; }
        public bool HasSpeech => speech && Time.time < messageUntil;

        void Awake()
        {
            CloverVillageContent.PlaceIfMissing();
            var save = CloverSaveSystem.Current;
            QuestAccepted = save.questAccepted;
            RewardClaimed = save.rewardClaimed;
            BerryQuestAccepted = save.berryQuestAccepted;
            BerryRewardClaimed = save.berryRewardClaimed;
            CollectedCount = Mathf.Min(totalClovers, CloverSaveSystem.CountWithPrefix(CloverErrands.Clovers.IdPrefix));
            BerryCount = Mathf.Min(CloverErrands.Berries.Count, CloverSaveSystem.CountWithPrefix(CloverErrands.Berries.IdPrefix));
            if (!QuestAccepted) ShowToast("Follow the stones to the Bluebell shop.");
            else if (RewardClaimed && !BerryQuestAccepted) ShowToast("Pip is waiting by the berry hedge.");
            chime = gameObject.AddComponent<AudioSource>();
            chime.playOnAwake = false;
            chime.spatialBlend = 0f;
            chime.clip = Resources.Load<AudioClip>("Audio/quest-chime");
        }

        void PlayChime()
        {
            if (chime != null && chime.clip != null) chime.PlayOneShot(chime.clip, .55f);
        }

        void OnEnable() { CloverCollectible.Collected += OnCollected; }
        void OnDisable() { CloverCollectible.Collected -= OnCollected; }
        void OnCollected(string id)
        {
            if (!string.IsNullOrEmpty(id) && id.StartsWith(CloverErrands.Berries.IdPrefix)) RegisterBerry();
            else RegisterCollection();
        }

        public void RegisterCollection()
        {
            CollectedCount = Mathf.Min(totalClovers, CollectedCount + 1);
            PlayChime();
            if (CollectedCount == totalClovers) ShowSpeech("Clover", "That's the last one. Saffron is waiting by the shop.");
            else ShowToast($"A lucky clover. {CollectedCount} of {totalClovers}.");
        }

        public void BeginQuest(string text) { QuestAccepted = true; CloverSaveSystem.Current.questAccepted = true; CloverSaveSystem.Save(); ShowSpeech("Saffron", text); }
        public void ClaimReward(string text) { RewardClaimed = true; CloverSaveSystem.Current.rewardClaimed = true; CloverSaveSystem.Save(); PlayChime(); ShowSpeech("Saffron", text); }
        public void BeginBerryQuest(string text) { BerryQuestAccepted = true; CloverSaveSystem.Current.berryQuestAccepted = true; CloverSaveSystem.Save(); ShowSpeech("Pip", text); }
        public void RegisterBerry()
        {
            BerryCount = Mathf.Min(CloverErrands.Berries.Count, BerryCount + 1);
            PlayChime();
            if (BerryCount == CloverErrands.Berries.Count) ShowSpeech("Pip", "That's the last berry. I'm waiting by the hedge.");
            else ShowToast($"A sweet berry. {BerryCount} of {CloverErrands.Berries.Count}.");
        }
        public void ClaimBerryReward(string text) { BerryRewardClaimed = true; CloverSaveSystem.Current.berryRewardClaimed = true; CloverSaveSystem.Save(); PlayChime(); ShowSpeech("Pip", text); }
        public void ShowSpeech(string name, string text) { speaker = name; message = text; speech = true; messageStart = Time.time; messageUntil = Time.time + 7.5f; }
        public void ShowToast(string text)
        {
            if (HasSpeech) return;
            speaker = null; message = text; speech = false; messageStart = Time.time; messageUntil = Time.time + 3.2f;
        }
        public void DismissMessage() { messageUntil = Time.time; }
        public void ShowMessage(string text) { ShowSpeech("Saffron", text); }

        void OnGUI()
        {
            if (Time.timeScale == 0f) return;
            var scale = CloverStorybookUI.Scale;
            var safe = Screen.safeArea;
            if (QuestAccepted) { if (RewardClaimed) DrawBerryQuest(scale, safe); else DrawQuest(scale, safe); }
            if (string.IsNullOrEmpty(message) || Time.time >= messageUntil) return;
            var place = CloverPhoneChrome.Place(Screen.width, Screen.height, safe, scale);
            var height = speech ? 112f * scale : 68f * scale;
            var width = place.Landscape ? Mathf.Min(480f * scale, place.Dock.x - place.Picnic.xMax - 28f * scale) : safe.width - 120 * scale;
            var card = place.SpeechCard(width, height, 18f * scale);
            var age = Time.time - messageStart;
            var pop = Mathf.Lerp(.94f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(age / .16f)));
            var alpha = Mathf.Clamp01(age / .12f) * Mathf.Clamp01((messageUntil - Time.time) / .45f);
            var matrix = GUI.matrix;
            GUIUtility.ScaleAroundPivot(new Vector2(pop, pop), card.center);
            var previous = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            if (speech)
            {
                var peek = new Rect(card.xMax - 78f * scale, card.y - 28f * scale, 52f * scale, 48f * scale);
                CloverStorybookUI.RabbitPeek(peek);
            }
            CloverStorybookUI.Panel(card);
            if (speech)
            {
                var pillWidth = Mathf.Clamp(speaker.Length * 11f * scale, 84f * scale, card.width * .46f);
                var pill = new Rect(card.x + 16f * scale, card.y - 12f * scale, pillWidth, 28f * scale);
                CloverStorybookUI.Pill(pill, CloverStorybookUI.Blossom);
                GUI.Label(pill, speaker, CloverStorybookUI.Text(14, TextAnchor.MiddleCenter, FontStyle.Bold, Color.white));
                var chevron = new Rect(card.xMax - 34f * scale, card.yMax - 34f * scale, 24f * scale, 24f * scale);
                CloverStorybookUI.Pill(chevron, new Color(1f, .97f, .93f, 1f));
                if (GUI.Button(chevron, "v", CloverStorybookUI.Clear(14, TextAnchor.MiddleCenter))) DismissMessage();
            }
            var text = new Rect(card.x + 18f * scale, card.y + (speech ? 22f : 8f) * scale, card.width - (speech ? 58f : 36f) * scale, card.height - (speech ? 34f : 16f) * scale);
            var shown = message;
            if (speech && !string.IsNullOrEmpty(message))
            {
                var count = Mathf.Clamp(Mathf.CeilToInt(age / .028f), 0, message.Length);
                shown = message.Substring(0, count);
            }
            GUI.Label(text, shown, CloverStorybookUI.Text(speech ? 18 : 16, speech ? TextAnchor.UpperLeft : TextAnchor.MiddleCenter, FontStyle.Normal));
            GUI.color = previous;
            GUI.matrix = matrix;
        }

        void DrawQuest(float scale, Rect safe)
        {
            var chip = new Rect(safe.xMin + 16f * scale, Screen.height - safe.yMax + 16f * scale, Mathf.Min(300f * scale, safe.width * .62f), CloverStorybookUI.QuestCardHeight * scale);
            CloverStorybookUI.Panel(chip);
            CloverStorybookUI.Stitch(chip);
            var icon = new Rect(chip.x + 14f * scale, chip.y + 16f * scale, 40f * scale, 40f * scale);
            CloverStorybookUI.Clover(icon, true);
            var textX = icon.xMax + 10f * scale;
            var textW = chip.xMax - textX - 12f * scale;
            GUI.Label(new Rect(textX, chip.y + 10f * scale, textW, 16f * scale), "VILLAGE QUEST", CloverStorybookUI.Text(11, TextAnchor.MiddleLeft, FontStyle.Normal));
            GUI.Label(new Rect(textX, chip.y + 26f * scale, textW, 24f * scale), RewardClaimed ? "Daisy Pin" : "Clover Errand", CloverStorybookUI.Text(18, TextAnchor.MiddleLeft));
            var pip = 16f * scale;
            var rowY = chip.yMax - pip - 14f * scale;
            for (var i = 0; i < totalClovers; i++)
                CloverStorybookUI.Clover(new Rect(textX + i * (pip + 4f * scale), rowY, pip, pip), RewardClaimed || i < CollectedCount);
            var count = RewardClaimed ? "Pinned" : $"{CollectedCount} of {totalClovers}";
            GUI.Label(new Rect(textX + totalClovers * (pip + 4f * scale), rowY - 2f * scale, 72f * scale, pip + 4f * scale), count, CloverStorybookUI.Text(13, TextAnchor.MiddleLeft, FontStyle.Normal));
        }

        void DrawBerryQuest(float scale, Rect safe)
        {
            var chip = new Rect(safe.xMin + 16f * scale, Screen.height - safe.yMax + 16f * scale, Mathf.Min(300f * scale, safe.width * .62f), CloverStorybookUI.QuestCardHeight * scale);
            CloverStorybookUI.Panel(chip);
            CloverStorybookUI.Stitch(chip);
            var errand = CloverErrands.Berries;
            var title = BerryRewardClaimed ? "Berry Ribbon" : BerryQuestAccepted ? errand.Title : "Find Pip";
            var detail = BerryRewardClaimed ? "Tied on your hat" : BerryQuestAccepted ? $"{BerryCount}  of  {errand.Count}" : "By the berry hedge";
            GUI.Label(new Rect(chip.x + 16f * scale, chip.y + 18f * scale, chip.width - 32f * scale, 22f * scale), "VILLAGE QUEST", CloverStorybookUI.Text(11, TextAnchor.MiddleLeft, FontStyle.Normal));
            GUI.Label(new Rect(chip.x + 16f * scale, chip.y + 40f * scale, chip.width - 32f * scale, 28f * scale), title, CloverStorybookUI.Text(18, TextAnchor.MiddleLeft));
            GUI.Label(new Rect(chip.x + 16f * scale, chip.y + 72f * scale, chip.width - 32f * scale, 22f * scale), detail, CloverStorybookUI.Text(15, TextAnchor.MiddleLeft, FontStyle.Normal));
        }
    }
}
