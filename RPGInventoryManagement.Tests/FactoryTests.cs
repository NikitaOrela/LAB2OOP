using Microsoft.VisualStudio.TestTools.UnitTesting;
using RPGInventoryManagement.Factories;

namespace RPGInventoryManagement.Tests
{
    [TestClass]
    public class FactoryTests
    {
        [TestMethod]
        public void StarterGearFactory_ShouldCreateStarterItemsWithCorrectProperties()
        {
            // Arrange
            var factory = new StarterGearFactory();

            // Act
            var weapon = factory.CreateWeapon();
            var armor = factory.CreateArmor();
            var quest = factory.CreateQuestItem();

            // Assert
            Assert.AreEqual("Rusty Sword", weapon.DisplayName);
            Assert.AreEqual(8, weapon.BaseDamage);
            
            Assert.AreEqual("Leather Chestpiece", armor.DisplayName);
            Assert.AreEqual(3, armor.DefenseRating);
            
            Assert.AreEqual("Ancient Scroll", quest.DisplayName);
            Assert.AreEqual("Deliver to the village elder", quest.QuestObjective);
        }

        [TestMethod]
        public void EpicGearFactory_ShouldCreateEpicItemsWithCorrectProperties()
        {
            // Arrange
            var factory = new EpicGearFactory();

            // Act
            var weapon = factory.CreateWeapon();
            var armor = factory.CreateArmor();
            var quest = factory.CreateQuestItem();

            // Assert
            Assert.AreEqual("Dragon Slayer", weapon.DisplayName);
            Assert.AreEqual(45, weapon.BaseDamage);
            
            Assert.AreEqual("Dragon Scale Armor", armor.DisplayName);
            Assert.AreEqual(25, armor.DefenseRating);
            
            Assert.AreEqual("Dragon Egg", quest.DisplayName);
            Assert.AreEqual("Protect the ancient dragon egg", quest.QuestObjective);
        }

        [TestMethod]
        public void DifferentFactories_ShouldCreateDistinctItemSets()
        {
            // Arrange
            var starterFactory = new StarterGearFactory();
            var epicFactory = new EpicGearFactory();

            // Act
            var starterWeapon = starterFactory.CreateWeapon();
            var epicWeapon = epicFactory.CreateWeapon();
            
            var starterArmor = starterFactory.CreateArmor();
            var epicArmor = epicFactory.CreateArmor();

            // Assert
            Assert.AreNotEqual(starterWeapon.DisplayName, epicWeapon.DisplayName);
            Assert.IsTrue(epicWeapon.BaseDamage > starterWeapon.BaseDamage);
            
            Assert.AreNotEqual(starterArmor.DisplayName, epicArmor.DisplayName);
            Assert.IsTrue(epicArmor.DefenseRating > starterArmor.DefenseRating);
        }

        [TestMethod]
        public void FactoryItems_ShouldImplementCorrectInterfaces()
        {
            // Arrange
            var factory = new StarterGearFactory();

            // Act
            var weapon = factory.CreateWeapon();
            var armor = factory.CreateArmor();
            var quest = factory.CreateQuestItem();

            // Assert
            Assert.IsTrue(weapon is RPGInventoryManagement.Core.Interfaces.IEquipable);
            Assert.IsTrue(weapon is RPGInventoryManagement.Core.Interfaces.IEnhanceable);
            
            Assert.IsTrue(armor is RPGInventoryManagement.Core.Interfaces.IEquipable);
            Assert.IsTrue(armor is RPGInventoryManagement.Core.Interfaces.IEnhanceable);
            
            Assert.IsFalse(quest is RPGInventoryManagement.Core.Interfaces.IEquipable);
        }

        [TestMethod]
        public void FactoryCreatedItems_ShouldHaveValidUniqueIds()
        {
            // Arrange
            var factory = new StarterGearFactory();

            // Act
            var weapon = factory.CreateWeapon();
            var armor = factory.CreateArmor();
            var quest = factory.CreateQuestItem();

            // Assert
            Assert.IsFalse(string.IsNullOrEmpty(weapon.UniqueId));
            Assert.IsFalse(string.IsNullOrEmpty(armor.UniqueId));
            Assert.IsFalse(string.IsNullOrEmpty(quest.UniqueId));
            
            Assert.AreNotEqual(weapon.UniqueId, armor.UniqueId);
            Assert.AreNotEqual(armor.UniqueId, quest.UniqueId);
        }
    }
}
