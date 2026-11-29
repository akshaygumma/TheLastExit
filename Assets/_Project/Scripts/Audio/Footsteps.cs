using UnityEngine;

namespace TheLastExit
{
    [RequireComponent(typeof(AudioSource))]
    public class Footsteps : MonoBehaviour
    {
        [SerializeField] private float _minSpeed = 0.3f;
        [SerializeField] private float _referenceSpeed = 1.8f;
        [SerializeField] private float _fadeTime = 0.15f;

        private IWalker _walker;
        private AudioSource _source;
        private float _volume;

        private void Awake()
        {
            _walker = GetComponentInParent<IWalker>();
            _source = GetComponent<AudioSource>();
            _volume = _source.volume;
            _source.volume = 0f;
        }

        private void Update()
        {
            float speed = _walker.CurrentSpeed;
            bool walking = speed > _minSpeed;

            float target = walking ? _volume : 0f;
            _source.volume = Mathf.MoveTowards(_source.volume, target, _volume / _fadeTime * Time.deltaTime);

            if (walking)
            {
                _source.pitch = Mathf.Clamp(speed / _referenceSpeed, 0.8f, 1.2f);

                if (!_source.isPlaying)
                {
                    _source.Play();
                    _source.time = Random.Range(0f, _source.clip.length - 1f);
                }
            }
            else if (_source.volume <= 0f && _source.isPlaying)
            {
                _source.Stop();
            }
        }
    }
}
