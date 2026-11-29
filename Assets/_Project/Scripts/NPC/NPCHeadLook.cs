using UnityEngine;

namespace TheLastExit
{
    public class NPCHeadLook : MonoBehaviour
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _target;
        [SerializeField] private float _maxYaw = 70f;
        [SerializeField] private float _maxPitch = 30f;
        [SerializeField] private float _range = 6f;
        [SerializeField] private float _turnSpeed = 5f;
        [SerializeField, Range(0f, 1f)] private float _neckShare = 0.4f;

        private Transform _neck;
        private Transform _head;
        private float _yaw;
        private float _pitch;
        private bool _isLooking = true;

        private void Awake()
        {
            _neck = _animator.GetBoneTransform(HumanBodyBones.Neck);
            _head = _animator.GetBoneTransform(HumanBodyBones.Head);
        }

        public void SetLooking(bool looking)
        {
            _isLooking = looking;
        }

        private void LateUpdate()
        {
            GetTargetAngles(out float targetYaw, out float targetPitch);

            float t = 1f - Mathf.Exp(-_turnSpeed * Time.deltaTime);
            _yaw = Mathf.Lerp(_yaw, targetYaw, t);
            _pitch = Mathf.Lerp(_pitch, targetPitch, t);

            Quaternion look = transform.rotation * Quaternion.Euler(_pitch, _yaw, 0f) * Quaternion.Inverse(transform.rotation);
            _neck.rotation = Quaternion.Slerp(Quaternion.identity, look, _neckShare) * _neck.rotation;
            _head.rotation = Quaternion.Slerp(Quaternion.identity, look, 1f - _neckShare) * _head.rotation;
        }

        private void GetTargetAngles(out float yaw, out float pitch)
        {
            yaw = 0f;
            pitch = 0f;

            if (!_isLooking)
                return;

            Vector3 toTarget = transform.InverseTransformDirection(_target.position - _head.position);
            if (toTarget.magnitude > _range)
                return;

            float angle = Mathf.Atan2(toTarget.x, toTarget.z) * Mathf.Rad2Deg;
            if (Mathf.Abs(angle) > _maxYaw + 40f)
                return;

            yaw = Mathf.Clamp(angle, -_maxYaw, _maxYaw);
            float flat = new Vector2(toTarget.x, toTarget.z).magnitude;
            pitch = Mathf.Clamp(-Mathf.Atan2(toTarget.y, flat) * Mathf.Rad2Deg, -_maxPitch, _maxPitch);
        }
    }
}
