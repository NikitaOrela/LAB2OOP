using RPGInventoryManagement.Core.Enums;
using RPGInventoryManagement.Core.Interfaces;

namespace RPGInventoryManagement.Core.Entities
{
    public class ProtectiveArmor : BaseGameItem, IEquipable, IEnhanceable
    {
        public EquipmentSlot AppropriateSlot { get; private set; }
        public int DefenseRating { get; private set; }
        public int Durability { get; private set; }
        public int MaxDurability { get; private set; }
        public int CurrentEnhancementLevel { get; private set; }
        public int MaxEnhancementLevel { get; private set; }

        public override bool CanBeEquipped => true;

        public ProtectiveArmor(string uniqueId, string displayName, ItemRarity rarity, 
                              decimal weight, EquipmentSlot slot, int defense, int durability) 
            : base(uniqueId, displayName, rarity, weight, 1)
        {
            AppropriateSlot = slot;
            DefenseRating = defense;
            MaxDurability = durability;
            Durability = durability;
            MaxEnhancementLevel = 8;
            CurrentEnhancementLevel = 0;
        }

        public void OnEquip()
        {
            // Логика экипировки брони
        }

        public void OnUnequip()
        {
            // Логика снятия брони
        }

        public bool TryEnhance()
        {
            if (CurrentEnhancementLevel >= MaxEnhancementLevel)
                return false;

            CurrentEnhancementLevel++;
            ApplyEnhancementBonus();
            return true;
        }

        public void ApplyEnhancementBonus()
        {
            DefenseRating += (int)(DefenseRating * 0.15f * CurrentEnhancementLevel);
        }

        public void Repair()
        {
            Durability = MaxDurability;
        }

        public override string GetItemDescription()
        {
            return $"{DisplayName} [{GetRarityColor()}]\n" +
                   $"Defense: {DefenseRating} | Durability: {Durability}/{MaxDurability}\n" +
                   $"Enhancement: +{CurrentEnhancementLevel}\n" +
                   $"Slot: {AppropriateSlot}\n" +
                   $"Weight: {WeightValue}";
        }
    }
}
