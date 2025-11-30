using System;

namespace RPGInventoryManagement.Management.Strategies
{
    public class StandardEnhancement : IEnhancementApproach
    {
        public bool AttemptEnhancement(int currentLevel, int maxLevel)
        {
            if (currentLevel >= maxLevel)
                return false;

            int successRate = CalculateSuccessRate(currentLevel);
            return new Random().Next(1, 101) <= successRate;
        }

        public int CalculateSuccessRate(int currentLevel)
        {
            return Math.Max(10, 90 - (currentLevel * 8));
        }

        public int CalculateCost(int currentLevel)
        {
            return currentLevel * 100 + 50;
        }
    }
}
