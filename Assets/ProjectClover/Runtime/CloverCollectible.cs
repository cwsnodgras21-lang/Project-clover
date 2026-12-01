using System;
using UnityEngine;
namespace ProjectClover
{
    public sealed class CloverCollectible : MonoBehaviour
    {
        public static event Action Collected;
        Vector3 start;
        void Start() { start = transform.position; }
        void Update() { transform.Rotate(0, 65f * Time.deltaTime, 0, Space.World); transform.position = start + Vector3.up * (.09f + Mathf.Sin(Time.time * 2.6f + start.x) * .07f); }
        void OnTriggerEnter(Collider other)
        {
            if (!other.GetComponentInParent<CloverPlayerController>()) return;
            Collected?.Invoke(); Destroy(gameObject);
        }
    }
}
