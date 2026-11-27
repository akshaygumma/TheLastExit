using System.Collections;
using UnityEngine;

namespace TheLastExit
{
    public class DoorController : Interactable
    {
        [SerializeField] private bool _isLocked;
        [SerializeField] private bool _startOpen;
        [SerializeField] private Transform _hinge;
        [SerializeField] private float _openAngle = 100f;
        [SerializeField] private float _openTime = 1.2f;

        [Header("Lock")]
        [SerializeField] private Transform _key;
        [SerializeField] private Transform _keyInserted;

        private bool _isOpen;
        private bool _isBusy;
        private float _angle;

        public override string Prompt => _isLocked ? "Unlock" : _isOpen ? "Close" : "Open";

        private void Awake()
        {
            _isOpen = _startOpen;
            SetAngle(_isOpen ? _openAngle : 0f);
        }

        public override bool CanInteract(PlayerController player) => !_isBusy && (!_isLocked || player.HasKey);

        public override void Interact(PlayerController player)
        {
            if (_isLocked)
                StartCoroutine(Unlock(player));
            else
                StartCoroutine(Swing(!_isOpen));
        }

        private IEnumerator Unlock(PlayerController player)
        {
            _isBusy = true;
            player.HasKey = false;
            _key.gameObject.SetActive(true);

            Vector3 startPosition = _key.localPosition;
            for (float time = 0f; time < 0.4f; time += Time.deltaTime)
            {
                _key.localPosition = Vector3.Lerp(startPosition, _keyInserted.localPosition, Mathf.SmoothStep(0f, 1f, time / 0.4f));
                yield return null;
            }
            _key.localPosition = _keyInserted.localPosition;

            Quaternion startRotation = _key.localRotation;
            Quaternion turned = startRotation * Quaternion.Euler(0f, 0f, 90f);
            for (float time = 0f; time < 0.35f; time += Time.deltaTime)
            {
                _key.localRotation = Quaternion.Slerp(startRotation, turned, Mathf.SmoothStep(0f, 1f, time / 0.35f));
                yield return null;
            }
            _key.localRotation = turned;

            yield return new WaitForSeconds(0.2f);
            _isLocked = false;
            _isBusy = false;
        }

        private IEnumerator Swing(bool open)
        {
            _isBusy = true;

            float from = _angle;
            float to = open ? _openAngle : 0f;

            for (float time = 0f; time < _openTime; time += Time.deltaTime)
            {
                SetAngle(Mathf.Lerp(from, to, Mathf.SmoothStep(0f, 1f, time / _openTime)));
                yield return null;
            }

            SetAngle(to);
            _isOpen = open;
            _isBusy = false;
        }

        private void SetAngle(float angle)
        {
            _angle = angle;
            _hinge.localRotation = Quaternion.Euler(0f, angle, 0f);
        }
    }
}
