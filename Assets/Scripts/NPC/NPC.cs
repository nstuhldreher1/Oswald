using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class NPC : MonoBehaviour, IInteractable
{
    public NPCDialogue dialogueData;
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;
    public Image portraitImage;
    public GameObject interactablePopupText;
    [SerializeField] private bool shopKeeper;
    [SerializeField] private NPCQuestion shopKeeperController;
    private int dialogueIndex;
    private bool isTyping, isDialogueActive;


   public bool CanInteract(){
        if (shopKeeper && shopKeeperController != null)
        {
            return shopKeeperController.CanInteract();
        }

        return !isDialogueActive;
   }

   public void Interact(){
        if(dialogueData == null){
            return;
        }
        if(shopKeeper && shopKeeperController != null){
            shopKeeperController.Interact();
            return;
        }
        if(isDialogueActive){
            NextLine();
        } else {
            StartDialogue();
        }
   }

   private void Awake()
   {
        if (shopKeeper && shopKeeperController == null)
        {
            shopKeeperController = GetComponent<NPCQuestion>();
        }

        if (shopKeeperController != null)
        {
            shopKeeperController.Initialize(dialogueData, dialoguePanel, dialogueText);
        }
   }

   public void toggleInteractablePopup(bool isActive){
        interactablePopupText.GetComponent<TMP_Text>().text = "Press E to talk with " + dialogueData.npcName;
        interactablePopupText.SetActive(isActive);
    }

   public void StartDialogue()
    {
        PauseController.instance.setIsGamePaused(true);
        isDialogueActive = true;
        dialogueIndex = 0;
        dialoguePanel.SetActive(true);
        StartCoroutine(TypeLine(dialogueData.dialogueLines[dialogueIndex]));

    }

    void NextLine()
    {
        if (isTyping)
        {
            StopAllCoroutines();
            dialogueText.SetText(dialogueData.npcName + ": " + dialogueData.dialogueLines[dialogueIndex]);
            isTyping = false;
        }
        else
        {
            dialogueIndex++;
            if (dialogueIndex < dialogueData.dialogueLines.Length)
            {
                StartCoroutine(TypeLine(dialogueData.dialogueLines[dialogueIndex]));
            }
            else
            {
                EndDialogue();
            }
        }
    }

    IEnumerator TypeLine(string line){
        isTyping = true;
        dialogueText.SetText(dialogueData.npcName + ": ");
        foreach (char letter in line.ToCharArray())
        { 
            dialogueText.text += letter;
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }
        isTyping = false;

        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoprogessDelay);
            NextLine();
        }
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        isDialogueActive = false;
        dialogueText.SetText("");
        dialoguePanel.SetActive(false);
        PauseController.instance.setIsGamePaused(false);
    }

}

