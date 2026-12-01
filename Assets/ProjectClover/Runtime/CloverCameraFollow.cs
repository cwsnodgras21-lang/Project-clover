using UnityEngine;
namespace ProjectClover
{
    public sealed class CloverCameraFollow : MonoBehaviour
    {
        public Transform target;
        [SerializeField] Vector3 gameplayOffset = new(7.2f,6.4f,-9.2f);
        [SerializeField] float gameplaySize = 5.8f;
        Vector3 offset, velocity;
        void Start()
        {
            if (!target) return;
            offset=gameplayOffset;transform.position=target.position+offset;transform.LookAt(target.position+Vector3.up*1.1f);
            if(TryGetComponent<Camera>(out var camera)&&camera.orthographic)camera.orthographicSize=gameplaySize;
        }
        void LateUpdate()
        {
            if (!target) return;
            transform.position=Vector3.SmoothDamp(transform.position,target.position+offset,ref velocity,.18f);
            transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(target.position+Vector3.up*1.1f-transform.position),Time.deltaTime*6f);
        }
    }
}
