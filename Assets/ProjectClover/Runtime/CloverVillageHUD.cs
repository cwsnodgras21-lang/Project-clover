using UnityEngine;
namespace ProjectClover
{
    public sealed class CloverVillageHUD : MonoBehaviour
    {
        [SerializeField] int totalClovers = 5;
        string message;
        float messageUntil;
        public int TotalClovers => totalClovers;
        public int CollectedCount { get; private set; }
        public bool QuestAccepted { get; private set; }
        public bool RewardClaimed { get; private set; }
        void Awake()
        {
            var save=CloverSaveSystem.Current;QuestAccepted=save.questAccepted;RewardClaimed=save.rewardClaimed;CollectedCount=Mathf.Min(totalClovers,save.collectedClovers.Count);
            if(!QuestAccepted)ShowMessage("Follow the stone path to the Bluebell shop and meet Saffron.");
        }
        void OnEnable() { CloverCollectible.Collected += Collect; }
        void OnDisable() { CloverCollectible.Collected -= Collect; }
        void Collect() { RegisterCollection(); }
        public void RegisterCollection() { CollectedCount = Mathf.Min(totalClovers, CollectedCount + 1); if (CollectedCount == totalClovers) ShowMessage("All five clovers found — return to Saffron!"); }
        public void BeginQuest(string text) { QuestAccepted = true; CloverSaveSystem.Current.questAccepted=true;CloverSaveSystem.Save();ShowMessage(text); }
        public void ClaimReward(string text) { RewardClaimed = true; CloverSaveSystem.Current.rewardClaimed=true;CloverSaveSystem.Save();ShowMessage(text); }
        public void ShowMessage(string text) { message = text; messageUntil = Time.time + 6f; }
        void OnGUI()
        {
            var scale = Mathf.Max(1f, Screen.height / 900f); var style = new GUIStyle(GUI.skin.box) { fontSize = Mathf.RoundToInt(22 * scale), alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold };
            style.normal.textColor = new Color(.26f, .18f, .12f);
            if (QuestAccepted) GUI.Box(new Rect(18 * scale, 18 * scale, 285 * scale, 54 * scale), RewardClaimed ? "  Daisy Pin earned!" : $"  Clover Errand  {CollectedCount} / {totalClovers}", style);
            if (!string.IsNullOrEmpty(message) && Time.time < messageUntil)
            {
                style.alignment = TextAnchor.MiddleCenter; style.wordWrap = true; style.fontSize = Mathf.RoundToInt(19 * scale);
                GUI.Box(new Rect(Screen.width / 2f - 300 * scale, 28 * scale, 600 * scale, 82 * scale), message, style);
            }
        }
    }
}
