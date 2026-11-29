using System.Collections;
using UnityEngine;

namespace TheLastExit
{
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Transform _playerHead;

        [Header("Look At")]
        [SerializeField] private float _lookBlendTime = 0.8f;
        [SerializeField] private float _lookSensitivity = 0.05f;
        [SerializeField] private Vector2 _maxLookOffset = new Vector2(15f, 8f);
        [SerializeField] private float _returnDelay = 0.4f;
        [SerializeField] private float _returnSpeed = 3f;

        private IInputProvider _input;
        private Camera _camera;
        private Transform _focusPoint;
        private bool _isMoving;

        private Transform _lookTarget;
        private Quaternion _lookRotation;
        private Vector2 _lookOffset;
        private float _lookBlend;
        private float _idleTime;

        public Camera Camera
        {
            get
            {
                if (_camera == null)
                    _camera = GetComponent<Camera>();
                return _camera;
            }
        }

        public void Init(IInputProvider input)
        {
            _input = input;
        }

        private void LateUpdate()
        {
            if (_isMoving)
                return;

            Transform target = _focusPoint != null ? _focusPoint : _playerHead;
            Quaternion rotation = target.rotation;

            UpdateLookAt(target.position);
            if (_lookBlend > 0f)
                rotation = Quaternion.Slerp(rotation, _lookRotation, Mathf.SmoothStep(0f, 1f, _lookBlend));

            transform.SetPositionAndRotation(target.position, rotation);
        }

        public IEnumerator FocusOn(Transform point, float duration)
        {
            yield return MoveTo(point, duration);
            _focusPoint = point;
        }

        public IEnumerator ReturnToPlayer(float duration)
        {
            _focusPoint = null;
            yield return MoveTo(_playerHead, duration);
        }

        public void LookAt(Transform target)
        {
            _lookTarget = target;
            _lookOffset = Vector2.zero;
            _idleTime = 0f;
        }

        public void StopLookAt()
        {
            _lookTarget = null;
        }

        private void UpdateLookAt(Vector3 position)
        {
            float blendTarget = _lookTarget != null ? 1f : 0f;
            _lookBlend = Mathf.MoveTowards(_lookBlend, blendTarget, Time.deltaTime / _lookBlendTime);

            if (_lookTarget == null)
                return;

            Vector2 input = _input.Look * _lookSensitivity;
            if (input.sqrMagnitude > 0.0001f)
            {
                _idleTime = 0f;
                _lookOffset += input;
            }
            else
            {
                _idleTime += Time.deltaTime;
                if (_idleTime > _returnDelay)
                    _lookOffset = Vector2.Lerp(_lookOffset, Vector2.zero, 1f - Mathf.Exp(-_returnSpeed * Time.deltaTime));
            }

            _lookOffset.x = Mathf.Clamp(_lookOffset.x, -_maxLookOffset.x, _maxLookOffset.x);
            _lookOffset.y = Mathf.Clamp(_lookOffset.y, -_maxLookOffset.y, _maxLookOffset.y);

            Quaternion toTarget = Quaternion.LookRotation(_lookTarget.position - position);
            _lookRotation = toTarget * Quaternion.Euler(-_lookOffset.y, _lookOffset.x, 0f);
        }

        private IEnumerator MoveTo(Transform target, float duration)
        {
            _isMoving = true;

            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;
            float time = 0f;

            while (time < duration)
            {
                time += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, time / duration);
                transform.SetPositionAndRotation(
                    Vector3.Lerp(startPos, target.position, t),
                    Quaternion.Slerp(startRot, target.rotation, t));
                yield return null;
            }

            _isMoving = false;
        }
    }
}
