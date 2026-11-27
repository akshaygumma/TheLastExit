using UnityEngine;

namespace TheLastExit
{
    [DefaultExecutionOrder(-50)]
    public class PlayerBody : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private Animator _animator;
        [SerializeField] private Transform _eye;
        [SerializeField] private Vector3 _eyeOffset = new Vector3(0f, 0.1f, 0.12f);

        private Transform _headBone;
        private Renderer[] _renderers;
        private bool _followHead;
        private float _followAmount;

        private void Awake()
        {
            _headBone = _animator.GetBoneTransform(HumanBodyBones.Head);
            _renderers = _animator.GetComponentsInChildren<Renderer>();
        }

        public void SetVisible(bool visible)
        {
            foreach (var bodyRenderer in _renderers)
                bodyRenderer.enabled = visible;
        }

        private void Update()
        {
            _animator.SetFloat("Speed", _player.CurrentSpeed, 0.1f, Time.deltaTime);
        }

        private void LateUpdate()
        {
            _followAmount = Mathf.MoveTowards(_followAmount, _followHead ? 1f : 0f, 2f * Time.deltaTime);

            Vector3 eyeOnBody = _headBone.position + transform.rotation * _eyeOffset;
            Vector3 eyeOnHead = _headBone.position + _headBone.rotation * _eyeOffset;

            _eye.position = Vector3.Lerp(eyeOnBody, eyeOnHead, _followAmount);
            _eye.rotation = Quaternion.Slerp(_eye.rotation, _headBone.rotation, _followAmount);

            _headBone.localScale = Vector3.zero;
        }

        public void FollowHead(bool follow, bool instant = false)
        {
            _followHead = follow;
            if (instant)
                _followAmount = follow ? 1f : 0f;
        }
    }
}
