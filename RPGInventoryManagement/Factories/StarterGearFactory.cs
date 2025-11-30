using RPGInventoryManagement.Core.Builders;
using RPGInventoryManagement.Core.Entities;
using RPGInventoryManagement.Core.Enums;

namespace RPGInventoryManagement.Factories
{
    public class StarterGearFactory : IItemFactory
    {
        public CombatWeapon CreateWeapon()
        {
            return new WeaponConstructor("wpn_starter", "Rusty Sword")
                  .SetRarity(ItemRarity.Common)
                  .SetDamage(8)
                  .SetAttackSpeed(1.2f)
                  .SetWeight(2.5m)
                  .ForgeWeapon();
        }

        public ProtectiveArmor CreateArmor()
        {
            return new ArmorConstructor("arm_starter", "Leather Chestpiece")
                  .SetRarity(ItemRarity.Common)
                  .SetDefense(3)
                  .SetDurability(80)
                  .SetWeight(5.0m)
                  .CraftArmor();
        }

        public QuestItem CreateQuestItem()
        {
            return new QuestItem("qst_starter", "Ancient Scroll", "Deliver to the village elder", 0.5m);
        }
    }
}
