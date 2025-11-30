namespace RPGInventoryManagement.Management.States
{
    public interface IInventoryState
    {
        bool CanAddItem(Core.Interfaces.IInventoryItem item, int currentWeight, int maxWeight);
        bool CanRemoveItem();
        void HandleStateChange(Management.InventoryManager manager);
    }
}
