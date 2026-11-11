using UnityEngine;
using UnityEngine.UI;

// One settings panel, reused by both the main menu and the pause menu
public class SettingsMenu : MonoBehaviour
{
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Button backButton;

    private GameObject returnTo;   // the panel to show again when Back is pressed

    void Awake()
    {
        sensitivitySlider.minValue = 0.1f;
        sensitivitySlider.maxValue = 3f;
        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;

        // When a slider moves, save the new value straight into GameSettings
        sensitivitySlider.onValueChanged.AddListener(value => GameSettings.MouseSensitivity = value);
        volumeSlider.onValueChanged.AddListener(value => GameSettings.MasterVolume = value);
        backButton.onClick.AddListener(Back);
    }

    void OnEnable()
    {
        // Show the saved values each time the panel opens
        sensitivitySlider.SetValueWithoutNotify(GameSettings.MouseSensitivity);
        volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
    }

    // Hide the calling panel and show settings in its place
    public void Open(GameObject fromPanel)
    {
        returnTo = fromPanel;
        fromPanel.SetActive(false);
        gameObject.SetActive(true);
    }

    void Back()
    {
        GameSettings.Save();
        gameObject.SetActive(false);
        if (returnTo != null) returnTo.SetActive(true);
    }
}
