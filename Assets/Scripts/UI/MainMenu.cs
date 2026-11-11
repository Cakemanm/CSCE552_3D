using UnityEngine;
using UnityEngine.UI;

// Goes on the Canvas in the MainMenu scene
public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject buttonGroup;   // Play / Settings / Credits / Quit
    [SerializeField] private SettingsMenu settings;
    [SerializeField] private GameObject creditsPanel;

    [Header("Buttons")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button creditsBackButton;

    [Header("Scenes")]
    [SerializeField] private string gameScene = "SampleScene";   // the exact name of your game scene

    void Start()
    {
        // Coming back from the game: free the cursor and make sure time runs
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        buttonGroup.SetActive(true);
        settings.gameObject.SetActive(false);
        creditsPanel.SetActive(false);

        playButton.onClick.AddListener(() => GameFlow.LoadScene(gameScene));
        settingsButton.onClick.AddListener(() => settings.Open(buttonGroup));
        creditsButton.onClick.AddListener(() => ShowCredits(true));
        creditsBackButton.onClick.AddListener(() => ShowCredits(false));
        quitButton.onClick.AddListener(GameFlow.Quit);
    }

    void ShowCredits(bool show)
    {
        creditsPanel.SetActive(show);
        buttonGroup.SetActive(!show);
    }
}
