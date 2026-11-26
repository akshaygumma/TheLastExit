using UnityEngine;

namespace TheLastExit
{
    [RequireComponent(typeof(AudioSource))]
    public class PlayerFootsteps : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private AudioClip[] _clips;
        [SerializeField] private float _stepLength = 1f;
        [SerializeField] private float _minSpeed = 0.3f;
        [SerializeField] private Vector2 _pitch = new Vector2(0.9f, 1.1f);
        [SerializeField] private Vector2 _volume = new Vector2(0.6f, 0.9f);

        private AudioSource _source;
        private float _distance;
        private int _lastClip = -1;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();
        }

        private void Update()
        {
            float speed = _player.CurrentSpeed;

            if (speed < _minSpeed)
            {
                _distance = _stepLength * 0.6f;
                return;
            }

            _distance += speed * Time.deltaTime;
            if (_distance >= _stepLength)
            {
                _distance -= _stepLength;
                PlayStep();
            }
        }

        private void PlayStep()
        {
            if (_clips == null || _clips.Length == 0)
                return;

            int index = Random.Range(0, _clips.Length);
            if (_clips.Length > 1 && index == _lastClip)
                index = (index + 1) % _clips.Length;
            _lastClip = index;

            _source.pitch = Random.Range(_pitch.x, _pitch.y);
            _source.PlayOneShot(_clips[index], Random.Range(_volume.x, _volume.y));
        }
    }
}
