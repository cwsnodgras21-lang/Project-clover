#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using UnityEngine;

namespace ProjectClover
{
    static class CloverWebTouch
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [DllImport("__Internal")]
        static extern void CloverLockTouch();
#endif

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Lock()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            CloverLockTouch();
#endif
        }
    }
}
