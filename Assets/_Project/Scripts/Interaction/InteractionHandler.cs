using System;
using UnityEngine;

namespace TheLastExit
{
    public class InteractionHandler : MonoBehaviour
    {
        [SerializeField] private float _range = 2f;
        [SerializeField] private LayerMask _layers = ~0;

        private IInputProvider _input;
        private PlayerController _player;
        private Interactable _current;

        public event Action<Interactable> FocusChanged;

        public void Init(IInputProvider input, PlayerController player)
        {
            _input = input;
            _player = player;
        }

        private void Update()
        {
            if (_player == null)
                return;

            SetCurrent(FindInteractable());

            if (_current != null && _input.InteractPressed)
                _current.Interact(_player);
        }

        private void OnDisable()
        {
            SetCurrent(null);
        }

        private Interactable FindInteractable()
        {
            Transform eye = _player.Head;
            if (!Physics.Raycast(eye.position, eye.forward, out RaycastHit hit, _range, _layers))
                return null;

            var interactable = hit.collider.GetComponentInParent<Interactable>();
            return interactable != null && interactable.CanInteract(_player) ? interactable : null;
        }

        private void SetCurrent(Interactable interactable)
        {
            if (interactable == _current)
                return;

            _current = interactable;
            FocusChanged?.Invoke(_current);
        }
    }
}
