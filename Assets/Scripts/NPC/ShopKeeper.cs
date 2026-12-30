using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class NPCQuestion : MonoBehaviour
{
    [SerializeField] private NPCDialogue dialogueData;
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject questionPanel;
    [SerializeField] private List<Weapons> weaponsForSale;
    private bool isDialogueActive;
    private bool isTyping;
    private bool showQuestionAfterDialogue;
    private string currentLine;
    private Coroutine typeLineCoroutine;

    public void Initialize(NPCDialogue data, GameObject panel, TMP_Text text)
    {
        dialogueData = data;
        dialoguePanel = panel;
        dialogueText = text;
    }

    public bool CanInteract()
    {
        return !isDialogueActive;
    }

    public void Interact()
    {
        if (isDialogueActive)
        {
            NextLine();
            return;
        }

        if (PlayerManager.instance == null)
        {
            Debug.LogError("Cannot open the shop because PlayerManager.instance is not available.");
            return;
        }

        Weapons equippedWeapon = PlayerManager.instance.GetEquippedWeapon();
        if (equippedWeapon == null || equippedWeapon.weaponName.Trim() == "Bare Hands")
        {
            ShowWeaponPurchasePrompt("Bronze Claws", 150);
            return;
        }

        switch (equippedWeapon.weaponName.Trim())
        {
            case "Bronze Claws":
                ShowWeaponPurchasePrompt("Silver Claws", 350);
                break;
            case "Silver Claws":
                ShowWeaponPurchasePrompt("Gold Claws", 600);
                break;
            default:
                ShowWeaponPurchasePrompt("Bronze Claws", 150);
                break;
        }
    }

    private void ShowWeaponPurchasePrompt(string weaponName, int cost)
    {
        bool canAfford = PlayerManager.instance.GetPlayerGold() >= cost;
        currentLine = canAfford
            ? $"Would you like to purchase {weaponName} for {cost} Gold?"
            : $"You don't have enough gold to purchase {weaponName} for {cost} Gold.";

        showQuestionAfterDialogue = canAfford;
        StartCoroutine(ShowShopDialogue(currentLine));
    }

    private IEnumerator ShowShopDialogue(string line)
    {
        PauseController.instance.setIsGamePaused(true);
        isDialogueActive = true;
        dialoguePanel.SetActive(true);
        typeLineCoroutine = StartCoroutine(TypeLine(line));
        yield return typeLineCoroutine;
    }

    private IEnumerator TypeLine(string line)
    {
        isTyping = true;
        currentLine = line;
        dialogueText.SetText(dialogueData.npcName + ": ");

        foreach (char letter in line.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        isTyping = false;
    }

    private void NextLine()
    {
        if (isTyping)
        {
            StopCoroutine(typeLineCoroutine);
            dialogueText.SetText(dialogueData.npcName + ": " + currentLine);
            isTyping = false;
            return;
        }

        if (showQuestionAfterDialogue)
        {
            showQuestionAfterDialogue = false;
            EndDialogue();
            ShowQuestionPanel();
            return;
        }

        EndDialogue();
    }

    private void ShowQuestionPanel()
    {
        if (questionPanel == null)
        {
            Debug.LogError("Question Panel is not assigned on " + gameObject.name, this);
            return;
        }

        questionPanel.SetActive(true);
    }

    public void OnClickYes()
    {
        if (PlayerManager.instance == null)
        {
            Debug.LogError("Cannot purchase a weapon because PlayerManager.instance is not available.");
            return;
        }

        if (weaponsForSale == null || weaponsForSale.Count == 0)
        {
            Debug.LogError("No weapons are configured for sale.", this);
            return;
        }

        Weapons equippedWeapon = PlayerManager.instance.GetEquippedWeapon();
        if (equippedWeapon == null || equippedWeapon.weaponName.Trim() == "Bare Hands")
        {
            PlayerManager.instance.SetEquippedWeapon(weaponsForSale[0]);
            PlayerManager.instance.SetCurrentPlayerGold(PlayerManager.instance.GetPlayerGold() - 150);
            HideQuestionPanel();
            return;
        }

        switch(equippedWeapon.weaponName.Trim())
        {
            case "Bronze Claws":
                if (weaponsForSale.Count > 1)
                {
                    PlayerManager.instance.SetEquippedWeapon(weaponsForSale[1]);
                    PlayerManager.instance.SetCurrentPlayerGold(PlayerManager.instance.GetPlayerGold() - 350);
                }
                break;
            case "Silver Claws":
                if (weaponsForSale.Count > 2)
                {
                    PlayerManager.instance.SetEquippedWeapon(weaponsForSale[2]);
                    PlayerManager.instance.SetCurrentPlayerGold(PlayerManager.instance.GetPlayerGold() - 600);
                }
                break;
            default:
                PlayerManager.instance.SetEquippedWeapon(weaponsForSale[0]);
                PlayerManager.instance.SetCurrentPlayerGold(PlayerManager.instance.GetPlayerGold() - 150);
                break;
        }
        HideQuestionPanel();
    }
    public void OnClickNo()
    {
        HideQuestionPanel();
    }

    private void HideQuestionPanel()
    {
        if (questionPanel != null)
        {
            questionPanel.SetActive(false);
        }
    }

    private void EndDialogue()
    {
        StopAllCoroutines();
        isDialogueActive = false;
        isTyping = false;
        showQuestionAfterDialogue = false;
        currentLine = string.Empty;

        if (dialogueText != null)
        {
            dialogueText.SetText("");
        }

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        PauseController.instance.setIsGamePaused(false);
    }
}
