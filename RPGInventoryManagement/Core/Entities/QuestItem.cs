using RPGInventoryManagement.Core.Enums;

namespace RPGInventoryManagement.Core.Entities
{
    public class QuestItem : BaseGameItem
    {
        public string QuestObjective { get; private set; }
        public bool IsQuestCompleted { get; private set; }

        public QuestItem(string uniqueId, string displayName, string questObjective, decimal weight) 
            : base(uniqueId, displayName, ItemRarity.Common, weight, 1)
        {
            QuestObjective = questObjective;
            IsQuestCompleted = false;
        }

        public void MarkQuestComplete()
        {
            IsQuestCompleted = true;
        }

        public override string GetItemDescription()
        {
            return $"{DisplayName} - Quest Item\n" +
                   $"Objective: {QuestObjective}\n" +
                   $"Status: {(IsQuestCompleted ? "Completed" : "In Progress")}\n" +
                   $"Weight: {WeightValue}";
        }
    }
}
