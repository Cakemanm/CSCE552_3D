using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class DialogueManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI bodyText;

    [Header("Automatic UI Search")]
    [SerializeField] private string dialoguePanelName = "DialoguePanel";
    [SerializeField] private string nameTextName = "NameText";
    [SerializeField] private string bodyTextName = "BodyText";

    [Header("Dialogue Settings")]
    [SerializeField] private float typingSpeed = 0.03f;

    [Header("Scene Transition")]
    [SerializeField] private string sceneToLoad;

    [Header("Player Menu Controller")]
    [SerializeField] private PlayerMenus playerMenus;

    private readonly Queue<string> sentences = new Queue<string>();

    private bool isTyping;
    private bool dialogueIsActive;
    private string currentSentence;
    private Action dialogueFinishedCallback;

    public bool IsDialogueActive => dialogueIsActive;

    private void Awake()
    {
        FindMissingReferences();

        if (playerMenus == null)
        {
            playerMenus = FindFirstObjectByType<PlayerMenus>();
        }

        ValidateReferences();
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

        // Keep the cursor available while dialogue is active.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void StartDialogue(
        string speakerName,
        string[] lines,
        Action onDialogueFinished = null
    )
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
            Debug.LogWarning(
                "This dialogue has no lines.",
                this
            );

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

        // Store the method that should run when the dialogue ends.
        dialogueFinishedCallback = onDialogueFinished;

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

            // Wait in real time because dialogue freezes the game.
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

        // Close the dialogue before loading the next scene.
        if (playerMenus != null && dialoguePanel != null)
        {
            playerMenus.Close(dialoguePanel);
        }

        // Store and clear the callback before invoking it.
        // This prevents it from being called twice.
        Action callback = dialogueFinishedCallback;
        dialogueFinishedCallback = null;

        callback?.Invoke();
    }

    public void LoadSceneAfterDialogue()
    {
        if (string.IsNullOrWhiteSpace(sceneToLoad))
        {
            Debug.Log(
                "No scene name has been assigned in the Scene To Load field.",
                this
            );

            return;
        }

        // Make sure the destination scene is included in the build settings.
        if (!Application.CanStreamedLevelBeLoaded(sceneToLoad))
        {
            Debug.LogError(
                $"The scene '{sceneToLoad}' could not be loaded. " +
                "Make sure it has been added to the Build Settings.",
                this
            );

            return;
        }

        SceneManager.LoadScene(sceneToLoad);
    }

    private void OnDestroy()
    {
        if (dialogueIsActive &&
            playerMenus != null &&
            dialoguePanel != null &&
            playerMenus.IsOpen(dialoguePanel))
        {
            playerMenus.Close(dialoguePanel);
        }
    }

    private void FindMissingReferences()
    {
        if (playerMenus == null)
        {
            playerMenus = FindFirstObjectByType<PlayerMenus>();
        }

        if (dialoguePanel == null)
        {
            dialoguePanel = FindGameObjectIncludingInactive(
                dialoguePanelName
            );
        }

        if (nameText == null)
        {
            nameText = FindTextIncludingInactive(nameTextName);
        }

        if (bodyText == null)
        {
            bodyText = FindTextIncludingInactive(bodyTextName);
        }

        // If NameText was not found, use the first TMP text
        // that is not the body text.
        if (nameText == null)
        {
            TextMeshProUGUI[] allTextElements =
                FindObjectsByType<TextMeshProUGUI>(
                    FindObjectsInactive.Include,
                    FindObjectsSortMode.None
                );

            foreach (TextMeshProUGUI textElement in allTextElements)
            {
                if (textElement != bodyText)
                {
                    nameText = textElement;
                    break;
                }
            }
        }

        // If BodyText was not found, use another available TMP text.
        if (bodyText == null)
        {
            TextMeshProUGUI[] allTextElements =
                FindObjectsByType<TextMeshProUGUI>(
                    FindObjectsInactive.Include,
                    FindObjectsSortMode.None
                );

            foreach (TextMeshProUGUI textElement in allTextElements)
            {
                if (textElement != nameText)
                {
                    bodyText = textElement;
                    break;
                }
            }
        }
    }

    private GameObject FindGameObjectIncludingInactive(string objectName)
    {
        if (string.IsNullOrWhiteSpace(objectName))
        {
            return null;
        }

        GameObject[] allObjects =
            FindObjectsByType<GameObject>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (GameObject foundObject in allObjects)
        {
            if (foundObject.name == objectName)
            {
                return foundObject;
            }
        }

        return null;
    }

    private TextMeshProUGUI FindTextIncludingInactive(string objectName)
    {
        if (string.IsNullOrWhiteSpace(objectName))
        {
            return null;
        }

        TextMeshProUGUI[] allTextElements =
            FindObjectsByType<TextMeshProUGUI>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

        foreach (TextMeshProUGUI textElement in allTextElements)
        {
            if (textElement.name == objectName)
            {
                return textElement;
            }
        }

        return null;
    }

    private void ValidateReferences()
    {
        if (dialoguePanel == null)
        {
            Debug.LogError(
                $"DialogueManager could not find a dialogue panel named " +
                $"'{dialoguePanelName}'. Assign it in the Inspector or rename " +
                "the panel.",
                this
            );
        }

        if (nameText == null)
        {
            Debug.LogError(
                $"DialogueManager could not find a TextMeshProUGUI object named " +
                $"'{nameTextName}'. Assign it in the Inspector or rename " +
                "the object.",
                this
            );
        }

        if (bodyText == null)
        {
            Debug.LogError(
                $"DialogueManager could not find a TextMeshProUGUI object named " +
                $"'{bodyTextName}'. Assign it in the Inspector or rename " +
                "the object.",
                this
            );
        }

        if (playerMenus == null)
        {
            Debug.LogError(
                "DialogueManager could not find a PlayerMenus component.",
                this
            );
        }
    }
}