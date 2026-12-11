using UnityEngine;

namespace LycheeHarvest
{
    public enum WorkStationType { StripLeaves, Pack, Sell }

    public sealed class HarvestWorkStation : MonoBehaviour, IInteractable
    {
        [SerializeField] private WorkStationType stationType;
        public WorkStationType StationType { get => stationType; set => stationType = value; }
        public string Prompt => stationType switch
        {
            WorkStationType.StripLeaves => "E — Loại bỏ lá",
            WorkStationType.Pack => "E — Đóng gói",
            _ => "E — Bán thùng vải"
        };
        public bool CanInteract(HarvestInventory inventory) => stationType switch
        {
            WorkStationType.StripLeaves => inventory.Branches > 0,
            WorkStationType.Pack => inventory.CleanBranches > 0,
            _ => inventory.Boxes > 0
        };
        public void Interact(HarvestInventory inventory)
        {
            if (stationType == WorkStationType.StripLeaves) inventory.StripLeaves();
            else if (stationType == WorkStationType.Pack) inventory.Pack();
            else inventory.Sell();
        }
    }
}
