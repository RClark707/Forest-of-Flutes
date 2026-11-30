using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Quest", menuName = "Quests/Quest")]
public class Quest : ScriptableObject
{
    public string questID;
    public string questName;
    public string description;
    public List<QuestObjective> objectives;
    public List<QuestReward> questRewards;

    // called when created
    private void OnValidate()
    {
        if (string.IsNullOrEmpty(questID))
        {
            // get unique id
            questID = questName + Guid.NewGuid().ToString();
        }
    }
}

[System.Serializable]
public class QuestObjective
{
    public string objectiveID; // match to item or enemy ID that you need, unique identifier of what the objective is
    public string description;
    public ObjectiveType type;
    public int requiredAmount;
    public int currentAmount;

    public bool isCompleted => currentAmount >= requiredAmount;
}

// there is no implementation for DefeatEnemy, ReachLocation, TalkNPC, or Custom.
public enum ObjectiveType { CollectItem, DefeatEnemy, ReachLocation, TalkNPC, Custom }

// we don't want to edit the original!
[System.Serializable]
public class QuestProgress
{
    public Quest quest;
    public List<QuestObjective> objectives;

    // constructor
    public QuestProgress(Quest quest)
    {
        this.quest = quest;
        objectives = new List<QuestObjective>();

        // deep copy to avoid modifying original
        foreach (QuestObjective obj in quest.objectives)
        {
            objectives.Add(new QuestObjective
            {
                objectiveID = obj.objectiveID,
                description = obj.description,
                type = obj.type,
                requiredAmount = obj.requiredAmount,
                currentAmount = 0
            });
        }
    }

    public bool isCompleted => objectives.TrueForAll(o => o.isCompleted);

    public string questID => quest.questID;

}

[System.Serializable]
public class QuestReward
{
    public RewardType type;
    public int rewardID; // item ID or experience type id, or a cutscene id
    public int amount = 1;
}

// There is no implementation for Experience or Custom rewards.
public enum RewardType { Item, Gold, Experience, Cutscene, Custom };

