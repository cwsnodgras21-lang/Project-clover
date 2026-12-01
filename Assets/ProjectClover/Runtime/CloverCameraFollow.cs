using UnityEngine;
namespace ProjectClover
{
    public sealed class CloverCameraFollow : MonoBehaviour
    {
        public Transform target;
        Vector3 offset, velocity;
        void Start() { if (target) offset = transform.position - target.position; }
        void LateUpdate() { if (target) transform.position = Vector3.SmoothDamp(transform.position, target.position + offset, ref velocity, .18f); }
    }
}
