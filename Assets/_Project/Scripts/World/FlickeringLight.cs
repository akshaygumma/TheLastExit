using UnityEngine;

namespace TheLastExit
{
    [RequireComponent(typeof(Light))]
    public class FlickeringLight : MonoBehaviour
    {
        private static readonly int EmissionColor = Shader.PropertyToID("_EmissionColor");

        [SerializeField] private bool _flickerOnStart;
        [SerializeField, Range(0f, 1f)] private float _minBrightness = 0.35f;
        [SerializeField, Range(0f, 2f)] private float _maxBrightness = 1.1f;
        [SerializeField] private float _speed = 6f;
        [SerializeField] private float _blackoutsPerSecond = 0.3f;
        [SerializeField] private Vector2 _blackoutLength = new Vector2(0.05f, 0.25f);
        [SerializeField] private Renderer _bulb;
        [SerializeField] private AudioSource _sound;

        private Light _light;
        private float _baseIntensity;
        private float _soundVolume;
        private Color _baseEmission;
        private MaterialPropertyBlock _bulbBlock;
        private float _noiseOffset;
        private float _blackoutTimer;
        private bool _flickering;

        private void Awake()
        {
            _light = GetComponent<Light>();
            _baseIntensity = _light.intensity;
            _noiseOffset = Random.value * 100f;

            if (_sound != null)
                _soundVolume = _sound.volume;

            if (_bulb != null)
            {
                _baseEmission = _bulb.sharedMaterial.GetColor(EmissionColor);
                _bulbBlock = new MaterialPropertyBlock();
            }

            if (_flickerOnStart)
                SetFlickering(true);
        }

        private void Update()
        {
            if (!_flickering)
                return;

            if (_blackoutTimer > 0f)
            {
                _blackoutTimer -= Time.deltaTime;
                SetBrightness(0f);
                return;
            }

            if (Random.value < _blackoutsPerSecond * Time.deltaTime)
                _blackoutTimer = Random.Range(_blackoutLength.x, _blackoutLength.y);

            float noise = Mathf.PerlinNoise(_noiseOffset, Time.time * _speed);
            SetBrightness(Mathf.Lerp(_minBrightness, _maxBrightness, noise));
        }

        public void SetFlickering(bool flickering)
        {
            _flickering = flickering;

            if (flickering)
            {
                PlaySound();
                return;
            }

            StopSound();
            SetBrightness(1f);
        }

        private void PlaySound()
        {
            if (_sound == null || _sound.isPlaying)
                return;

            _sound.Play();
            _sound.time = Random.Range(0f, _sound.clip.length - 0.5f);
        }

        private void StopSound()
        {
            if (_sound != null)
                _sound.Stop();
        }

        private void SetBrightness(float brightness)
        {
            _light.intensity = _baseIntensity * brightness;

            if (_sound != null)
                _sound.volume = _soundVolume * Mathf.Clamp01(brightness);

            if (_bulb == null)
                return;

            _bulbBlock.SetColor(EmissionColor, _baseEmission * brightness);
            _bulb.SetPropertyBlock(_bulbBlock);
        }
    }
}
