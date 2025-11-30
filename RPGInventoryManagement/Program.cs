using RPGInventoryManagement.Core.Builders;
using RPGInventoryManagement.Core.Enums;
using RPGInventoryManagement.Factories;
using RPGInventoryManagement.Management;
using RPGInventoryManagement.Management.Strategies;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== RPG Inventory Management System ===\n");
        
        // Демонстрация 1: Использование фабрик для создания наборов предметов
        DemonstrateFactoryPattern();
        
        // Демонстрация 2: Полная система инвентаря с фабриками
        DemonstrateCompleteInventoryWithFactories();
    }
    
    static void DemonstrateFactoryPattern()
    {
        Console.WriteLine("=== Factory Pattern Demonstration ===\n");
        
        // Создаем разные фабрики для разных уровней снаряжения
        IItemFactory starterFactory = new StarterGearFactory();
        IItemFactory epicFactory = new EpicGearFactory();
        
        Console.WriteLine("--- Starter Gear Factory ---");
        var starterWeapon = starterFactory.CreateWeapon();
        var starterArmor = starterFactory.CreateArmor();
        var starterQuest = starterFactory.CreateQuestItem();
        
        Console.WriteLine($"Weapon: {starterWeapon.DisplayName}");
        Console.WriteLine($"  Damage: {starterWeapon.BaseDamage}, Rarity: {starterWeapon.RarityLevel}");
        Console.WriteLine($"Armor: {starterArmor.DisplayName}");
        Console.WriteLine($"  Defense: {starterArmor.DefenseRating}, Rarity: {starterArmor.RarityLevel}");
        Console.WriteLine($"Quest Item: {starterQuest.DisplayName}");
        Console.WriteLine($"  Objective: {starterQuest.QuestObjective}\n");
        
        Console.WriteLine("--- Epic Gear Factory ---");
        var epicWeapon = epicFactory.CreateWeapon();
        var epicArmor = epicFactory.CreateArmor();
        var epicQuest = epicFactory.CreateQuestItem();
        
        Console.WriteLine($"Weapon: {epicWeapon.DisplayName}");
        Console.WriteLine($"  Damage: {epicWeapon.BaseDamage}, Rarity: {epicWeapon.RarityLevel}");
        Console.WriteLine($"Armor: {epicArmor.DisplayName}");
        Console.WriteLine($"  Defense: {epicArmor.DefenseRating}, Rarity: {epicArmor.RarityLevel}");
        Console.WriteLine($"Quest Item: {epicQuest.DisplayName}");
        Console.WriteLine($"  Objective: {epicQuest.QuestObjective}\n");
    }
    
    static void DemonstrateCompleteInventoryWithFactories()
    {
        Console.WriteLine("=== Complete Inventory System with Factories ===\n");
        
        // Создаем инвентарь
        var inventory = new InventoryManager(100);
        
        // Используем фабрики для создания предметов
        IItemFactory starterFactory = new StarterGearFactory();
        IItemFactory epicFactory = new EpicGearFactory();
        
        // Создаем предметы через фабрики
        var starterWeapon = starterFactory.CreateWeapon();
        var starterArmor = starterFactory.CreateArmor();
        var starterQuest = starterFactory.CreateQuestItem();
        
        var epicWeapon = epicFactory.CreateWeapon();
        var epicArmor = epicFactory.CreateArmor();
        var epicQuest = epicFactory.CreateQuestItem();
        
        // Добавляем все предметы в инвентарь
        Console.WriteLine("Adding items to inventory...");
        inventory.AttemptAddItem(starterWeapon);
        inventory.AttemptAddItem(starterArmor);
        inventory.AttemptAddItem(starterQuest);
        inventory.AttemptAddItem(epicWeapon);
        inventory.AttemptAddItem(epicArmor);
        inventory.AttemptAddItem(epicQuest);
        Console.WriteLine("All items added successfully!\n");
        
        // Экипируем эпическое снаряжение
        Console.WriteLine("Equipping epic gear...");
        inventory.EquipItem(epicWeapon.UniqueId);
        inventory.EquipItem(epicArmor.UniqueId);
        Console.WriteLine("Epic gear equipped!\n");
        
        // Используем стратегию улучшения
        Console.WriteLine("Setting enhancement strategy...");
        inventory.SetEnhancementStrategy(new SafeEnhancement());
        
        // Пытаемся улучшить оружие
        bool enhanced = inventory.TryEnhanceItem(epicWeapon.UniqueId);
        Console.WriteLine($"Enhancement result: {enhanced}\n");
        
        // Отмечаем квест как выполненный
        starterQuest.MarkQuestComplete();
        
        // Показываем полный отчет
        Console.WriteLine("=== Inventory Status Report ===");
        Console.WriteLine(inventory.GenerateInventoryReport());
        
        // Детальная информация о предметах
        Console.WriteLine("\n=== Detailed Item Information ===");
        foreach (var item in inventory.GetInventoryItems())
        {
            Console.WriteLine($"\n{item.GetItemDescription()}");
        }
        
        // Информация об экипированных предметах
        Console.WriteLine("\n=== Equipped Items ===");
        foreach (var equipped in inventory.GetEquippedItems())
        {
            Console.WriteLine($"{equipped.Key}: {equipped.Value.DisplayName}");
        }
        
        // Демонстрация перегрузки инвентаря
        Console.WriteLine("\n=== Overload Demonstration ===");
        var smallInventory = new InventoryManager(10);
        var heavyWeapon = new WeaponConstructor("heavy", "Giant Hammer")
            .SetWeight(15.0m)
            .ForgeWeapon();
            
        bool canAdd = smallInventory.AttemptAddItem(heavyWeapon);
        Console.WriteLine($"Can add heavy weapon to small inventory: {canAdd}");
        Console.WriteLine($"Small inventory status: {smallInventory.GenerateInventoryReport()}");
    }
}