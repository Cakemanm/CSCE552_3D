using UnityEngine;

// Player settings saved between play sessions (PlayerPrefs).
// "static" means there is only one copy, and any script can use it: GameSettings.MouseSensitivity
public static class GameSettings
{
    private const string SensitivityKey = "MouseSensitivity";
    private const string VolumeKey = "MasterVolume";

    // "float?" can also be null, meaning "not loaded from disk yet"
    private static float? sensitivity;
    private static float? volume;

    public static float MouseSensitivity
    {
        get
        {
            if (sensitivity == null) sensitivity = PlayerPrefs.GetFloat(SensitivityKey, 1f);
            return sensitivity.Value;
        }
        set
        {
            sensitivity = value;
            PlayerPrefs.SetFloat(SensitivityKey, value);
        }
    }

    public static float MasterVolume
    {
        get
        {
            if (volume == null) volume = PlayerPrefs.GetFloat(VolumeKey, 1f);
            return volume.Value;
        }
        set
        {
            volume = value;
            PlayerPrefs.SetFloat(VolumeKey, value);
            AudioListener.volume = value;
        }
    }

    public static void Save()
    {
        PlayerPrefs.Save();
    }

    // Unity calls this once when the game starts, so saved volume applies right away
    [RuntimeInitializeOnLoadMethod]
    private static void ApplyOnStartup()
    {
        AudioListener.volume = MasterVolume;
    }
}
