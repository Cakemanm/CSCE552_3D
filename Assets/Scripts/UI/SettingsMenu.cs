using UnityEngine;
using UnityEngine.UI;

// One settings panel, reused by both the main menu and the pause menu.
// ": SubMenu" means it inherits Open and Back from SubMenu.
public class SettingsMenu : SubMenu
{
    [SerializeField] private Slider sensitivitySlider;
    [SerializeField] private Slider volumeSlider;

    protected override void Awake()
    {
        base.Awake();   // run SubMenu's Awake too (connects the Back button)

        sensitivitySlider.minValue = 0.1f;
        sensitivitySlider.maxValue = 3f;
        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;

        sensitivitySlider.onValueChanged.AddListener(value => GameSettings.MouseSensitivity = value);
        volumeSlider.onValueChanged.AddListener(value => GameSettings.MasterVolume = value);
    }

    void OnEnable()
    {
        sensitivitySlider.SetValueWithoutNotify(GameSettings.MouseSensitivity);
        volumeSlider.SetValueWithoutNotify(GameSettings.MasterVolume);
    }

    protected override void Back()
    {
        GameSettings.Save();
        base.Back();
    }
}
