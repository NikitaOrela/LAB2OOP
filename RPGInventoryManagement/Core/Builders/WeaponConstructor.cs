using RPGInventoryManagement.Core.Entities;
using RPGInventoryManagement.Core.Enums;

namespace RPGInventoryManagement.Core.Builders
{
    public class WeaponConstructor
    {
        private string weaponId;
        private string weaponName;
        private ItemRarity weaponRarity = ItemRarity.Common;
        private decimal weaponWeight = 2.0m;
        private EquipmentSlot weaponSlot = EquipmentSlot.MainHand;
        private int baseDamage = 10;
        private float attackSpeed = 1.0f;

        public WeaponConstructor(string id, string name)
        {
            weaponId = id;
            weaponName = name;
        }

        public WeaponConstructor SetRarity(ItemRarity rarity)
        {
            weaponRarity = rarity;
            return this;
        }

        public WeaponConstructor SetWeight(decimal weight)
        {
            weaponWeight = weight;
            return this;
        }

        public WeaponConstructor SetSlot(EquipmentSlot slot)
        {
            weaponSlot = slot;
            return this;
        }

        public WeaponConstructor SetDamage(int damage)
        {
            baseDamage = damage;
            return this;
        }

        public WeaponConstructor SetAttackSpeed(float speed)
        {
            attackSpeed = speed;
            return this;
        }

        public CombatWeapon ForgeWeapon()
        {
            return new CombatWeapon(weaponId, weaponName, weaponRarity, weaponWeight, 
                                  weaponSlot, baseDamage, attackSpeed);
        }
    }
}
