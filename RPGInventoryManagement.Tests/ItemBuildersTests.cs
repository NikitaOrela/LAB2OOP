using Microsoft.VisualStudio.TestTools.UnitTesting;
using RPGInventoryManagement.Core.Builders;
using RPGInventoryManagement.Core.Enums;

namespace RPGInventoryManagement.Tests
{
    [TestClass]
    public class ItemBuildersTests
    {
        [TestMethod]
        public void WeaponBuilder_ShouldCreateWeaponWithCorrectProperties()
        {
            // Arrange & Act
            var weapon = new WeaponConstructor("test", "Dragon Slayer")
                .SetRarity(ItemRarity.Epic)
                .SetDamage(50)
                .SetAttackSpeed(0.8f)
                .ForgeWeapon();

            // Assert
            Assert.AreEqual("Dragon Slayer", weapon.DisplayName);
            Assert.AreEqual(ItemRarity.Epic, weapon.RarityLevel);
            Assert.AreEqual(50, weapon.BaseDamage);
            Assert.AreEqual(0.8f, weapon.AttackSpeed);
        }

        [TestMethod]
        public void ArmorBuilder_ShouldCreateArmorWithCorrectProperties()
        {
            // Arrange & Act
            var armor = new ArmorConstructor("test", "Plate Armor")
                .SetRarity(ItemRarity.Rare)
                .SetDefense(20)
                .SetDurability(150)
                .CraftArmor();

            // Assert
            Assert.AreEqual("Plate Armor", armor.DisplayName);
            Assert.AreEqual(ItemRarity.Rare, armor.RarityLevel);
            Assert.AreEqual(20, armor.DefenseRating);
            Assert.AreEqual(150, armor.MaxDurability);
        }
    }
}