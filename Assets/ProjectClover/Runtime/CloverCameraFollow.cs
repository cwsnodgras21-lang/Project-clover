using UnityEngine;
namespace ProjectClover
{
    public sealed class CloverCameraFollow : MonoBehaviour
    {
        public Transform target;
        [SerializeField] Vector3 gameplayOffset = new(4.4f,5.2f,-5.6f);
        [SerializeField] float gameplaySize = 3.7f;
        Vector3 offset, velocity;

        // The rig is authored near 2.8m, which is taller than the 2.1m cottage door.
        // 0.58 brings the hat to about 1.65m so the rabbit can stand in the doorway,
        // the way Animal Crossing and Hello Kitty Island Adventure size a character.
        public const float CharacterScale = .58f;
        public const float RabbitHeight = 1.65f;

        public static float GameplaySize(float width, float height)
        {
            var aspect = width / Mathf.Max(1f, height);
            var portrait = height >= width;
            var targetWidth = portrait ? 7.4f : 12.6f;
            var size = targetWidth / (2f * Mathf.Max(.2f, aspect));
            var share = RabbitHeight / (size * 2f);
            if (share < .16f) size = RabbitHeight / .32f;
            else if (share > .30f) size = RabbitHeight / .60f;
            return size;
        }

        void Start()
        {
            if (!target) return;
            offset=gameplayOffset;transform.position=target.position+offset;transform.LookAt(target.position+Vector3.up*.85f);
            ApplyFrame();
        }
        void LateUpdate()
        {
            if (!target) return;
            transform.position=Vector3.SmoothDamp(transform.position,target.position+offset,ref velocity,.18f);
            transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(target.position+Vector3.up*.85f-transform.position),Time.deltaTime*6f);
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
