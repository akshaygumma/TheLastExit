using System.Collections;
using UnityEngine;

namespace TheLastExit
{
    public class PuzzleButton : MonoBehaviour
    {
        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

        [SerializeField] private Transform _cap;
        [SerializeField] private string _pressAnimation;
        [SerializeField] private float _pressDepth = 0.012f;
        [SerializeField] private Color _hoverColor = new Color(1f, 0.45f, 0.4f);

        [Header("Light")]
        [SerializeField] private Renderer _indicator;
        [SerializeField] private Light _light;
        [SerializeField] private Color _lightOnColor = new Color(0.3f, 1f, 0.4f);
        [SerializeField] private float _lightFadeTime = 0.25f;

        private Renderer _capRenderer;
        private Color _capColor;
        private MaterialPropertyBlock _block;

        public bool IsPressed { get; private set; }
        public string PressAnimation => _pressAnimation;

        private void Awake()
        {
            _capRenderer = _cap.GetComponent<Renderer>();
            _capColor = _capRenderer.sharedMaterial.GetColor(BaseColor);
            _block = new MaterialPropertyBlock();
        }

        public void SetHighlighted(bool highlighted)
        {
            SetColor(_capRenderer, highlighted && !IsPressed ? _hoverColor : _capColor);
        }

        public void Press()
        {
            IsPressed = true;
            SetHighlighted(false);
            StartCoroutine(PushCap());
            StartCoroutine(TurnLightOn());
        }

        private IEnumerator PushCap()
        {
            Vector3 start = _cap.localPosition;
            Vector3 end = start - new Vector3(0f, 0f, _pressDepth);

            for (float time = 0f; time < 0.08f; time += Time.deltaTime)
            {
                _cap.localPosition = Vector3.Lerp(start, end, time / 0.08f);
                yield return null;
            }
            _cap.localPosition = end;
        }

        private IEnumerator TurnLightOn()
        {
            float intensity = _light.intensity;
            Color offColor = _indicator.sharedMaterial.GetColor(BaseColor);
            _light.enabled = true;

            for (float time = 0f; time < _lightFadeTime; time += Time.deltaTime)
            {
                float t = time / _lightFadeTime;
                _light.intensity = intensity * t;
                SetColor(_indicator, Color.Lerp(offColor, _lightOnColor, t));
                yield return null;
            }

            _light.intensity = intensity;
            SetColor(_indicator, _lightOnColor);
        }

        private void SetColor(Renderer target, Color color)
        {
            _block.SetColor(BaseColor, color);
            target.SetPropertyBlock(_block);
        }
    }
}
