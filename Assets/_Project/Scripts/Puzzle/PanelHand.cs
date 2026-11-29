using System;
using System.Collections;
using UnityEngine;

namespace TheLastExit
{
    [RequireComponent(typeof(Animator))]
    public class PanelHand : MonoBehaviour
    {
        [SerializeField] private float _touchTime = 0.4f;
        [SerializeField] private float _pressLength = 0.9f;

        private Animator _animator;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
        }

        public IEnumerator Press(string animation, Action onTouch)
        {
            _animator.Play(animation, 0, 0f);
            yield return new WaitForSeconds(_touchTime);
            onTouch?.Invoke();
            yield return new WaitForSeconds(_pressLength - _touchTime);
        }
    }
}
