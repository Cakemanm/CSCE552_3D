using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Goes on the Canvas in the MainMenu scene
public class MainMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject buttonGroup;
    [SerializeField] private SettingsMenu settings;
    [SerializeField] private ControlsMenu controls;
    [SerializeField] private GameObject creditsPanel;

    [Header("Buttons")]
    [SerializeField] private Button playButton;        // continues if a save exists
    [SerializeField] private Button newGameButton;     // optional: deletes the save and starts over
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button controlsButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button creditsBackButton;

    [Header("Scenes")]
    [SerializeField] private string gameScene = "SampleScene";   // the exact name of your game scene

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        buttonGroup.SetActive(true);
        settings.gameObject.SetActive(false);
        controls.gameObject.SetActive(false);
        creditsPanel.SetActive(false);

        // "Continue" when there's a save to continue from
        playButton.GetComponentInChildren<TextMeshProUGUI>().text = SaveSystem.HasSave ? "Continue" : "Play";

        playButton.onClick.AddListener(() => GameFlow.LoadScene(gameScene));
        settingsButton.onClick.AddListener(() => settings.Open(buttonGroup));
        controlsButton.onClick.AddListener(() => controls.Open(buttonGroup));
        creditsButton.onClick.AddListener(() => ShowCredits(true));
        creditsBackButton.onClick.AddListener(() => ShowCredits(false));
        quitButton.onClick.AddListener(GameFlow.Quit);

        if (newGameButton != null)
            newGameButton.onClick.AddListener(NewGame);
    }

    void NewGame()
    {
        SaveSystem.Delete();
        GameFlow.LoadScene(gameScene);
    }

    void ShowCredits(bool show)
    {
        creditsPanel.SetActive(show);
        buttonGroup.SetActive(!show);
    }
}
