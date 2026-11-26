using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public struct DialogueLine
{
    public string speakerName;
    public Sprite dialogueBoxSprite; // Cuadro de dialogo con Nima o Mani dibujados
    [TextArea(2, 5)] public string text;
}

public class NPCDialogueAvanzado : MonoBehaviour
{
    [Header("Secuencia de Conversacion")]
    [SerializeField] private DialogueLine[] conversation;

    [Header("Referencias de Interfaz (UI)")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private Image dialoguePanelImage; // El componente Image de DialoguePanel
    [SerializeField] private TMP_Text contentText;
    [SerializeField] private GameObject interactionPrompt;

    private bool isPlayerInRange = false;
    private bool isDialogueActive = false;
    private int currentLineIndex = 0;
    private float cooldownTimer = 0f;

    private void Start()
    {
        SafeSetActive(dialoguePanel, false);
        SafeSetActive(interactionPrompt, false);
    }

    private void Update()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E) && cooldownTimer <= 0f)
        {
            if (!isDialogueActive) StartDialogue();
            else NextDialogueLine();
        }
    }

    private void StartDialogue()
    {
        if (conversation == null || conversation.Length == 0) return;
        isDialogueActive = true;
        currentLineIndex = 0;
        SafeSetActive(dialoguePanel, true);
        SafeSetActive(interactionPrompt, false);
        if (GameHUDManager.Instance != null) GameHUDManager.Instance.SetDarkBackground(true);
        DisplayCurrentLine();
    }

    private void NextDialogueLine()
    {
        currentLineIndex++;
        if (currentLineIndex < conversation.Length)
        {
            DisplayCurrentLine();
        }
        else
        {
            if (GameHUDManager.Instance != null) GameHUDManager.Instance.MarkNimaTalked();
            EndDialogue();
        }
    }

    private void DisplayCurrentLine()
    {
        if (contentText != null)
        {
            contentText.text = conversation[currentLineIndex].text;
        }

        if (dialoguePanelImage != null && conversation[currentLineIndex].dialogueBoxSprite != null)
        {
            dialoguePanelImage.sprite = conversation[currentLineIndex].dialogueBoxSprite;
        }
    }

    private void EndDialogue()
    {
        isDialogueActive = false;
        cooldownTimer = 0.4f;
        SafeSetActive(dialoguePanel, false);
        if (GameHUDManager.Instance != null) GameHUDManager.Instance.SetDarkBackground(false);
        if (isPlayerInRange) SafeSetActive(interactionPrompt, true);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            if (!isDialogueActive) SafeSetActive(interactionPrompt, true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            isDialogueActive = false;
            SafeSetActive(dialoguePanel, false);
            SafeSetActive(interactionPrompt, false);
            if (GameHUDManager.Instance != null) GameHUDManager.Instance.SetDarkBackground(false);
        }
    }

    private void SafeSetActive(GameObject obj, bool state)
    {
        try
        {
            if (obj != null && obj.gameObject != null) obj.SetActive(state);
        }
        catch { }
    }
}