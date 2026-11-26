using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastExit
{
    public class InputHandler : MonoBehaviour, IInputProvider
    {
        private InputAction _move;
        private InputAction _look;
        private InputAction _point;
        private InputAction _interact;
        private InputAction _click;
        private InputAction _cancel;

        public Vector2 Move => _move.ReadValue<Vector2>();
        public Vector2 Look => _look.ReadValue<Vector2>();
        public Vector2 PointerPosition => _point.ReadValue<Vector2>();
        public bool InteractPressed => _interact.WasPressedThisFrame();
        public bool ClickPressed => _click.WasPressedThisFrame();
        public bool CancelPressed => _cancel.WasPressedThisFrame();

        private void Awake()
        {
            _move = new InputAction("Move");
            _move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");

            _look = new InputAction("Look", binding: "<Mouse>/delta");
            _point = new InputAction("Point", binding: "<Mouse>/position");
            _interact = new InputAction("Interact", binding: "<Keyboard>/e");
            _click = new InputAction("Click", binding: "<Mouse>/leftButton");
            _cancel = new InputAction("Cancel", binding: "<Keyboard>/escape");
        }

        private void OnEnable()
        {
            _move.Enable();
            _look.Enable();
            _point.Enable();
            _interact.Enable();
            _click.Enable();
            _cancel.Enable();
        }

        private void OnDisable()
        {
            _move.Disable();
            _look.Disable();
            _point.Disable();
            _interact.Disable();
            _click.Disable();
            _cancel.Disable();
        }
    }
}
