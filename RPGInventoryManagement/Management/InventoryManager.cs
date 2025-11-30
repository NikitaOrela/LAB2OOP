using System.Collections.Generic;
using System.Linq;
using RPGInventoryManagement.Core.Interfaces;
using RPGInventoryManagement.Core.Entities;
using RPGInventoryManagement.Management.States;
using RPGInventoryManagement.Management.Strategies;
using RPGInventoryManagement.Core.Enums;

namespace RPGInventoryManagement.Management
{
    public class InventoryManager
    {
        private readonly List<IInventoryItem> inventoryCollection;
        private readonly Dictionary<EquipmentSlot, IInventoryItem> equippedGear;
        private IInventoryState currentState;
        private IEnhancementApproach enhancementStrategy;
        
        public int MaxCapacity { get; private set; }
        public int CurrentWeight => inventoryCollection.Sum(item => (int)item.WeightValue);
        
        public InventoryManager(int maxCapacity)
        {
            inventoryCollection = new List<IInventoryItem>();
            equippedGear = new Dictionary<EquipmentSlot, IInventoryItem>();
            MaxCapacity = maxCapacity;
            currentState = new NormalInventoryState();
            enhancementStrategy = new StandardEnhancement();
        }

        public bool AttemptAddItem(IInventoryItem item)
        {
            if (!currentState.CanAddItem(item, CurrentWeight, MaxCapacity))
                return false;

            inventoryCollection.Add(item);
            UpdateInventoryState();
            return true;
        }

        public bool AttemptRemoveItem(string itemId)
        {
            if (!currentState.CanRemoveItem())
                return false;

            var item = inventoryCollection.FirstOrDefault(i => i.UniqueId == itemId);
            if (item != null)
            {
                inventoryCollection.Remove(item);
                UpdateInventoryState();
                return true;
            }
            return false;
        }

        public void EquipItem(string itemId)
        {
            var item = inventoryCollection.FirstOrDefault(i => i.UniqueId == itemId);
            if (item is IEquipable equipableItem)
            {
                if (equippedGear.ContainsKey(equipableItem.AppropriateSlot))
                {
                    UnequipItem(equippedGear[equipableItem.AppropriateSlot].UniqueId);
                }

                equippedGear[equipableItem.AppropriateSlot] = item;
                equipableItem.OnEquip();
            }
        }

        public void UnequipItem(string itemId)
        {
            var slot = equippedGear.FirstOrDefault(x => x.Value.UniqueId == itemId).Key;
            if (equippedGear.ContainsKey(slot))
            {
                if (equippedGear[slot] is IEquipable equipableItem)
                {
                    equipableItem.OnUnequip();
                }
                equippedGear.Remove(slot);
            }
        }

        public bool TryEnhanceItem(string itemId)
        {
            var item = inventoryCollection.FirstOrDefault(i => i.UniqueId == itemId);
            if (item is IEnhanceable enhanceableItem)
            {
                bool success = enhancementStrategy.AttemptEnhancement(
                    enhanceableItem.CurrentEnhancementLevel, 
                    enhanceableItem.MaxEnhancementLevel);

                if (success)
                {
                    enhanceableItem.TryEnhance();
                    return true;
                }
            }
            return false;
        }

        public void SetEnhancementStrategy(IEnhancementApproach strategy)
        {
            enhancementStrategy = strategy;
        }

        public IEnumerable<IInventoryItem> GetInventoryItems()
        {
            return inventoryCollection.AsReadOnly();
        }

        public IEnumerable<KeyValuePair<EquipmentSlot, IInventoryItem>> GetEquippedItems()
        {
            return equippedGear.AsEnumerable();
        }

        private void UpdateInventoryState()
        {
            var newState = CurrentWeight > MaxCapacity ? 
                new OverloadedInventoryState() : 
                new NormalInventoryState() as IInventoryState;

            if (newState.GetType() != currentState.GetType())
            {
                currentState = newState;
                currentState.HandleStateChange(this);
            }
        }

        public string GenerateInventoryReport()
        {
            return $"Inventory Status:\n" +
                   $"Items: {inventoryCollection.Count}\n" +
                   $"Weight: {CurrentWeight}/{MaxCapacity}\n" +
                   $"Equipped Items: {equippedGear.Count}\n" +
                   $"State: {currentState.GetType().Name}";
        }
    }
}
