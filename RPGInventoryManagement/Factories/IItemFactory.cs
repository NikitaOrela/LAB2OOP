using RPGInventoryManagement.Core.Entities;

namespace RPGInventoryManagement.Factories
{
    public interface IItemFactory
    {
        CombatWeapon CreateWeapon();
        ProtectiveArmor CreateArmor();
        QuestItem CreateQuestItem();
    }
}
