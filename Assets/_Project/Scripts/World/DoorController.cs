using UnityEngine;

namespace TheLastExit
{
    public class DoorController : Interactable
    {
        [SerializeField] private bool _isLocked;
        [SerializeField] private bool _startOpen;
        [SerializeField] private Transform _hinge;
        [SerializeField] private float _openAngle = 100f;

        private bool _isOpen;

        public override string Prompt => _isLocked ? "Unlock" : _isOpen ? "Close" : "Open";

        private void Awake()
        {
            SetOpen(_startOpen);
        }

        public override bool CanInteract(PlayerController player) => !_isLocked || player.HasKey;

        public override void Interact(PlayerController player)
        {
            if (_isLocked)
            {
                _isLocked = false;
                player.HasKey = false;
            }
            else
            {
                SetOpen(!_isOpen);
            }
        }

        private void SetOpen(bool open)
        {
            _isOpen = open;
            _hinge.localRotation = Quaternion.Euler(0f, open ? _openAngle : 0f, 0f);
        }
    }
}
