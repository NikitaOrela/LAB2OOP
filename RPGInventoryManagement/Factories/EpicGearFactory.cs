using RPGInventoryManagement.Core.Builders;
using RPGInventoryManagement.Core.Entities;
using RPGInventoryManagement.Core.Enums;

namespace RPGInventoryManagement.Factories
{
    public class EpicGearFactory : IItemFactory
    {
        public CombatWeapon CreateWeapon()
        {
            return new WeaponConstructor("wpn_epic", "Dragon Slayer")
                  .SetRarity(ItemRarity.Epic)
                  .SetDamage(45)
                  .SetAttackSpeed(0.9f)
                  .SetWeight(8.0m)
                  .ForgeWeapon();
        }

        public ProtectiveArmor CreateArmor()
        {
            return new ArmorConstructor("arm_epic", "Dragon Scale Armor")
                  .SetRarity(ItemRarity.Epic)
                  .SetDefense(25)
                  .SetDurability(200)
                  .SetWeight(12.0m)
                  .CraftArmor();
        }

        public QuestItem CreateQuestItem()
        {
            return new QuestItem("qst_epic", "Dragon Egg", "Protect the ancient dragon egg", 2.0m);
        }
    }
}
