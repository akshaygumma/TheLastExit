using System.Collections;
using TMPro;
using UnityEngine;

namespace TheLastExit
{
    public class UIController : MonoBehaviour
    {
        [Header("Prompt")]
        [SerializeField] private GameObject _promptRoot;
        [SerializeField] private TMP_Text _promptText;

        [Header("Subtitles")]
        [SerializeField] private GameObject _subtitleRoot;
        [SerializeField] private TMP_Text _speakerText;
        [SerializeField] private TMP_Text _subtitleText;
        [SerializeField] private float _charactersPerSecond = 35f;
        [SerializeField] private float _punctuationPause = 0.2f;

        private void Awake()
        {
            HidePrompt();
            HideSubtitle();
        }

        public void ShowPrompt(string text)
        {
            _promptText.text = "[E] " + text;
            _promptRoot.SetActive(true);
        }

        public void HidePrompt()
        {
            _promptRoot.SetActive(false);
        }

        public void ShowSkipHint()
        {
            _promptText.text = "[Space] Skip";
            _promptRoot.SetActive(true);
        }

        public IEnumerator TypeSubtitle(string speaker, string line)
        {
            _subtitleRoot.SetActive(true);
            _speakerText.text = speaker;
            _subtitleText.text = line;
            _subtitleText.maxVisibleCharacters = 0;

            for (int i = 0; i < line.Length; i++)
            {
                _subtitleText.maxVisibleCharacters = i + 1;

                float delay = 1f / _charactersPerSecond;
                if (".,!?".IndexOf(line[i]) >= 0)
                    delay += _punctuationPause;

                yield return new WaitForSeconds(delay);
            }
        }

        public void HideSubtitle()
        {
            _subtitleRoot.SetActive(false);
        }
    }
}
