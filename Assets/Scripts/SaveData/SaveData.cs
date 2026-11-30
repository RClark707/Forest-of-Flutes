using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public Vector3 playerPosition;
    public string mapBoundary; // the boundary name of the map, like "F1"

    // inventory stuff
    public List<InventorySaveData> inventorySaveData;
    // public List<InventorySaveData> hotbarSaveData;

    // chests
    public List<ChestSaveData> chestSaveData;

    // quests
    public List<QuestProgress> questProgressData;
    public List<string> handInQuestIDs;

    // fonts
    public int curFontIndex;

    // audio
    public float sfxVolume;
    public float bgmVolume;

    // time
    public float timeSeconds;
    public Color curColor;
    public float curBrightness;

    // shops
    // public int playerGold;
    // public List<ShopInstanceData> shopStates = new();

}

[System.Serializable]
public class ChestSaveData
{
    public string chestID;
    public bool isOpened;
}

// [System.Serializable]
// public class ShopInstanceData
// {
//     public string shopID;
//     public List<ShopItemData> stock = new();
// }
// 
// [System.Serializable]
// public class ShopItemData
// {
//     public int itemID;
//     public int quantity;
// }