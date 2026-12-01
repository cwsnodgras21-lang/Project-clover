using UnityEngine;
namespace ProjectClover
{
    public sealed class CloverVillageHUD : MonoBehaviour
    {
        [SerializeField] int totalClovers = 5;
        public int CollectedCount { get; private set; }
        void OnEnable() { CloverCollectible.Collected += Collect; }
        void OnDisable() { CloverCollectible.Collected -= Collect; }
        void Collect() { CollectedCount++; }
        void OnGUI()
        {
            var scale = Mathf.Max(1f, Screen.height / 900f); var style = new GUIStyle(GUI.skin.box) { fontSize = Mathf.RoundToInt(22 * scale), alignment = TextAnchor.MiddleLeft, fontStyle = FontStyle.Bold };
            style.normal.textColor = new Color(.26f, .18f, .12f); GUI.Box(new Rect(18 * scale, 18 * scale, 245 * scale, 54 * scale), $"  ☘  {CollectedCount} / {totalClovers}", style);
            if (CollectedCount >= totalClovers) { style.alignment = TextAnchor.MiddleCenter; GUI.Box(new Rect(Screen.width / 2f - 180 * scale, 30 * scale, 360 * scale, 64 * scale), "Village clovers found!", style); }
        }
    }
}
