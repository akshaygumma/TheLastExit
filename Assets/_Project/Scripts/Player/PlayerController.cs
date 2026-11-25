using UnityEngine;
using UnityEngine.InputSystem;

namespace TheLastExit
{
    // Basic first person controller: WASD movement, mouse look, idle/walk animation.
    // The camera sits on the character's eyes and the head mesh is hidden so we don't see inside it.
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        private static readonly int SpeedParam = Animator.StringToHash("Speed");

        [Header("References")]
        [SerializeField] private Transform _head;          // eye point, pitch rotates this
        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _cameraTransform; // uses Camera.main if empty

        [Header("Movement")]
        [SerializeField] private float _walkSpeed = 1.8f;
        [SerializeField] private float _acceleration = 10f;
        [SerializeField] private float _gravity = -20f;

        [Header("Look")]
        [SerializeField] private float _mouseSensitivity = 0.1f;
        [SerializeField] private float _lookSmoothing = 25f;
        [SerializeField] private float _maxPitch = 80f;

        [Header("Body")]
        [SerializeField] private Vector3 _eyeOffset = new Vector3(0f, 0.1f, 0.12f);  // from the head bone
        [SerializeField] private float _animationDamping = 0.1f;

        private CharacterController _characterController;
        private Transform _headBone;
        private Vector3 _velocity;
        private float _yaw, _pitch, _targetYaw, _targetPitch;

        private InputAction _moveAction;
        private InputAction _lookAction;

        private void Awake()
        {
            _characterController = GetComponent<CharacterController>();
            _yaw = _targetYaw = transform.eulerAngles.y;

            if (_cameraTransform == null && Camera.main != null)
                _cameraTransform = Camera.main.transform;

            if (_animator != null)
                _headBone = _animator.GetBoneTransform(HumanBodyBones.Head);

            _moveAction = new InputAction("Move");
            _moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            _lookAction = new InputAction("Look", binding: "<Mouse>/delta");
        }

        private void OnEnable()
        {
            _moveAction.Enable();
            _lookAction.Enable();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void OnDisable()
        {
            _moveAction.Disable();
            _lookAction.Disable();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Update()
        {
            UpdateLook(_lookAction.ReadValue<Vector2>());
            UpdateMovement(_moveAction.ReadValue<Vector2>());
        }

        private void LateUpdate()
        {
            // animation has been applied by now - put the eyes on the animated head
            if (_headBone != null)
            {
                _head.position = _headBone.position + transform.rotation * _eyeOffset;
                _headBone.localScale = Vector3.one * 0.0001f;
            }

            if (_cameraTransform != null)
                _cameraTransform.SetPositionAndRotation(_head.position, _head.rotation);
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

            if (_animator != null)
                _animator.SetFloat(SpeedParam, horizontal.magnitude, _animationDamping, Time.deltaTime);
        }
    }
}
