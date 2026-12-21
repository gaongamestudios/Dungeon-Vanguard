using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace DungeonVanguard.CameraControl
{
    /// <summary>
    /// 새 Input System / 예전 Input Manager 어느 쪽이 켜져 있어도 동작하도록 감싼 임시 입력 도우미.
    /// 정식 입력 체계(Input Actions)를 만들면 이 클래스는 지운다.
    /// </summary>
    public static class InputCompat
    {
        /// <summary>WASD / 방향키 이동 입력 (-1~1).</summary>
        public static Vector2 Move()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard k = Keyboard.current;
            if (k == null) return Vector2.zero;
            float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f);
            float y = (k.wKey.isPressed || k.upArrowKey.isPressed ? 1f : 0f) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1f : 0f);
            return new Vector2(x, y);
#else
            return new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
#endif
        }

        public static bool FastModifier()
        {
#if ENABLE_INPUT_SYSTEM
            return Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
#else
            return Input.GetKey(KeyCode.LeftShift);
#endif
        }

        /// <summary>마우스 휠. 위로 굴리면 양수, 한 칸 = 1.</summary>
        public static float Scroll()
        {
#if ENABLE_INPUT_SYSTEM
            if (Mouse.current == null) return 0f;
            float y = Mouse.current.scroll.ReadValue().y;
            return Mathf.Approximately(y, 0f) ? 0f : Mathf.Sign(y);
#else
            float y = Input.mouseScrollDelta.y;
            return Mathf.Approximately(y, 0f) ? 0f : Mathf.Sign(y);
#endif
        }

        public static Vector2 PointerPosition()
        {
#if ENABLE_INPUT_SYSTEM
            return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
            return Input.mousePosition;
#endif
        }

        /// <summary>0 = 왼쪽, 1 = 오른쪽, 2 = 가운데.</summary>
        public static bool MouseHeld(int button)
        {
#if ENABLE_INPUT_SYSTEM
            Mouse m = Mouse.current;
            if (m == null) return false;
            switch (button)
            {
                case 0: return m.leftButton.isPressed;
                case 1: return m.rightButton.isPressed;
                default: return m.middleButton.isPressed;
            }
#else
            return Input.GetMouseButton(button);
#endif
        }

        /// <summary>숫자키 1~9 중 이번 프레임에 눌린 것 (없으면 0).</summary>
        public static int NumberKeyDown()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard k = Keyboard.current;
            if (k == null) return 0;
            Key[] keys = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9 };
            for (int i = 0; i < keys.Length; i++)
                if (k[keys[i]].wasPressedThisFrame) return i + 1;
            return 0;
#else
            for (int i = 1; i <= 9; i++)
                if (Input.GetKeyDown(KeyCode.Alpha0 + i)) return i;
            return 0;
#endif
        }
    }
}
