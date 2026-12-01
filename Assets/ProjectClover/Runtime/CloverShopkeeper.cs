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
                hud.BeginQuest("The breeze scattered five lucky clovers. Could you gather them?");
            else if (hud.CollectedCount < hud.TotalClovers)
            {
                var left = hud.TotalClovers - hud.CollectedCount;
                hud.ShowSpeech("Saffron", left == 1 ? "One clover is still out there." : $"You've found {hud.CollectedCount}. {left} are still hiding.");
            }
            else if (!hud.RewardClaimed)
            {
                if (rewardVisual) rewardVisual.SetActive(true);
                hud.ClaimReward("Every clover! Please take this Daisy Pin for your hat.");
            }
            else hud.ShowSpeech("Saffron", "That Daisy Pin looks perfect on you.");
        }

        void OnGUI()
        {
            if (!IsPlayerNearby || Time.timeScale == 0f || (hud && hud.HasSpeech)) return;
            var scale = CloverStorybookUI.Scale;
            var safe = Screen.safeArea;
            var size = 84 * scale;
            var rect = new Rect(safe.xMax - size - 18 * scale, Screen.height - safe.yMin - size - 22 * scale, size, size);
            CloverStorybookUI.Panel(rect);
            if (GUI.Button(rect, "Talk", CloverStorybookUI.Text(18, TextAnchor.MiddleCenter))) Interact();
        }
    }
}
