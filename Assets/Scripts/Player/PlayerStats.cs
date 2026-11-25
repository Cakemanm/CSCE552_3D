using UnityEngine;

public enum Stat { Strength, Agility, Vitality, Insight, Spirit }

[RequireComponent(typeof(Health))]
public class PlayerStats : MonoBehaviour
{
    [Header("Character Stats")]
    [SerializeField] private int strength = 0;
    [SerializeField] private int agility = 0;
    [SerializeField] private int vitality = 0;
    [SerializeField] private int insight = 0;
    [SerializeField] private int spirit = 0;

    [Header("Base Vitals")]
    [SerializeField] private int baseHealth = 10;
    [SerializeField] private int baseDamageDie = 4;  // d4
    [SerializeField] private int baseActionPoints = 8;
    [SerializeField] private float baseCritChance = 0.05f;   // 5%
    [SerializeField] private float baseCritMultiplier = 2f;  // x2

    [Header("Bonus per Stat Point")]
    [SerializeField] private int damagePerStrength = 1;
    [SerializeField] private float speedPerAgility = 0.05f;  // +5%
    [SerializeField] private int healthPerVitality = 2;
    [SerializeField] private int actionPointsPerInsight = 2;
    [SerializeField] private float critPerSpirit = 0.03f;  // +3%

    [Header("Investment")]
    [SerializeField] private int investmentPoints = 0;  // unspent points
    [SerializeField] private int maxStatLevel = 10;
    [SerializeField] private int pointsPerLevel = 5;

    public int InvestmentPoints => investmentPoints;
    public int MaxStatLevel => maxStatLevel;
    public int SpentPoints => strength + agility + vitality + insight + spirit;
    public int Level => SpentPoints / pointsPerLevel;

    private Health health;

    public int MaxHealth => baseHealth + (vitality * healthPerVitality);
    public int BonusDamage => strength * damagePerStrength;
    public float SpeedMultiplier => 1f + agility * speedPerAgility;
    public int MaxActionPoints => baseActionPoints + insight * actionPointsPerInsight;
    public float CritChance => Mathf.Clamp01(baseCritChance + spirit * critPerSpirit);

    public int CurrentActionPoints { get; private set; }

    public int DamageDie => baseDamageDie;
    public float CritMultiplier => baseCritMultiplier;

    public event System.Action StatsChanged;

    void Awake()
    {
        health = GetComponent<Health>();
    }

    void Start()
    {
        CurrentActionPoints = MaxActionPoints;
        ApplyStats();
    }

    public int GetStat(Stat stat)
    {
        switch (stat)
        {
            case Stat.Strength: return strength;
            case Stat.Agility: return agility;
            case Stat.Vitality: return vitality;
            case Stat.Insight: return insight;
            case Stat.Spirit: return spirit;
        }
        return 0;
    }

    void ApplyStats()
    {
        health.SetMaxHealth(MaxHealth);
        CurrentActionPoints = Mathf.Min(CurrentActionPoints, MaxActionPoints);

        Debug.Log($"Stats: HP {MaxHealth} | Damage d{baseDamageDie}+{BonusDamage} | " +
                  $"Speed x{SpeedMultiplier:F2} | AP {MaxActionPoints} | Crit {CritChance:P0}");
        StatsChanged?.Invoke();
    }

    public void AddInvestmentPoints(int amount)
    {
        investmentPoints += amount;
        Debug.Log($"Gained {amount} IP (Now {investmentPoints})");
    }

    public bool CanInvest(Stat stat)
    {
        return investmentPoints > 0 && GetStat(stat) < maxStatLevel;
    }

    public bool TryInvest(Stat stat)
    {
        if (!CanInvest(stat)) return false;

        investmentPoints--;
        AddStat(stat, 1);
        return true;
    }

    public void AddStat(Stat stat, int amount)
    {
        switch (stat)
        {
            case Stat.Strength: strength += amount; break;
            case Stat.Agility: agility += amount; break;
            case Stat.Vitality: vitality += amount; break;
            case Stat.Insight: insight += amount; break;
            case Stat.Spirit: spirit += amount; break;
        }
        ApplyStats();
    }

    public int RollDamage(out bool isCrit)
    {
        int damage = Random.Range(1, baseDamageDie + 1) + BonusDamage;  // d4 = 1 to 4

        isCrit = Random.value < CritChance;
        if (isCrit)
            damage = Mathf.RoundToInt(damage * baseCritMultiplier);

        return damage;
    }

    public bool TrySpendActionPoints(int amount)
    {
        if (CurrentActionPoints < amount) return false; // not enough
        CurrentActionPoints -= amount;
        return true;
    }

    public void RestoreActionPoints(int amount)
    {
        CurrentActionPoints = Mathf.Min(CurrentActionPoints + amount, MaxActionPoints);
    }

    // runs when value is changed in Inspector for testing in play mode
    void OnValidate()
    {
        if (Application.isPlaying && health != null)
            ApplyStats();
    }

    // Testing menu
    [ContextMenu("Test: Spend 1 AP")]
    void TestSpendAP()
    {
        TrySpendActionPoints(1);
    }

    [ContextMenu("Test: Restore 1 AP")]
    void TestRestoreAP()
    {
        RestoreActionPoints(1);
    }

    [ContextMenu("Test: Add 1 IP")]
    void TestAddIP()
    {
        AddInvestmentPoints(1);
    }

    public void LoadFromSave (SaveData data)
    {
        strength = data.strength;
        agility = data.agility;
        vitality = data.vitality;
        insight = data.insight;
        spirit = data.spirit;
        investmentPoints = data.investmentPoints;

        ApplyStats();
        CurrentActionPoints = MaxActionPoints;
    }
}
