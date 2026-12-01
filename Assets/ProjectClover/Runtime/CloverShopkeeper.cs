using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectClover
{
    public sealed class CloverShopkeeper : MonoBehaviour
    {
        public GameObject rewardVisual;
        CloverPlayerController player;
        CloverVillageHUD hud;
        public bool IsPlayerNearby { get; private set; }

        void Start()
        {
            player = FindFirstObjectByType<CloverPlayerController>();
            hud = FindFirstObjectByType<CloverVillageHUD>();
            if (rewardVisual) rewardVisual.SetActive(hud && hud.RewardClaimed);
        }

        void Update()
        {
            IsPlayerNearby = player && Vector3.Distance(transform.position, player.transform.position) < 2.35f;
            if (!IsPlayerNearby) return;
            if ((Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
                (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)) Interact();
        }

        public void Interact()
        {
            if (!hud) hud = FindFirstObjectByType<CloverVillageHUD>();
            if (!hud) return;
            if (!hud.QuestAccepted)
                hud.BeginQuest("Saffron: The breeze scattered five lucky clovers. Could you gather them?");
            else if (hud.CollectedCount < hud.TotalClovers)
                hud.ShowMessage($"Saffron: You’ve found {hud.CollectedCount}. Only {hud.TotalClovers - hud.CollectedCount} to go!");
            else if (!hud.RewardClaimed)
            {
                if (rewardVisual) rewardVisual.SetActive(true);
                hud.ClaimReward("Saffron: Every clover! Please take this Daisy Pin for your hat.");
            }
            else hud.ShowMessage("Saffron: That Daisy Pin looks perfect on you!");
        }

        void OnGUI()
        {
            if (!IsPlayerNearby) return;
            var scale = Mathf.Max(1f, Screen.height / 900f);
            var rect = new Rect(Screen.width - 235 * scale, Screen.height - 105 * scale, 205 * scale, 68 * scale);
            var style = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(19 * scale), fontStyle = FontStyle.Bold };
            if (GUI.Button(rect, "Talk to Saffron\nE / Tap", style)) Interact();
        }
    }
}
