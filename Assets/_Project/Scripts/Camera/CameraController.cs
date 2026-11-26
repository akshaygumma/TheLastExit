using System.Collections;
using UnityEngine;

namespace TheLastExit
{
    [RequireComponent(typeof(Camera))]
    public class CameraController : MonoBehaviour
    {
        [SerializeField] private Transform _playerHead;

        private Camera _camera;
        private Transform _focusPoint;
        private bool _isMoving;

        public Camera Camera => _camera != null ? _camera : (_camera = GetComponent<Camera>());

        private void LateUpdate()
        {
            if (_isMoving)
                return;

            Transform target = _focusPoint != null ? _focusPoint : _playerHead;
            transform.SetPositionAndRotation(target.position, target.rotation);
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
