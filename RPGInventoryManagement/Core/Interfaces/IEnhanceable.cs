namespace RPGInventoryManagement.Core.Interfaces
{
    public interface IEnhanceable
    {
        int CurrentEnhancementLevel { get; }
        int MaxEnhancementLevel { get; }
        bool TryEnhance();
        void ApplyEnhancementBonus();
    }
}
