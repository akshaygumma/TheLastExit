using UnityEngine;

namespace TheLastExit
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour, IWalker
    {
        [Header("References")]
        [SerializeField] private Transform _head;

        [Header("Movement")]
        [SerializeField] private float _walkSpeed = 1.8f;
        [SerializeField] private float _acceleration = 12f;
        [SerializeField] private float _gravity = -20f;

        [Header("Look")]
        [SerializeField] private float _mouseSensitivity = 0.1f;
        [SerializeField] private float _lookSmoothing = 25f;
        [SerializeField] private float _maxPitch = 80f;

        private IInputProvider _input;
        private CharacterController _characterController;
        private Vector3 _velocity;
        private float _yaw, _pitch, _targetYaw, _targetPitch;
        private bool _hasControl;

        public Transform Head => _head;
        public bool HasKey { get; set; }
        public float CurrentSpeed { get; private set; }

        public void Init(IInputProvider input)
        {
            _input = input;
        }

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            _yaw = _targetYaw = transform.eulerAngles.y;
        }

        private void Update()
        {
            if (_input == null)
                return;

            Vector2 move = _hasControl ? _input.Move : Vector2.zero;
            Vector2 look = _hasControl ? _input.Look : Vector2.zero;

            UpdateLook(look);
            UpdateMovement(move);
        }

        public void SetControl(bool hasControl)
        {
            _hasControl = hasControl;
        }

        public void LookAt(Vector3 direction)
        {
            direction.Normalize();
            _yaw = _targetYaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            _pitch = _targetPitch = Mathf.Clamp(-Mathf.Asin(direction.y) * Mathf.Rad2Deg, -_maxPitch, _maxPitch);
        }

        private void UpdateLook(Vector2 look)
        {
            _targetYaw += look.x * _mouseSensitivity;
            _targetPitch = Mathf.Clamp(_targetPitch - look.y * _mouseSensitivity, -_maxPitch, _maxPitch);

            float t = 1f - Mathf.Exp(-_lookSmoothing * Time.deltaTime);
            _yaw = Mathf.Lerp(_yaw, _targetYaw, t);
            _pitch = Mathf.Lerp(_pitch, _targetPitch, t);

            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);
            _head.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }

        private void UpdateMovement(Vector2 move)
        {
            Vector3 target = (transform.right * move.x + transform.forward * move.y) * _walkSpeed;
            Vector3 horizontal = new Vector3(_velocity.x, 0f, _velocity.z);
            horizontal = Vector3.MoveTowards(horizontal, target, _acceleration * Time.deltaTime);

            float vertical = _characterController.isGrounded ? -2f : _velocity.y + _gravity * Time.deltaTime;

            _velocity = new Vector3(horizontal.x, vertical, horizontal.z);
            _characterController.Move(_velocity * Time.deltaTime);

            CurrentSpeed = horizontal.magnitude;
        }
    }
}
