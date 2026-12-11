using UnityEngine;
using UnityEngine.InputSystem;

namespace LycheeHarvest
{
    public sealed class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private float reach = 3.2f;
        private Camera playerCamera;
        private HarvestInventory inventory;
        private HarvestHUD hud;
        private bool interactHeld;

        private void Awake()
        {
            playerCamera = GetComponentInChildren<Camera>();
            inventory = GetComponent<HarvestInventory>();
            hud = FindAnyObjectByType<HarvestHUD>();
        }

        private void Update()
        {
            IInteractable target = null;
            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out var hit, reach, ~0, QueryTriggerInteraction.Ignore))
                target = hit.collider.GetComponentInParent<IInteractable>();

            bool available = target != null && target.CanInteract(inventory);
            hud?.SetPrompt(target == null ? string.Empty : available ? target.Prompt : "Cần nguyên liệu phù hợp");
            bool pressed = Keyboard.current != null && Keyboard.current.eKey.isPressed;
            if (available && pressed && !interactHeld) target.Interact(inventory);
            interactHeld = pressed;
        }
    }
}
