using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    public static GameOverController Instance { get; private set; }

    public NPCDialogue dialogueData;

    private DialogueController dialogueUI;
    private int dialogueIndex;
    private bool isTyping;
    //private bool isDialogueActive;

    public SaveController saveController;
    public Quest necroQuest;
    public Quest forestQuest;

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

    private void Start()
    {
        dialogueUI = DialogueController.Instance;
    }

    public void EndGame()
    {
        SoundEffectManager.Play("GameOver");
        int flutesCollected = InventoryController.Instance.flutesCount;
        bool necromancer = QuestController.Instance.IsQuestHandedIn(necroQuest.questID);
        bool ritualStones = QuestController.Instance.IsQuestHandedIn(forestQuest.questID);

        dialogueData.dialogueLines[7] = $"You collected {flutesCollected} pan flutes for your friends!";
        dialogueData.dialogueLines[8] =
            necromancer ? "You chose to become an apprentice necromancer! That's probably evil..." : "You didn't help the necromancer, great job!";
        dialogueData.dialogueLines[9] =
            ritualStones ? "You found the scrolls of nature for the forest spirits! That's probably good..." : "You didn't recieve help from the forest spirits...";
        dialogueData.dialogueLines[10] = "Thank you so much for playing! THE END.";

        StartDialogue();
    }

    private void StartDialogue()
    {
        //isDialogueActive = true;

        dialogueUI.ShowDialogueUI(true);

        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcPortrait);

        PauseController.SetPause(true);

        // start typing text from the dialogue!
        DisplayCurrentLine();
    }


    void NextLine()
    {
        if (isTyping)
        {
            // skip the typing animation and show the full line
            StopAllCoroutines();
            dialogueUI.SetDialogue(dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }

        // clear choices
        dialogueUI.ClearChoices();

        // check endDialogueLines
        if (dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }

        if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            // start typing the next line
            DisplayCurrentLine();
        }
        else
        {
            // end the dialogue with nothing to go to
            EndDialogue();
        }
    }

    IEnumerator TypeLine()
    {
        isTyping = true;
        dialogueUI.SetDialogue("");

        // start playing voice lines here...

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.SetDialogue(dialogueUI.dialogueText.text += letter);
            //SoundEffectManager.PlayVoice(dialogueData.voiceSound, dialogueData.voicePitch);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;

        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            // display the next line
            NextLine();
        }
    }

    void DisplayCurrentLine()
    {
        dialogueUI.ShowChoicePanel(false);
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        //isDialogueActive = false;
        dialogueUI?.SetDialogue("");
        dialogueUI?.ShowDialogueUI(false);
        PauseController.SetPause(false);

        // Redirect to Main Menu
        PauseForTwoSeconds();
        // saveController.EraseGame();
        SceneManager.LoadScene("MainMenu");
    }

    IEnumerator PauseForTwoSeconds()
    {
        yield return new WaitForSeconds(2f);
    }
}
