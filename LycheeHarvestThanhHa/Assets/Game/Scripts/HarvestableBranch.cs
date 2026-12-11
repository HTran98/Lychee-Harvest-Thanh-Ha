using UnityEngine;

namespace LycheeHarvest
{
    public sealed class HarvestableBranch : MonoBehaviour, IInteractable
    {
        public string Prompt => "E — Bẻ cành vải";
        public bool CanInteract(HarvestInventory inventory) => isActiveAndEnabled;
        public void Interact(HarvestInventory inventory)
        {
            inventory.AddBranch();
            gameObject.SetActive(false);
        }
    }
}
