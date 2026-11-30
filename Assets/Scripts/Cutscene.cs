using System.Collections;
using UnityEngine;

public class Cutscene : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogueData;

    private DialogueController dialogueUI;
    private int dialogueIndex;
    private bool isTyping, isDialogueActive, delayedFunction;

    private enum QuestState { NotStarted, InProgress, Completed, Failed };
    private QuestState questState = QuestState.NotStarted;

    private void Start()
    {
        dialogueUI = DialogueController.Instance;
    }

    public bool CanInteract()
    {
        return !isDialogueActive;
    }

    // Unlike in NPC, the only function this provides is to skip to the next line
    public void Interact()
    {
        // don't interact if the game is paused or no dialogue data
        if (dialogueData == null || (PauseController.isGamePaused && !isDialogueActive))
        {
            return;
        }

        if (isDialogueActive)
        {
            // move to the next line
            NextLine();
        }
        else
        {
            // start dialogue
            StartDialogue();
        }
    }

    private void StartDialogue()
    {
        // sync questdata
        SyncQuestState();

        // set dialogue lines based on questState
        if (questState == QuestState.NotStarted)
        {
            dialogueIndex = 0;
        }
        else if (questState == QuestState.InProgress)
        {
            dialogueIndex = dialogueData.questInProgressIndex;
        }
        else if (questState == QuestState.Completed)
        {
            dialogueIndex = dialogueData.questCompletedIndex;
        }

        isDialogueActive = true;

        dialogueUI.ShowDialogueUI(true);

        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcPortrait);

        PauseController.SetPause(true);

        // start typing text from the dialogue!
        DisplayCurrentLine();
    }

    private void SyncQuestState()
    {
        if (dialogueData.quest == null) return;

        string questID = dialogueData.quest.questID;

        if (QuestController.Instance.IsQuestCompleted(questID) || QuestController.Instance.IsQuestHandedIn(questID))
        {
            questState = QuestState.Completed;
        }
        else if (QuestController.Instance.IsQuestActive(questID))
        {
            questState = QuestState.InProgress;
        }
        else
        {
            questState = QuestState.NotStarted;
        }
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

        // check if we should give an item reward right now!
        if (dialogueData.rewardLines.Length > dialogueIndex && dialogueData.rewardLines[dialogueIndex].amount > 0)
        {
            RewardsController.Instance.GiveDialogueReward(dialogueData.rewardLines[dialogueIndex]);
        }

        // check endDialogueLines
        if (dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }

        // check if we have choices & display

        foreach (DialogueChoice dialogueChoice in dialogueData.choices)
        {
            if (dialogueChoice.dialogueIndex == dialogueIndex)
            {
                // display choices
                DisplayChoices(dialogueChoice);
                return;
            }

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
        dialogueUI.ShowNextLineButton(false);

        // start playing voice lines here...

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.SetDialogue(dialogueUI.dialogueText.text += letter);
            // SoundEffectManager.PlayVoice(dialogueData.voiceSound, dialogueData.voicePitch);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;
        dialogueUI.ShowNextLineButton(true);

        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            // display the next line
            NextLine();
        }
    }

    void DisplayChoices(DialogueChoice choice)
    {
        dialogueUI.ShowChoicePanel(true);

        for (int i = 0; i < choice.choices.Length; i++)
        {
            int nextIndex = choice.nextDialogueIndices[i];
            bool givesQuest = choice.givesQuest[i];
            bool callsFunction = false;
            if (choice.callsFunctions)
            {
                callsFunction = choice.callsFunction[i];
            }
            dialogueUI.CreateChoiceButton(choice.choices[i], () => ChoiceOption(nextIndex, givesQuest, callsFunction));
        }
    }

    void ChoiceOption(int nextIndex, bool givesQuest, bool callsFunction)
    {
        if (givesQuest)
        {
            QuestController.Instance.AcceptQuest(dialogueData.quest);
            questState = QuestState.InProgress;
        }

        if (callsFunction)
        {
            delayedFunction = true;
        }

        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }

    private IEnumerator PostponeFunction()
    {
        //Debug.Log("Game Over check 1!");
        yield return new WaitForEndOfFrame();
        //Debug.Log("Game Over check 2!");

        // This could be expanded for more types of functions to call, and should be put elsewhere probably
        GameOverController.Instance.EndGame();
    }

    void DisplayCurrentLine()
    {
        dialogueUI.ShowChoicePanel(false);
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    public void EndDialogue()
    {
        if (!delayedFunction && questState == QuestState.Completed && !QuestController.Instance.IsQuestHandedIn(dialogueData.quest.questID))
        {
            // handle quest completion
            HandleQuestCompletion(dialogueData.quest);
        }

        StopAllCoroutines();
        isDialogueActive = false;
        dialogueUI?.SetDialogue("");
        dialogueUI?.ShowDialogueUI(false);
        PauseController.SetPause(false);

        if (delayedFunction)
        {
            StartCoroutine(PostponeFunction());
        }

    }

    void HandleQuestCompletion(Quest quest)
    {
        // give rewards!
        RewardsController.Instance.GiveQuestReward(quest);
        QuestController.Instance.HandInQuest(quest.questID);
    }

}
