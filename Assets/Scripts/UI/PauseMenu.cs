using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

// Esc pause screen. Goes on the Player (input arrives through Player Input).
public class PauseMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;    // the whole pause screen
    [SerializeField] private GameObject buttonGroup;   // holds the four buttons
    [SerializeField] private SettingsMenu settings;    // settings panel, inside pausePanel

    [Header("Buttons")]
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button mainMenuButton;
    [SerializeField] private Button quitButton;

    [Header("Scenes")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private PlayerMenus menus;

    void Awake()
    {
        menus = GetComponent<PlayerMenus>();
    }

    void Start()
    {
        pausePanel.SetActive(false);

        resumeButton.onClick.AddListener(Resume);
        settingsButton.onClick.AddListener(() => settings.Open(buttonGroup));
        mainMenuButton.onClick.AddListener(() => GameFlow.LoadScene(mainMenuScene));
        quitButton.onClick.AddListener(GameFlow.Quit);
    }

    public void OnPause(InputValue value)
    {
        if (!value.isPressed) return;

        if (menus.IsOpen(pausePanel))
            Resume();
        else if (menus.AnyOpen)
            menus.CloseCurrent();   // Esc first backs out of any other menu
        else
            Pause();
    }

    void Pause()
    {
        // Always open on the main buttons, not wherever we left off
        buttonGroup.SetActive(true);
        settings.gameObject.SetActive(false);

        menus.Open(pausePanel, freezeTime: true);
    }

    void Resume()
    {
        menus.Close(pausePanel);
    }
}
