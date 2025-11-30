using RPGInventoryManagement.Core.Enums;

namespace RPGInventoryManagement.Core.Interfaces
{
    public interface IEquipable
    {
        EquipmentSlot AppropriateSlot { get; }
        void OnEquip();
        void OnUnequip();
    }
}
