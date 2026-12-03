using UnityEngine;
using UnityEngine.InputSystem;

namespace ProjectClover
{
    public sealed class CloverPlayerController : MonoBehaviour
    {
        [SerializeField] float moveSpeed = 3.4f;
        [SerializeField] float turnSpeed = 12f;
        CharacterController character;
        Animator animator;
        Camera view;
        string animationState;
        const int PointerId = -2;
        Vector2 touchOrigin;
        int touchId = -1;
        Vector2 touchMove;
        float nextPositionSave;
        public Vector2 LastMoveInput { get; private set; }

        void Awake() { character = GetComponent<CharacterController>(); animator = GetComponent<Animator>(); view = Camera.main; }
        void Start()
        {
            if (!CloverSaveSystem.Current.hasPlayerPosition) return;
            character.enabled = false; transform.position = CloverSaveSystem.SavedPlayerPosition; character.enabled = true;
        }
        void Update()
        {
            var input = ReadInput();
            if (CloverPhoneChrome.BlocksPlay) input = Vector2.zero;
            Move(input, Time.deltaTime);
        }
        void OnApplicationPause(bool paused) { if (paused) CloverSaveSystem.SavePlayerPosition(transform.position); }
        void OnApplicationQuit() { CloverSaveSystem.SavePlayerPosition(transform.position); }

        Vector2 ReadInput()
        {
            Vector2 input = Vector2.zero;
            if (Keyboard.current != null)
            {
                if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) input.y += 1;
                if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) input.y -= 1;
                if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input.x += 1;
                if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input.x -= 1;
            }
            if (Gamepad.current != null && Gamepad.current.leftStick.ReadValue().sqrMagnitude > input.sqrMagnitude) input = Gamepad.current.leftStick.ReadValue();
            ReadTouch(); if (touchMove.sqrMagnitude > input.sqrMagnitude) input = touchMove;
            return Vector2.ClampMagnitude(input, 1);
        }

        void ReadTouch()
        {
            touchMove = Vector2.zero;
            var place = CloverPhoneChrome.Place(Screen.width, Screen.height, Screen.safeArea, CloverStorybookUI.Scale);
            if (!ReadTouchscreen(place)) ReadPointer(place);
        }

        bool ReadTouchscreen(CloverPhonePlaces place)
        {
            var screen = Touchscreen.current;
            if (screen == null) return false;
            var touch = screen.primaryTouch;
            var phase = touch.phase.ReadValue();
            if (phase == UnityEngine.InputSystem.TouchPhase.None) return false;
            var position = touch.position.ReadValue();
            if (phase == UnityEngine.InputSystem.TouchPhase.Began && place.AcceptsWalkTouch(Screen.width, Screen.height, position))
            {
                touchId = touch.touchId.ReadValue();
                touchOrigin = position;
            }
            if (touch.touchId.ReadValue() == touchId && (phase == UnityEngine.InputSystem.TouchPhase.Moved || phase == UnityEngine.InputSystem.TouchPhase.Stationary))
                touchMove = Vector2.ClampMagnitude((position - touchOrigin) / StickReach(), 1f);
            if (phase == UnityEngine.InputSystem.TouchPhase.Ended || phase == UnityEngine.InputSystem.TouchPhase.Canceled) touchId = -1;
            return true;
        }

        void ReadPointer(CloverPhonePlaces place)
        {
            var pointer = Pointer.current;
            if (pointer == null) return;
            var position = pointer.position.ReadValue();
            if (pointer.press.wasPressedThisFrame && place.AcceptsWalkTouch(Screen.width, Screen.height, position))
            {
                touchId = PointerId;
                touchOrigin = position;
            }
            if (touchId == PointerId && pointer.press.isPressed)
                touchMove = Vector2.ClampMagnitude((position - touchOrigin) / StickReach(), 1f);
            if (touchId == PointerId && !pointer.press.isPressed) touchId = -1;
        }

        public void Move(Vector2 input, float deltaTime)
        {
            LastMoveInput = Vector2.ClampMagnitude(input, 1);
            var forward = view ? Vector3.ProjectOnPlane(view.transform.forward, Vector3.up).normalized : Vector3.forward;
            var right = view ? Vector3.ProjectOnPlane(view.transform.right, Vector3.up).normalized : Vector3.right;
            var direction = right * LastMoveInput.x + forward * LastMoveInput.y;
            if (direction.sqrMagnitude > .01f)
            {
                direction.Normalize(); character.Move(direction * (moveSpeed * deltaTime));
                var bounded=transform.position;bounded.x=Mathf.Clamp(bounded.x,-14f,34f);bounded.z=Mathf.Clamp(bounded.z,-10f,20f);
                if((bounded-transform.position).sqrMagnitude>.0001f){character.enabled=false;transform.position=bounded;character.enabled=true;}
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(-direction), turnSpeed * deltaTime); SetAnimation("Walk");
                if (Time.unscaledTime >= nextPositionSave) { nextPositionSave = Time.unscaledTime + 2f; CloverSaveSystem.SavePlayerPosition(transform.position); }
            }
            else SetAnimation("Idle");
        }

        void SetAnimation(string state) { if (!animator || animationState == state) return; animationState = state; animator.CrossFade(state, .12f); }
        static float StickReach() { return Mathf.Max(90f, 58f * CloverStorybookUI.Scale); }
        void OnGUI()
        {
            if (touchId == -1 && CloverPhoneChrome.BlocksPlay) return;
            var scale = CloverStorybookUI.Scale;
            var ring = 58f * scale;
            var cap = 26f * scale;
            var travel = Mathf.Min(70f * scale, Mathf.Max(36f, ring - cap));
            Vector2 center;
            Vector2 knob;
            if (touchId != -1)
            {
                center = new Vector2(touchOrigin.x, Screen.height - touchOrigin.y);
                knob = center + new Vector2(touchMove.x, -touchMove.y) * travel;
            }
            else
            {
                var place = CloverPhoneChrome.Place(Screen.width, Screen.height, Screen.safeArea, scale);
                var x = place.Safe.xMin + 78f * scale;
                var y = place.Landscape ? Screen.height - place.Safe.yMin - 90f * scale : place.Dock.y - 90f * scale;
                center = knob = new Vector2(x, y);
            }
            CloverStorybookUI.Fill(new Rect(center.x - ring, center.y - ring, ring * 2f, ring * 2f), new Color(1f, .95f, .86f, touchId == -1 ? .28f : .35f));
            CloverStorybookUI.Fill(new Rect(knob.x - cap, knob.y - cap, cap * 2f, cap * 2f), new Color(.95f, .78f, .48f, .85f));
        }
    }
}
