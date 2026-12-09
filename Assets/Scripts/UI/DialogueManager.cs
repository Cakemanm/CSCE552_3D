using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI bodyText;

    [Header("Dialogue Settings")]
    [SerializeField] private float typingSpeed = 0.03f;

    [Header("Player Menu Controller")]
    [SerializeField] private PlayerMenus playerMenus;

    private readonly Queue<string> sentences = new Queue<string>();

    private bool isTyping;
    private bool dialogueIsActive;
    private string currentSentence;

    public bool IsDialogueActive => dialogueIsActive;

    private void Awake()
    {
        if (playerMenus == null)
        {
            playerMenus = FindFirstObjectByType<PlayerMenus>();
        }
    }

    private void Start()
    {
        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }
    }

    private void Update()
    {
        if (!dialogueIsActive)
        {
            return;
        }

        bool advancePressed = false;

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            advancePressed = true;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            advancePressed = true;
        }

        if (advancePressed)
        {
            AdvanceDialogue();
        }
    }

    private void LateUpdate()
    {
        if (!dialogueIsActive)
        {
            return;
        }

        // Extra protection in case another script tries to lock the cursor.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartDialogue(string speakerName, string[] lines)
    {
        if (dialogueIsActive)
        {
            return;
        }

        if (dialoguePanel == null ||
            nameText == null ||
            bodyText == null)
        {
            Debug.LogError(
                "DialogueManager is missing one or more UI references.",
                this
            );

            return;
        }

        if (playerMenus == null)
        {
            Debug.LogError(
                "DialogueManager is missing a PlayerMenus reference.",
                this
            );

            return;
        }

        if (lines == null || lines.Length == 0)
        {
            Debug.LogWarning("This dialogue has no lines.", this);
            return;
        }

        sentences.Clear();

        foreach (string line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                sentences.Enqueue(line);
            }
        }

        if (sentences.Count == 0)
        {
            Debug.LogWarning(
                "This dialogue contains no valid lines.",
                this
            );

            return;
        }

        // Dialogue becomes a non-closable menu.
        //
        // freezeTime = true stops the game while dialogue is active.
        // closable = false prevents Escape from closing it.
        bool opened = playerMenus.Open(
            dialoguePanel,
            freezeTime: true,
            closable: false
        );

        if (!opened)
        {
            Debug.LogWarning(
                "Dialogue could not open because another menu is already open.",
                this
            );

            return;
        }

        dialogueIsActive = true;
        nameText.text = speakerName;

        DisplayNextSentence();
    }

    private void AdvanceDialogue()
    {
        if (isTyping)
        {
            FinishTypingCurrentSentence();
        }
        else
        {
            DisplayNextSentence();
        }
    }

    private void FinishTypingCurrentSentence()
    {
        StopAllCoroutines();

        bodyText.text = currentSentence;
        isTyping = false;
    }

    private void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }

        currentSentence = sentences.Dequeue();

        StopAllCoroutines();
        StartCoroutine(TypeSentence(currentSentence));
    }

    private IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        bodyText.text = string.Empty;

        foreach (char letter in sentence)
        {
            bodyText.text += letter;

            // Use realtime waiting because the game is paused with
            // Time.timeScale = 0.
            if (typingSpeed > 0f)
            {
                yield return new WaitForSecondsRealtime(typingSpeed);
            }
            else
            {
                yield return null;
            }
        }

        isTyping = false;
    }

    private void EndDialogue()
    {
        StopAllCoroutines();

        isTyping = false;
        currentSentence = string.Empty;
        sentences.Clear();

        dialogueIsActive = false;

        // PlayerMenus restores gameplay controls, cursor, and time.
        playerMenus.Close(dialoguePanel);
    }

    private void OnDestroy()
    {
        if (dialogueIsActive &&
            playerMenus != null &&
            playerMenus.IsOpen(dialoguePanel))
        {
            playerMenus.Close(dialoguePanel);
        }
    }
}