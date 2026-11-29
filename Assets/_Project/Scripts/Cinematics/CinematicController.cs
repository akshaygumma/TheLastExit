using System.Collections;
using UnityEngine;

namespace TheLastExit
{
    public class CinematicController : MonoBehaviour
    {
        [Header("Wake Up")]
        [SerializeField] private Animator _playerAnimator;
        [SerializeField] private PlayerBody _playerBody;
        [SerializeField] private Transform _playerEye;
        [SerializeField] private EyeOverlay _eyes;
        [SerializeField] private FlickeringLight[] _flickerLights;

        [Header("NPC")]
        [SerializeField] private NPCController _npc;
        [SerializeField] private Transform _npcDoorSpot;
        [SerializeField] private DoorController _mainDoor;

        [Header("Dialogue")]
        [SerializeField] private UIController _ui;
        [SerializeField] private float _lineHoldTime = 1.5f;
        [SerializeField] private Transform _npcDoorway;
        [SerializeField] private Transform _npcExitPoint;
        [SerializeField] private DoorController _exitDoor;

        private IInputProvider _input;
        private bool _inDialogue;
        private bool _skipRequested;

        public void Init(IInputProvider input)
        {
            _input = input;
        }

        private void Update()
        {
            if (_inDialogue && _input.SkipPressed)
                _skipRequested = true;
        }

        public IEnumerator PlayWakeUp()
        {
            foreach (var light in _flickerLights)
                light.SetFlickering(true);

            _mainDoor.OpenInstantly();
            _npc.StandAt(_npcDoorSpot);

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

            bool doorClosing = false;
            yield return null;
            while (_playerAnimator.GetCurrentAnimatorStateInfo(0).IsName("GettingUp"))
            {
                if (!doorClosing && IsLookingAhead())
                {
                    doorClosing = true;
                    StartCoroutine(NPCClosesDoor());
                }
                yield return null;
            }

            if (!doorClosing)
                StartCoroutine(NPCClosesDoor());

            _playerBody.FollowHead(false);
        }

        public IEnumerator PlayDialogue(NPCController npc)
        {
            _inDialogue = true;
            _skipRequested = false;
            _ui.ShowSkipHint();
            npc.SetLooking(true);
            yield return npc.TurnTowards(_playerEye);
            npc.StartTalking();

            foreach (string line in npc.Lines)
            {
                IEnumerator typing = _ui.TypeSubtitle(npc.DisplayName, line);
                while (!_skipRequested && typing.MoveNext())
                    yield return typing.Current;

                for (float time = 0f; time < _lineHoldTime && !_skipRequested; time += Time.deltaTime)
                    yield return null;

                if (_skipRequested)
                    break;
            }

            _inDialogue = false;
            _ui.HideSubtitle();
            _ui.HidePrompt();
            npc.SetLooking(false);

            if (!_skipRequested)
                yield return npc.Disapprove();

            yield return npc.StandUp();
            yield return npc.WalkTo(_npcDoorway, _npcExitPoint);
            npc.Play("CloseExitDoor");
            yield return _exitDoor.Close();

            _exitDoor.Lock();
            npc.gameObject.SetActive(false);
        }

        private IEnumerator NPCClosesDoor()
        {
            _npc.Play("CloseMainDoor");
            yield return _mainDoor.Close();
            _npc.SitDown();
        }

        private bool IsLookingAhead()
        {
            return Mathf.Abs(_playerEye.forward.y) < 0.25f;
        }

        private IEnumerator Eyes(float open, float blur, float duration, float wait)
        {
            yield return _eyes.AnimateTo(open, blur, duration);
            yield return new WaitForSeconds(wait);
        }
    }
}
