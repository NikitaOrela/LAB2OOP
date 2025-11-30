using RPGInventoryManagement.Core.Interfaces;
using System;

namespace RPGInventoryManagement.Management.States
{
    public class OverloadedInventoryState : IInventoryState
    {
        public bool CanAddItem(IInventoryItem item, int currentWeight, int maxWeight)
        {
            return false;
        }

        public bool CanRemoveItem()
        {
            return true;
        }

        public void HandleStateChange(Management.InventoryManager manager)
        {
            Console.WriteLine("Inventory is overloaded! Movement speed decreased.");
        }
    }
}
