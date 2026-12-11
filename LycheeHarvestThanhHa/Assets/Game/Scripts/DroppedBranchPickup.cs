using UnityEngine;

namespace LycheeHarvest
{
    public sealed class DroppedBranchPickup : MonoBehaviour, IInteractable
    {
        public string Prompt => "E — Nhặt cành vải";
        public bool CanInteract(HarvestInventory inventory) => true;
        public void Interact(HarvestInventory inventory)
        {
            inventory.AddBranch();
            Destroy(gameObject);
        }
    }
}
