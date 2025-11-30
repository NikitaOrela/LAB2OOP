using RPGInventoryManagement.Core.Enums;
using RPGInventoryManagement.Core.Interfaces;

namespace RPGInventoryManagement.Core.Entities
{
    public abstract class BaseGameItem : IInventoryItem
    {
        public string UniqueId { get; protected set; }
        public string DisplayName { get; protected set; }
        public ItemRarity RarityLevel { get; protected set; }
        public decimal WeightValue { get; protected set; }
        public int MaxStackCount { get; protected set; }
        public virtual bool CanBeEquipped => false;

        protected BaseGameItem(string uniqueId, string displayName, ItemRarity rarity, decimal weight, int maxStack)
        {
            UniqueId = uniqueId;
            DisplayName = displayName;
            RarityLevel = rarity;
            WeightValue = weight;
            MaxStackCount = maxStack;
        }

        public abstract string GetItemDescription();
        
        protected string GetRarityColor()
        {
            return RarityLevel switch
            {
                ItemRarity.Common => "Gray",
                ItemRarity.Uncommon => "Green",
                ItemRarity.Rare => "Blue",
                ItemRarity.Epic => "Purple",
                ItemRarity.Legendary => "Orange",
                _ => "White"
            };
        }
    }
}
