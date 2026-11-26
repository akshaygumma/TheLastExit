using UnityEngine;

namespace TheLastExit
{
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] protected string _prompt = "Interact";

        public virtual string Prompt => _prompt;
        public virtual bool CanInteract(PlayerController player) => true;

        public abstract void Interact(PlayerController player);
    }
}
