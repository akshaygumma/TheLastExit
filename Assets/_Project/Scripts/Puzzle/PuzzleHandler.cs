using System;
using System.Collections;
using UnityEngine;

namespace TheLastExit
{
    public class PuzzleHandler : Interactable
    {
        [SerializeField] private Transform _cameraPoint;
        [SerializeField] private PuzzleButton[] _buttons;
        [SerializeField] private PanelHand _hand;
        [SerializeField] private float _clickDistance = 3f;
        [SerializeField] private float _solvedDelay = 0.6f;

        private IInputProvider _input;
        private Camera _camera;
        private PuzzleButton _hovered;
        private bool _isActive;
        private bool _isBusy;
        private bool _isSolved;

        public Transform CameraPoint => _cameraPoint;

        public event Action EnterRequested;
        public event Action ExitRequested;
        public event Action Solved;

        public void Init(IInputProvider input, Camera camera)
        {
            _input = input;
            _camera = camera;
        }

        public override bool CanInteract(PlayerController player) => !_isSolved && !_isActive;

        public override void Interact(PlayerController player)
        {
            EnterRequested?.Invoke();
        }

        public void Begin()
        {
            _isActive = true;
            _hand.gameObject.SetActive(true);
        }

        public void End()
        {
            _isActive = false;
            SetHovered(null);
            _hand.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!_isActive || _isBusy)
                return;

            SetHovered(ButtonUnderMouse());

            if (_input.CancelPressed)
                ExitRequested?.Invoke();
            else if (_input.ClickPressed && _hovered != null)
                StartCoroutine(PressRoutine(_hovered));
        }

        private PuzzleButton ButtonUnderMouse()
        {
            Ray ray = _camera.ScreenPointToRay(_input.PointerPosition);
            if (!Physics.Raycast(ray, out RaycastHit hit, _clickDistance))
                return null;

            var button = hit.collider.GetComponentInParent<PuzzleButton>();
            return button != null && !button.IsPressed ? button : null;
        }

        private void SetHovered(PuzzleButton button)
        {
            if (button == _hovered)
                return;

            if (_hovered != null)
                _hovered.SetHighlighted(false);

            _hovered = button;

            if (_hovered != null)
                _hovered.SetHighlighted(true);
        }

        private IEnumerator PressRoutine(PuzzleButton button)
        {
            _isBusy = true;
            SetHovered(null);

            yield return _hand.Press(button.PressAnimation, button.Press);

            _isBusy = false;

            if (AllPressed())
            {
                _isSolved = true;
                _isActive = false;
                yield return new WaitForSeconds(_solvedDelay);
                Solved?.Invoke();
            }
        }

        private bool AllPressed()
        {
            foreach (var button in _buttons)
                if (!button.IsPressed)
                    return false;
            return true;
        }
    }
}
