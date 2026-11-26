using UnityEngine;

namespace TheLastExit
{
    public class KeyPickup : Interactable
    {
        private bool _available;

        public override bool CanInteract(PlayerController player) => _available;

        public void SetAvailable(bool available)
        {
            _available = available;
        }

        public override void Interact(PlayerController player)
        {
            _available = false;
            player.HasKey = true;

            gameObject.SetActive(false);
        }
    }
}
