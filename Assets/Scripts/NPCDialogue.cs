using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    [Header("UI")]
    public GameObject dialogPanel;
    public GameObject pressEText;

    public TMP_Text npcNameText;
    public TMP_Text dialogueText;

    public Button nextButton;

    [Header("NPC")]
    public string npcName = "Warga Desa";

    [TextArea(3,5)]
    public string[] dialogues;

    private int dialogueIndex = 0;

    private bool playerInRange = false;
    private bool dialogueActive = false;

    private PlayerController playercontroller;

    private void Start()
    {
        dialogPanel.SetActive(false);
        pressEText.SetActive(false);

        nextButton.onClick.AddListener(NextDialogue);
    }

    private void Update()
    {
        if (playerInRange && !dialogueActive && Input.GetKeyDown(KeyCode.E))
        {
            OpenDialogue();
        }
    }

    private void OpenDialogue()
    {
        Debug.Log("Talking to: " + gameObject.name);

        dialogueActive = true;

        dialogPanel.SetActive(true);
        pressEText.SetActive(false);

        npcNameText.text = npcName;

        dialogueIndex = 0;
        dialogueText.text = dialogues[dialogueIndex];

        nextButton.onClick.RemoveAllListeners();
        nextButton.onClick.AddListener(NextDialogue);

        if (playercontroller != null)
            playercontroller.enabled = false;
    }

    public void NextDialogue()
    {
        dialogueIndex++;

        if (dialogueIndex < dialogues.Length)
        {
            dialogueText.text = dialogues[dialogueIndex];
        }
        else
        {
            CloseDialogue();
        }
    }

    private void CloseDialogue()
    {
        dialogPanel.SetActive(false);

        dialogueActive = false;

        if (playercontroller != null)
            playercontroller.enabled = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            pressEText.SetActive(true);

            playercontroller = other.GetComponent<PlayerController>();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            pressEText.SetActive(false);

            if (dialogueActive)
                CloseDialogue();
        }
    }
}