using System.Collections;
using UnityEngine;

namespace TheLastExit
{
    public class CinematicController : MonoBehaviour
    {
        [SerializeField] private Animator _playerAnimator;
        [SerializeField] private PlayerBody _playerBody;
        [SerializeField] private EyeOverlay _eyes;
        [SerializeField] private FlickeringLight[] _flickerLights;

        public IEnumerator PlayWakeUp()
        {
            foreach (var light in _flickerLights)
                light.SetFlickering(true);

            _playerAnimator.Play("GettingUp", 0, 0f);
            _playerAnimator.speed = 0f;
            _playerBody.FollowHead(true, true);
            _eyes.Set(0f, 1f);

            yield return Eyes(0.5f, 1f, 1.4f, 0.8f);
            yield return Eyes(0f, 1f, 0.35f, 0.6f);
            yield return Eyes(0.75f, 0.7f, 0.9f, 0.6f);
            yield return Eyes(0f, 0.7f, 0.25f, 0.35f);
            yield return Eyes(1f, 0.35f, 0.8f, 0.2f);

            _playerAnimator.speed = 1f;
            StartCoroutine(_eyes.AnimateTo(1f, 0f, 2f));

            yield return null;
            while (_playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("GettingUp"))
                yield return null;

            _playerBody.FollowHead(false);
        }

        private IEnumerator Eyes(float open, float blur, float duration, float wait)
        {
            yield return _eyes.AnimateTo(open, blur, duration);
            yield return new WaitForSeconds(wait);
        }
    }
}
