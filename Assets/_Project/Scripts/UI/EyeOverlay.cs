using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

namespace TheLastExit
{
    public class EyeOverlay : MonoBehaviour
    {
        [SerializeField] private RectTransform _topLid;
        [SerializeField] private RectTransform _bottomLid;
        [SerializeField] private Volume _blurVolume;
        [SerializeField] private float _lidSize = 0.7f;
        [SerializeField] private float _closedOverlap = 0.3f;

        private float _open = 1f;
        private float _blur;

        public void Set(float open, float blur)
        {
            _open = open;
            _blur = blur;

            float topEdge = Mathf.Lerp(_closedOverlap, 1f, open);
            _topLid.anchorMin = new Vector2(0f, topEdge);
            _topLid.anchorMax = new Vector2(1f, topEdge + _lidSize);

            float bottomEdge = Mathf.Lerp(1f - _closedOverlap, 0f, open);
            _bottomLid.anchorMin = new Vector2(0f, bottomEdge - _lidSize);
            _bottomLid.anchorMax = new Vector2(1f, bottomEdge);

            _blurVolume.weight = blur;
        }

        public IEnumerator AnimateTo(float open, float blur, float duration)
        {
            float startOpen = _open;
            float startBlur = _blur;

            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                float t = Mathf.SmoothStep(0f, 1f, time / duration);
                Set(Mathf.Lerp(startOpen, open, t), Mathf.Lerp(startBlur, blur, t));
                yield return null;
            }

            Set(open, blur);
        }
    }
}
