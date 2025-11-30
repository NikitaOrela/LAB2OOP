using RPGInventoryManagement.Core.Enums;
using RPGInventoryManagement.Core.Interfaces;

namespace RPGInventoryManagement.Core.Entities
{
    public class CombatWeapon : BaseGameItem, IEquipable, IEnhanceable
    {
        public EquipmentSlot AppropriateSlot { get; private set; }
        public int BaseDamage { get; private set; }
        public float AttackSpeed { get; private set; }
        public int CurrentEnhancementLevel { get; private set; }
        public int MaxEnhancementLevel { get; private set; }

        public override bool CanBeEquipped => true;

        public CombatWeapon(string uniqueId, string displayName, ItemRarity rarity, 
                           decimal weight, EquipmentSlot slot, int baseDamage, float attackSpeed) 
            : base(uniqueId, displayName, rarity, weight, 1)
        {
            AppropriateSlot = slot;
            BaseDamage = baseDamage;
            AttackSpeed = attackSpeed;
            MaxEnhancementLevel = 10;
            CurrentEnhancementLevel = 0;
        }

        public void OnEquip()
        {
            // Логика экипировки оружия
        }

        public void OnUnequip()
        {
            // Логика снятия оружия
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
            BaseDamage += (int)(BaseDamage * 0.1f * CurrentEnhancementLevel);
        }

        public override string GetItemDescription()
        {
            return $"{DisplayName} [{GetRarityColor()}]\n" +
                   $"Damage: {BaseDamage} | Speed: {AttackSpeed}\n" +
                   $"Enhancement: +{CurrentEnhancementLevel}\n" +
                   $"Slot: {AppropriateSlot}\n" +
                   $"Weight: {WeightValue}";
        }
    }
}
