using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;

public class SaveController : MonoBehaviour
{
    private string saveLocation;
    private InventoryController inventoryController;
    // private HotbarController hotbarController;
    //private FontManager fontManager;
    private SoundEffectManager sfxManager;
    private Chest[] chests;
    private TimeController timeController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeComponents();
        LoadGame();
    }

    private void InitializeComponents()
    {
        saveLocation = Path.Combine(Application.persistentDataPath, "saveData.json");
        inventoryController = FindFirstObjectByType<InventoryController>();
        // hotbarController = FindFirstObjectByType<HotbarController>();
        // fontManager = FindFirstObjectByType<FontManager>();
        sfxManager = FindFirstObjectByType<SoundEffectManager>();
        chests = FindObjectsByType<Chest>(FindObjectsSortMode.None);
        timeController = FindFirstObjectByType<TimeController>();
    }

    public void SaveGame()
    {
        SaveData saveData = new SaveData
        {
            playerPosition = GameObject.FindGameObjectWithTag("Player").transform.position,
            mapBoundary = FindFirstObjectByType<CinemachineConfiner2D>().BoundingShape2D.gameObject.name,
            inventorySaveData = inventoryController.GetInventoryItems(),
            // hotbarSaveData = hotbarController.GetHotbarItems(),
            chestSaveData = GetChestsState(),
            questProgressData = QuestController.Instance.activeQuests,
            handInQuestIDs = QuestController.Instance.handInQuestIDs,
            //curFontIndex = fontManager.curFontIndex,
            sfxVolume = sfxManager.GetVolume("SFX"),
            bgmVolume = sfxManager.GetVolume("BGM"),
            timeSeconds = timeController.totalSeconds,
            curColor = timeController.currentColor,
            curBrightness = timeController.currentBrightness
            // playerGold = CurrencyController.Instance.GetGold()
        };

        File.WriteAllText(saveLocation, JsonUtility.ToJson(saveData));
    }

    private List<ChestSaveData> GetChestsState()
    {
        List<ChestSaveData> chestStates = new List<ChestSaveData>();

        foreach (Chest chest in chests)
        {
            ChestSaveData chestSaveData = new ChestSaveData
            {
                chestID = chest.chestID,
                isOpened = chest.isOpened
            };
            chestStates.Add(chestSaveData);
        }

        return chestStates;
    }

    public void LoadGame()
    {
        if (File.Exists(saveLocation))
        {
            SaveData saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(saveLocation));

            GameObject.FindGameObjectWithTag("Player").transform.position = saveData.playerPosition;

            PolygonCollider2D savedMapBoundary = GameObject.Find(saveData.mapBoundary).GetComponent<PolygonCollider2D>();
            FindFirstObjectByType<CinemachineConfiner2D>().BoundingShape2D = savedMapBoundary;

            MapController_Manual.Instance?.HighlightArea(saveData.mapBoundary);
            MapController_Dynamic.Instance?.GenerateMap(savedMapBoundary);

            inventoryController.SetInventoryItems(saveData.inventorySaveData);
            // hotbarController.SetHotbarItems(saveData.hotbarSaveData);

            // load chest states
            LoadChestStates(saveData.chestSaveData);

            // load quests
            QuestController.Instance.LoadQuestProgress(saveData.questProgressData);
            QuestController.Instance.handInQuestIDs = saveData.handInQuestIDs;

            // load fonts
            // fontManager.curFontIndex = saveData.curFontIndex;

            // load audio
            sfxManager.SetVolume("SFX", saveData.sfxVolume);
            sfxManager.SetVolume("BGM", saveData.bgmVolume);

            // load time
            timeController.totalSeconds = saveData.timeSeconds;
            timeController.currentColor = saveData.curColor;
            timeController.currentBrightness = saveData.curBrightness;
        }
        else
        {
            // create a default new save
            SaveGame();

            inventoryController.SetInventoryItems(new List<InventorySaveData>());
            // hotbarController.SetHotbarItems(new List<InventorySaveData>());

            MapController_Dynamic.Instance?.GenerateMap();
        }
    }

    public void EraseGame()
    {
        if (File.Exists(saveLocation))
        {
            File.Delete(saveLocation);
        }
    }

    private void LoadChestStates(List<ChestSaveData> chestStates)
    {
        foreach (Chest chest in chests)
        {
            ChestSaveData chestSaveData = chestStates.FirstOrDefault(c => c.chestID == chest.chestID);

            if (chestSaveData != null)
            {
                chest.SetOpened(chestSaveData.isOpened);
            }
        }
    }

}
