using System.Collections;
using UnityEngine;

namespace TheLastExit
{
    public class KeyCabinet : MonoBehaviour
    {
        [SerializeField] private Transform _doorHinge;
        [SerializeField] private float _openAngle = -110f;
        [SerializeField] private float _openTime = 0.9f;
        [SerializeField] private Transform _focusPoint;
        [SerializeField] private KeyPickup _key;
        [SerializeField] private Light _keyLight;

        public Transform FocusPoint => _focusPoint;

        public IEnumerator Open()
        {
            _keyLight.enabled = true;

            for (float time = 0f; time < _openTime; time += Time.deltaTime)
            {
                float angle = _openAngle * BackOut(time / _openTime);
                _doorHinge.localRotation = Quaternion.Euler(0f, angle, 0f);
                yield return null;
            }

            _doorHinge.localRotation = Quaternion.Euler(0f, _openAngle, 0f);
            _key.SetAvailable(true);
        }

        private static float BackOut(float t)
        {
            const float s = 1.4f;
            t -= 1f;
            return t * t * ((s + 1f) * t + s) + 1f;
        }
    }
}
