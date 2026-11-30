using UnityEngine;

[CreateAssetMenu(fileName = "New NPCDialogue", menuName = "Dialogue/NPCDialogue")]
public class NPCDialogue : ScriptableObject
{
    public string npcName;
    public Sprite npcPortrait;
    public string[] dialogueLines;
    public bool[] autoProgressLines;
    public bool[] endDialogueLines;
    public float autoProgressDelay = .5f;
    public float typingSpeed = 0.05f;
    public AudioClip voiceSound;
    public float voicePitch = 1f;

    public DialogueChoice[] choices;

    public int questInProgressIndex; // if we have their quest, what do they say
    public int questCompletedIndex; // if we finished, what do they say
    public Quest quest; // quest the NPC gives us

    public QuestReward[] rewardLines;
}

[System.Serializable]
public class DialogueChoice
{
    public int dialogueIndex; // line where choices appear
    public string[] choices; // what you can select
    public int[] nextDialogueIndices; // where each choice sends you
    // public bool[] endsDialogue; // does this choice just close dialogue
    public bool[] givesQuest; // does this choice give a quest
    public bool callsFunctions;
    public bool[] callsFunction;
}