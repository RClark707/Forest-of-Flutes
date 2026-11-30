using System.Collections.Generic;
using UnityEngine;

public class QuestController : MonoBehaviour
{
    public static QuestController Instance { get; private set; }

    public List<QuestProgress> activeQuests = new();
    public List<string> handInQuestIDs = new();

    private QuestUIController questUI;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            questUI = FindFirstObjectByType<QuestUIController>();
            InventoryController.Instance.OnInventoryChanged += CheckInventoryForQuests; // subscribe!
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AcceptQuest(Quest quest)
    {
        if (IsQuestActive(quest.questID)) return;

        SoundEffectManager.Play("AcceptQuest");

        activeQuests.Add(new QuestProgress(quest));

        CheckInventoryForQuests(); // update quest status as soon as it is accepted

        QuestPopupUIController.Instance?.ShowQuestPickup(quest.questName);

        questUI.UpdateQuestUI();
    }

    public bool IsQuestActive(string questID) => activeQuests.Exists(q => q.questID == questID);

    public void CheckInventoryForQuests()
    {
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();

        foreach (QuestProgress quest in activeQuests)
        {
            foreach (QuestObjective questObjective in quest.objectives)
            {
                if (questObjective.type != ObjectiveType.CollectItem) continue; // skip this to check next one
                if (!int.TryParse(questObjective.objectiveID, out int itemID)) continue; // skip if we can't see ints

                int newAmount = itemCounts.TryGetValue(itemID, out int count) ? Mathf.Min(count, questObjective.requiredAmount) : 0;

                if (questObjective.currentAmount != newAmount)
                {
                    questObjective.currentAmount = newAmount;
                }
            }
        }

        questUI.UpdateQuestUI();
    }

    public bool IsQuestCompleted(string questID)
    {
        QuestProgress quest = activeQuests.Find(q => q.questID == questID);

        return quest != null && quest.objectives.TrueForAll(o => o.isCompleted);
    }

    public void HandInQuest(string questID)
    {
        // try to remove required items
        if (!RemoveRequiredItemsFromInventory(questID))
        {
            return; // quest not completed, missing items
        }

        // remove quest from quest log
        QuestProgress quest = activeQuests.Find(q => q.questID == questID);
        if (quest != null)
        {
            SoundEffectManager.Play("FinishQuest");
            handInQuestIDs.Add(questID);
            activeQuests.Remove(quest);
            questUI.UpdateQuestUI();
        }
    }

    public bool IsQuestHandedIn(string questID)
    {
        return handInQuestIDs.Contains(questID);
    }

    public bool RemoveRequiredItemsFromInventory(string questID)
    {
        QuestProgress quest = activeQuests.Find(q => q.questID == questID);
        if (quest == null) return false;

        Dictionary<int, int> requiredItems = new();

        // item reqs from objectives
        foreach (QuestObjective objective in quest.objectives)
        {
            if (objective.type == ObjectiveType.CollectItem && int.TryParse(objective.objectiveID, out int itemID))
            {
                requiredItems[itemID] = objective.requiredAmount; // potion 5/5 = 1 (ID), 5 (amount)
            }
        }

        // verify we have the items
        Dictionary<int, int> itemCounts = InventoryController.Instance.GetItemCounts();

        foreach (var item in requiredItems)
        {
            if (itemCounts.GetValueOrDefault(item.Key) < item.Value)
            {
                return false; // not enough items to complete the quest
            }
        }

        // remove the required items
        foreach (var itemRequirement in requiredItems)
        {
            // remove items from inventory
            // this is just inventory logic, so should go in that inventory controller script instead
            InventoryController.Instance.RemoveItemsFromInventory(itemRequirement.Key, itemRequirement.Value);
        }

        return true;
    }

    public void LoadQuestProgress(List<QuestProgress> savedQuests)
    {
        activeQuests = savedQuests ?? new(); // load the saved ones or make a new empty list

        CheckInventoryForQuests();
        questUI.UpdateQuestUI();
    }
}
