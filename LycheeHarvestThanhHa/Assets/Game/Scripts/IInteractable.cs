namespace LycheeHarvest
{
    public interface IInteractable
    {
        string Prompt { get; }
        bool CanInteract(HarvestInventory inventory);
        void Interact(HarvestInventory inventory);
    }
}
