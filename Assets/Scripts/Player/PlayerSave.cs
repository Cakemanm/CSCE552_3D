using System.Collections.Generic;
using UnityEngine;

// Saves the player's progress when resting and when leaving the scene; loads it on start.
// DefaultExecutionOrder(100) makes this Start run AFTER the other scripts' Start,
// so loaded values replace their starting defaults instead of being overwritten by them.
[DefaultExecutionOrder(100)]
public class PlayerSave : MonoBehaviour
{
    private PlayerStats stats;
    private PlayerWallet wallet;
    private PlayerAbilities abilities;
    private PlayerRespawn respawn;
    private Health health;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
        wallet = GetComponent<PlayerWallet>();
        abilities = GetComponent<PlayerAbilities>();
        respawn = GetComponent<PlayerRespawn>();
        health = GetComponent<Health>();
    }

    void OnEnable()
    {
        respawn.Rested += Save;
    }

    void OnDisable()
    {
        respawn.Rested -= Save;
    }

    void Start()
    {
        SaveData data = SaveSystem.Load();
        if (data != null)
            Apply(data);
    }

    // Runs when the scene unloads (going to the main menu) or the game quits
    void OnDestroy()
    {
        Save();
    }

    public void Save()
    {
        SaveSystem.Save(Capture());
        Debug.Log("Saved to " + SaveSystem.FilePath);
    }

    SaveData Capture()
    {
        SaveData data = new SaveData();

        data.strength = stats.GetStat(Stat.Strength);
        data.agility = stats.GetStat(Stat.Agility);
        data.vitality = stats.GetStat(Stat.Vitality);
        data.insight = stats.GetStat(Stat.Insight);
        data.spirit = stats.GetStat(Stat.Spirit);
        data.investmentPoints = stats.InvestmentPoints;

        data.coins = wallet != null ? wallet.Coins : 0;
        data.abilities = new List<Ability>(abilities.UnlockedAbilities);

        data.litCampfires = respawn.GetLitCampfireIds();
        data.currentSpawn = respawn.CurrentSpawnId;

        return data;
    }

    void Apply(SaveData data)
    {
        stats.LoadFromSave(data);
        if (wallet != null) wallet.SetCoins(data.coins);
        abilities.SetAll(data.abilities);
        respawn.RestoreFromSave(data.litCampfires, data.currentSpawn);
        health.ResetHealth();

        Debug.Log("Loaded save");
    }

    [ContextMenu("Delete Save File")]
    void DeleteSave()
    {
        SaveSystem.Delete();
        Debug.Log("Save deleted");
    }
}
