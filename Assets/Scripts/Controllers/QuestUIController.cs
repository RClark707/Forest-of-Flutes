using TMPro;
using UnityEngine;

public class QuestUIController : MonoBehaviour
{
    public Transform questListContent;
    public GameObject questEntryPrefab;
    public GameObject objectiveTextPrefab;

    //public Quest testQuest;
    //public int testQuestAmount;
    //private List<QuestProgress> testQuests = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //for (int i = 0; i < testQuestAmount; i++)
        //{
        //    testQuests.Add(new QuestProgress(testQuest));
        //}

        UpdateQuestUI();
    }

    public void UpdateQuestUI()
    {
        // destroy any existing quest entries
        foreach (Transform child in questListContent)
        {
            Destroy(child.gameObject);
        }

        // build quest entries; swap to testQuests if you want to auto populate
        foreach (var quest in QuestController.Instance.activeQuests)
        {
            GameObject entry = Instantiate(questEntryPrefab, questListContent);
            TMP_Text questNameText = entry.transform.Find("QuestNameText").GetComponent<TMP_Text>();
            Transform objectiveList = entry.transform.Find("ObjectiveList");

            questNameText.text = quest.quest.questName;

            foreach (QuestObjective obj in quest.objectives)
            {
                GameObject objTextGO = Instantiate(objectiveTextPrefab, objectiveList);
                TMP_Text objText = objTextGO.GetComponent<TMP_Text>();
                objText.text = $"{obj.description} ({obj.currentAmount}/{obj.requiredAmount})"; // collect 5 potions (0/5)
            }
        }
    }
}
