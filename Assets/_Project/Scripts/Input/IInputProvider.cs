using UnityEngine;

namespace TheLastExit
{
    public interface IInputProvider
    {
        Vector2 Move { get; }
        Vector2 Look { get; }
        Vector2 PointerPosition { get; }
        bool InteractPressed { get; }
        bool ClickPressed { get; }
        bool CancelPressed { get; }
        bool SkipPressed { get; }
    }
}
