using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectClover
{
    public sealed class CloverShopkeeper : MonoBehaviour
    {
        public GameObject rewardVisual;
        CloverPlayerController player;
        CloverVillageHUD hud;
        Quaternion restingRotation;
        float restingHeight;
        public bool IsPlayerNearby { get; private set; }

        void Start()
        {
            player = FindFirstObjectByType<CloverPlayerController>();
            hud = FindFirstObjectByType<CloverVillageHUD>();
            restingRotation=transform.rotation;restingHeight=transform.position.y;
            if (rewardVisual) rewardVisual.SetActive(hud && hud.RewardClaimed);
        }

        void Update()
        {
            IsPlayerNearby = player && Vector3.Distance(transform.position, player.transform.position) < 2.35f;
            var position=transform.position;position.y=restingHeight+Mathf.Sin(Time.time*2.1f)*.025f;transform.position=position;
            var desired=restingRotation;
            if(IsPlayerNearby){var toward=player.transform.position-transform.position;toward.y=0;if(toward.sqrMagnitude>.01f)desired=Quaternion.LookRotation(-toward.normalized);}
            transform.rotation=Quaternion.Slerp(transform.rotation,desired,Time.deltaTime*5f);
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
