using UnityEngine;

namespace ProjectClover
{
    public sealed class CloverGate : MonoBehaviour
    {
        public string worldId = CloverErrands.WorldId;
        public bool IsOpen => false;

        void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponentInParent<CloverPlayerController>()) return;
            var hud = FindFirstObjectByType<CloverVillageHUD>();
            if (!hud) return;
            var done = hud.RewardClaimed && hud.BerryRewardClaimed;
            var line = done
                ? "The latch is still set. The garden opens another day."
                : "The garden gate stays shut. The village still has errands.";
            hud.ShowSpeech("Garden Gate", line);
        }
    }
}
