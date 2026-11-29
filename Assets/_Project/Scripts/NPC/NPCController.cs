using System;
using System.Collections;
using UnityEngine;

namespace TheLastExit
{
    public class NPCController : Interactable, IWalker
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private NPCHeadLook _headLook;
        [SerializeField] private string _displayName = "Foreman";
        [SerializeField, TextArea] private string[] _lines;
        [SerializeField] private float _walkSpeed = 1.5f;
        [SerializeField] private float _turnSpeed = 240f;
        [SerializeField] private float _seatOffset = 0.08f;

        private Transform _head;
        private Vector3 _seatPosition;
        private Quaternion _seatRotation;
        private bool _talkedTo;

        public string DisplayName => _displayName;
        public string[] Lines => _lines;
        public Transform Head => _head;
        public float CurrentSpeed { get; private set; }

        public event Action<NPCController> TalkRequested;

        private void Awake()
        {
            _head = _animator.GetBoneTransform(HumanBodyBones.Head);
            _seatPosition = transform.position;
            _seatRotation = transform.rotation;
        }

        public override bool CanInteract(PlayerController player) => !_talkedTo;

        public override void Interact(PlayerController player)
        {
            _talkedTo = true;
            TalkRequested?.Invoke(this);
        }

        public void SetLooking(bool looking)
        {
            _headLook.SetLooking(looking);
        }

        public void StandAt(Transform point)
        {
            transform.SetPositionAndRotation(point.position, point.rotation);
            _animator.speed = 1f;
            _animator.Play("Idle", 0, 0f);
        }

        public void SitDown()
        {
            transform.SetPositionAndRotation(_seatPosition + Vector3.up * _seatOffset, _seatRotation);
            _animator.Play("SittingTalking", 0, 0f);
            _animator.speed = 0f;
        }

        public IEnumerator TurnTowards(Transform target)
        {
            Vector3 toTarget = target.position - transform.position;
            toTarget.y = 0f;
            Quaternion facing = Quaternion.LookRotation(toTarget);

            while (Quaternion.Angle(transform.rotation, facing) > 1f)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, _turnSpeed * 0.5f * Time.deltaTime);
                yield return null;
            }
        }

        public void StartTalking()
        {
            _animator.speed = 1f;
            _animator.CrossFadeInFixedTime("SittingTalking", 0.25f);
        }

        public IEnumerator Disapprove()
        {
            yield return PlayUntil("Disappointed", 0.85f);
        }

        public IEnumerator StandUp()
        {
            yield return PlayUntil("SitToStand", 0.95f, LowerFromSeat);
            transform.position = _seatPosition;
        }

        public IEnumerator WalkTo(params Transform[] path)
        {
            _animator.CrossFadeInFixedTime("Walk", 0.25f);

            foreach (Transform point in path)
            {
                while (true)
                {
                    Vector3 toPoint = point.position - transform.position;
                    toPoint.y = 0f;
                    if (toPoint.magnitude < 0.05f)
                        break;

                    Quaternion facing = Quaternion.LookRotation(toPoint);
                    transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, _turnSpeed * Time.deltaTime);

                    float facingAmount = Mathf.Clamp01(Vector3.Dot(transform.forward, toPoint.normalized));
                    CurrentSpeed = _walkSpeed * facingAmount;
                    transform.position = Vector3.MoveTowards(transform.position, point.position, CurrentSpeed * Time.deltaTime);
                    yield return null;
                }
            }

            CurrentSpeed = 0f;
            Quaternion endRotation = path[path.Length - 1].rotation;
            while (Quaternion.Angle(transform.rotation, endRotation) > 1f)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, endRotation, _turnSpeed * Time.deltaTime);
                yield return null;
            }

            _animator.CrossFadeInFixedTime("Idle", 0.25f);
        }

        public void Play(string animation)
        {
            _animator.speed = 1f;
            _animator.CrossFadeInFixedTime(animation, 0.15f);
        }

        private void LowerFromSeat(float animationTime)
        {
            float standing = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.3f, 0.7f, animationTime));
            transform.position = _seatPosition + Vector3.up * _seatOffset * (1f - standing);
        }

        private IEnumerator PlayUntil(string state, float endTime, Action<float> onUpdate = null)
        {
            _animator.speed = 1f;
            _animator.CrossFadeInFixedTime(state, 0.25f);

            yield return null;
            while (!IsPlaying(state))
                yield return null;

            while (IsPlaying(state))
            {
                float time = _animator.GetCurrentAnimatorStateInfo(0).normalizedTime;
                if (time >= endTime)
                    break;

                onUpdate?.Invoke(time);
                yield return null;
            }
        }

        private bool IsPlaying(string state)
        {
            return _animator.GetCurrentAnimatorStateInfo(0).IsName(state);
        }
    }
}
