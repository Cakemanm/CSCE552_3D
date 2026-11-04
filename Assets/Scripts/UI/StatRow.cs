using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StatRow : MonoBehaviour
{
    [SerializeField] private Stat stat;                 // choose from a dropdown in the Inspector
    [SerializeField] private TextMeshProUGUI label;
    [SerializeField] private Button investButton;

    private PlayerStats stats;
    private CharacterSheet sheet;

    public void Init(PlayerStats playerStats, CharacterSheet characterSheet)
    {
        stats = playerStats;
        sheet = characterSheet;
        investButton.onClick.AddListener(Invest);
    }

    void Invest()
    {
        stats.TryInvest(stat);
    }

    public void Refresh()
    {
        label.text = $"{stat}  {stats.GetStat(stat)} / {stats.MaxStatLevel}<pos=55%>{EffectText()}";
        investButton.interactable = sheet.InvestingAllowed && stats.CanInvest(stat);
    }

    string EffectText()
    {
        switch (stat)
        {
            case Stat.Strength: return $"Damage d{stats.DamageDie} + {stats.BonusDamage}";
            case Stat.Agility: return $"Speed x{stats.SpeedMultiplier:F2}";
            case Stat.Vitality: return $"Max HP {stats.MaxHealth}";
            case Stat.Insight: return $"Max AP {stats.MaxActionPoints}";
            case Stat.Spirit: return $"Crit {stats.CritChance * 100:F0}% (x{stats.CritMultiplier})";
        }
        return "";
    }
}