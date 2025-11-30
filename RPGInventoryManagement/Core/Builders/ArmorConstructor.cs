using RPGInventoryManagement.Core.Entities;
using RPGInventoryManagement.Core.Enums;

namespace RPGInventoryManagement.Core.Builders
{
    public class ArmorConstructor
    {
        private string armorId;
        private string armorName;
        private ItemRarity armorRarity = ItemRarity.Common;
        private decimal armorWeight = 5.0m;
        private EquipmentSlot armorSlot = EquipmentSlot.Chest;
        private int defenseValue = 5;
        private int durabilityValue = 100;

        public ArmorConstructor(string id, string name)
        {
            armorId = id;
            armorName = name;
        }

        public ArmorConstructor SetRarity(ItemRarity rarity)
        {
            armorRarity = rarity;
            return this;
        }

        public ArmorConstructor SetWeight(decimal weight)
        {
            armorWeight = weight;
            return this;
        }

        public ArmorConstructor SetSlot(EquipmentSlot slot)
        {
            armorSlot = slot;
            return this;
        }

        public ArmorConstructor SetDefense(int defense)
        {
            defenseValue = defense;
            return this;
        }

        public ArmorConstructor SetDurability(int durability)
        {
            durabilityValue = durability;
            return this;
        }

        public ProtectiveArmor CraftArmor()
        {
            return new ProtectiveArmor(armorId, armorName, armorRarity, armorWeight, 
                                     armorSlot, defenseValue, durabilityValue);
        }
    }
}
