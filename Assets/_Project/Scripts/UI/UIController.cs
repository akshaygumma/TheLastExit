using TMPro;
using UnityEngine;

namespace TheLastExit
{
    public class UIController : MonoBehaviour
    {
        [SerializeField] private GameObject _promptRoot;
        [SerializeField] private TMP_Text _promptText;

        private void Awake()
        {
            HidePrompt();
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
    }
}
