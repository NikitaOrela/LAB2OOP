using RPGInventoryManagement.Core.Enums;

namespace RPGInventoryManagement.Core.Interfaces
{
    public interface IInventoryItem
    {
        string UniqueId { get; }
        string DisplayName { get; }
        ItemRarity RarityLevel { get; }
        decimal WeightValue { get; }
        int MaxStackCount { get; }
        bool CanBeEquipped { get; }
        
        string GetItemDescription();
    }
}
