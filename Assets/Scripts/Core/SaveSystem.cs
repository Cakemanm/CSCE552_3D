using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Everything that gets written to the save file.
// Plain public fields are fine here: this class only holds data.
[System.Serializable]
public class SaveData
{
    public int strength;
    public int agility;
    public int vitality;
    public int insight;
    public int spirit;
    public int investmentPoints;
    public int coins;
    public List<Ability> abilities = new List<Ability>();
    public List<string> litCampfires = new List<string>();
    public string currentSpawn = "";
}

// Reads and writes the save file as JSON text
public static class SaveSystem
{
    // persistentDataPath is a folder Unity guarantees you can write to on every platform
    public static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

    public static bool HasSave => File.Exists(FilePath);

    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);   // true = readable formatting
        File.WriteAllText(FilePath, json);
    }

    public static SaveData Load()
    {
        if (!HasSave) return null;

        string json = File.ReadAllText(FilePath);
        return JsonUtility.FromJson<SaveData>(json);
    }

    public static void Delete()
    {
        if (HasSave) File.Delete(FilePath);
    }
}
