using System.Collections;
using UnityEngine;

namespace TheLastExit
{
    public enum GameState
    {
        Cinematic,
        Gameplay,
        Puzzle
    }

    [DefaultExecutionOrder(-100)]
    public class GameController : MonoBehaviour
    {
        [Header("Systems")]
        [SerializeField] private InputHandler _input;
        [SerializeField] private PlayerController _player;
        [SerializeField] private PlayerBody _playerBody;
        [SerializeField] private CameraController _camera;
        [SerializeField] private InteractionHandler _interaction;
        [SerializeField] private UIController _ui;
        [SerializeField] private CinematicController _cinematics;

        [Header("Level")]
        [SerializeField] private PuzzleHandler _puzzle;
        [SerializeField] private KeyCabinet _keyCabinet;

        [Header("Settings")]
        [SerializeField] private bool _playIntro = true;
        [SerializeField] private float _cameraMoveTime = 0.8f;
        [SerializeField] private float _cabinetHoldTime = 0.5f;

        private void Awake()
        {
            _player.Init(_input);
            _interaction.Init(_input, _player);
            _puzzle.Init(_input, _camera.Camera);
        }

        private void OnEnable()
        {
            _interaction.FocusChanged += OnFocusChanged;
            _puzzle.EnterRequested += OnPuzzleEnterRequested;
            _puzzle.ExitRequested += OnPuzzleExitRequested;
            _puzzle.Solved += OnPuzzleSolved;
        }

        private void OnDisable()
        {
            _interaction.FocusChanged -= OnFocusChanged;
            _puzzle.EnterRequested -= OnPuzzleEnterRequested;
            _puzzle.ExitRequested -= OnPuzzleExitRequested;
            _puzzle.Solved -= OnPuzzleSolved;
        }

        private void Start()
        {
            if (_playIntro)
                StartCoroutine(IntroRoutine());
            else
                SetState(GameState.Gameplay);
        }

        public void SetState(GameState state)
        {
            bool gameplay = state == GameState.Gameplay;
            _player.SetControl(gameplay);
            _interaction.enabled = gameplay;

            bool showCursor = state == GameState.Puzzle;
            Cursor.lockState = showCursor ? CursorLockMode.Confined : CursorLockMode.Locked;
            Cursor.visible = showCursor;
        }

        private IEnumerator IntroRoutine()
        {
            SetState(GameState.Cinematic);
            yield return _cinematics.PlayWakeUp();
            SetState(GameState.Gameplay);
        }

        private void OnFocusChanged(Interactable interactable)
        {
            if (interactable != null)
                _ui.ShowPrompt(interactable.Prompt);
            else
                _ui.HidePrompt();
        }

        private void OnPuzzleEnterRequested() => StartCoroutine(EnterPuzzleRoutine());
        private void OnPuzzleExitRequested() => StartCoroutine(ExitPuzzleRoutine());
        private void OnPuzzleSolved() => StartCoroutine(PuzzleSolvedRoutine());

        private IEnumerator EnterPuzzleRoutine()
        {
            SetState(GameState.Cinematic);
            _playerBody.SetVisible(false);
            yield return _camera.FocusOn(_puzzle.CameraPoint, _cameraMoveTime);
            SetState(GameState.Puzzle);
            _puzzle.Begin();
        }

        private IEnumerator ExitPuzzleRoutine()
        {
            _puzzle.End();
            SetState(GameState.Cinematic);
            yield return _camera.ReturnToPlayer(_cameraMoveTime);
            _playerBody.SetVisible(true);
            SetState(GameState.Gameplay);
        }

        private IEnumerator PuzzleSolvedRoutine()
        {
            _puzzle.End();
            SetState(GameState.Cinematic);

            yield return _camera.FocusOn(_keyCabinet.FocusPoint, _cameraMoveTime);
            yield return _keyCabinet.Open();
            yield return new WaitForSeconds(_cabinetHoldTime);
            yield return _camera.ReturnToPlayer(_cameraMoveTime);
            _playerBody.SetVisible(true);

            SetState(GameState.Gameplay);
        }
    }
}
