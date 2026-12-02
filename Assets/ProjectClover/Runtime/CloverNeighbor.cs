using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectClover
{
    public sealed class CloverNeighbor : MonoBehaviour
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
            restingRotation = transform.rotation;
            restingHeight = transform.position.y;
            if (rewardVisual) rewardVisual.SetActive(hud && hud.BerryRewardClaimed);
        }

        void Update()
        {
            IsPlayerNearby = player && Vector3.Distance(transform.position, player.transform.position) < 2.35f;
            var position = transform.position;
            position.y = restingHeight + Mathf.Sin(Time.time * 2.4f) * .03f;
            transform.position = position;
            var desired = restingRotation;
            if (IsPlayerNearby)
            {
                var toward = player.transform.position - transform.position;
                toward.y = 0f;
                if (toward.sqrMagnitude > .01f) desired = Quaternion.LookRotation(-toward.normalized);
            }
            transform.rotation = Quaternion.Slerp(transform.rotation, desired, Time.deltaTime * 5f);
            if (!IsPlayerNearby || CloverPhoneChrome.BlocksPlay) return;
            if ((Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
                (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)) Interact();
        }

        public void Interact()
        {
            if (!hud) hud = FindFirstObjectByType<CloverVillageHUD>();
            if (!hud) return;
            var errand = CloverErrands.Berries;
            if (!hud.RewardClaimed)
            {
                hud.ShowSpeech(errand.Resident, "Saffron's clovers come first. I'll be here by the hedge.");
                return;
            }
            if (!hud.BerryQuestAccepted) hud.BeginBerryQuest(errand.Ask);
            else if (hud.BerryCount < errand.Count)
            {
                var left = errand.Count - hud.BerryCount;
                hud.ShowSpeech(errand.Resident, left == 1 ? "One berry is still out there." : $"You've found {hud.BerryCount}. {left} are still on the ground.");
            }
            else if (!hud.BerryRewardClaimed)
            {
                if (rewardVisual) rewardVisual.SetActive(true);
                hud.ClaimBerryReward(errand.Reward);
            }
            else hud.ShowSpeech(errand.Resident, errand.After);
        }

        void OnGUI()
        {
            if (!IsPlayerNearby || Time.timeScale == 0f || (hud && hud.HasSpeech)) return;
            var scale = CloverStorybookUI.Scale;
            var rect = CloverPhoneChrome.Place(Screen.width, Screen.height, Screen.safeArea, scale).Talk;
            CloverStorybookUI.Panel(rect);
            if (GUI.Button(rect, "Talk", CloverStorybookUI.Text(18, TextAnchor.MiddleCenter))) Interact();
        }
    }
}
