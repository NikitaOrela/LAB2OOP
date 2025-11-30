namespace RPGInventoryManagement.Management.Strategies
{
    public interface IEnhancementApproach
    {
        bool AttemptEnhancement(int currentLevel, int maxLevel);
        int CalculateSuccessRate(int currentLevel);
        int CalculateCost(int currentLevel);
    }
}
