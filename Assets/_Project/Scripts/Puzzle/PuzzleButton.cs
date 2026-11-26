using UnityEngine;

namespace TheLastExit
{
    public class PuzzleButton : MonoBehaviour
    {
        [SerializeField] private Transform _cap;
        [SerializeField] private float _pressDepth = 0.01f;

        public bool IsPressed { get; private set; }

        public void Press()
        {
            IsPressed = true;
            _cap.localPosition -= new Vector3(0f, 0f, _pressDepth);
        }
    }
}
