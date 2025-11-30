using System;

namespace RPGInventoryManagement.Management.Strategies
{
    public class SafeEnhancement : IEnhancementApproach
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
            return Math.Max(30, 95 - (currentLevel * 5));
        }

        public int CalculateCost(int currentLevel)
        {
            return (int)((currentLevel * 100 + 50) * 1.5f);
        }
    }
}
