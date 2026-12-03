using UnityEngine;
namespace ProjectClover
{
    public sealed class CloverCameraFollow : MonoBehaviour
    {
        public Transform target;
        [SerializeField] Vector3 gameplayOffset = new(4.4f,5.2f,-5.6f);
        [SerializeField] float gameplaySize = 3.7f;
        Vector3 offset, velocity;

        // Rabbit collider is 2.2m. Animal Crossing and Hello Kitty Island Adventure keep that
        // character near 16–30% of the frame and still show the next cottage. A fixed orthographic
        // size does that on a landscape monitor and crops the cottage off a portrait phone.
        public static float GameplaySize(float width, float height)
        {
            var aspect = width / Mathf.Max(1f, height);
            var portrait = height >= width;
            var targetWidth = portrait ? 7.4f : 12.6f;
            var size = targetWidth / (2f * Mathf.Max(.2f, aspect));
            const float rabbitHeight = 2.2f;
            var share = rabbitHeight / (size * 2f);
            if (share < .16f) size = rabbitHeight / .32f;
            else if (share > .30f) size = rabbitHeight / .60f;
            return size;
        }

        void Start()
        {
            if (!target) return;
            offset=gameplayOffset;transform.position=target.position+offset;transform.LookAt(target.position+Vector3.up*1.1f);
            ApplyFrame();
        }
        void LateUpdate()
        {
            if (!target) return;
            transform.position=Vector3.SmoothDamp(transform.position,target.position+offset,ref velocity,.18f);
            transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(target.position+Vector3.up*1.1f-transform.position),Time.deltaTime*6f);
            ApplyFrame();
        }
        void ApplyFrame()
        {
            if(!TryGetComponent<Camera>(out var camera)||!camera.orthographic)return;
            gameplaySize=GameplaySize(Screen.width,Screen.height);
            camera.orthographicSize=gameplaySize;
        }
    }
}
