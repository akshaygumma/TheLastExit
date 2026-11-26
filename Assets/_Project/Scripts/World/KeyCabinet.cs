using UnityEngine;

namespace TheLastExit
{
    public class KeyCabinet : MonoBehaviour
    {
        [SerializeField] private Transform _doorHinge;
        [SerializeField] private float _openAngle = -110f;
        [SerializeField] private Transform _focusPoint;
        [SerializeField] private KeyPickup _key;

        public Transform FocusPoint => _focusPoint;

        public void Open()
        {
            _doorHinge.localRotation = Quaternion.Euler(0f, _openAngle, 0f);
            _key.SetAvailable(true);
        }
    }
}
