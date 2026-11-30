using UnityEngine;

public class RewardsController : MonoBehaviour
{
    public static RewardsController Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GiveQuestReward(Quest quest)
    {
        if (quest?.questRewards == null) return;

        foreach (QuestReward reward in quest.questRewards)
        {
            switch (reward.type)
            {
                case RewardType.Item:
                    GiveItemReward(reward.rewardID, reward.amount);
                    break;
                case RewardType.Gold:
                    GiveGoldReward(reward.amount);
                    break;
                case RewardType.Experience:
                    break;
                case RewardType.Custom:
                    // Use this to End the Game
                    GameOverController.Instance.EndGame();
                    break;
            }
        }
    }

    public void GiveDialogueReward(QuestReward reward)
    {
        switch (reward.type)
        {
            case RewardType.Item:
                // there is no itemID of 0, so using 0 as an escape tactic works!
                GiveItemReward(reward.rewardID, reward.amount);
                break;
            case RewardType.Gold:
                GiveGoldReward(reward.amount);
                break;
            case RewardType.Experience:
                break;
            case RewardType.Custom:
                break;
        }
    }

    public void GiveGoldReward(int amount)
    {
        CurrencyController.Instance.AddGold(amount);
    }

    public void GiveItemReward(int itemID, int amount)
    {
        GameObject itemPrefab = FindFirstObjectByType<ItemDictionary>()?.GetItemPrefab(itemID);

        if (itemPrefab == null) return;

        for (int i = 0; i < amount; i++)
        {
            if (!InventoryController.Instance.AddItem(itemPrefab))
            {
                GameObject dropItem = Instantiate(itemPrefab, transform.position + Vector3.down, Quaternion.identity);
                dropItem.GetComponent<BounceEffect>().StartBounce();
            }
            else
            {
                // show popup
                itemPrefab.GetComponent<Item>().ShowPopUp();
            }
        }
    }

}
