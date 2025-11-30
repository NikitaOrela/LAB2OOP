using RPGInventoryManagement.Core.Interfaces;

namespace RPGInventoryManagement.Management.States
{
    public class NormalInventoryState : IInventoryState
    {
        public bool CanAddItem(IInventoryItem item, int currentWeight, int maxWeight)
        {
            return currentWeight + (int)item.WeightValue <= maxWeight;
        }

        public bool CanRemoveItem()
        {
            return true;
        }

        public void HandleStateChange(Management.InventoryManager manager)
        {
            // Нормальное состояние - ничего не делаем
        }
    }
}
