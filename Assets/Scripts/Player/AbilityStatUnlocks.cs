using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(PlayerStats), typeof(PlayerAbilities))]
public class AbilityStatUnlocks : MonoBehaviour
{
    [System.Serializable]
    public class StatUnlock
    {
        public Ability ability;
        public Stat stat;
        public int requiredPoints;
    }

    [SerializeField] private List<StatUnlock> unlocks = new List<StatUnlock>();

    private PlayerStats stats;
    private PlayerAbilities abilities;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
        abilities = GetComponent<PlayerAbilities>();
    }

    void OnEnable()
    {
        stats.StatsChanged += CheckUnlocks;
    }

    void OnDisable()
    {
        stats.StatsChanged -= CheckUnlocks;
    }

    void Start()
    {
        CheckUnlocks();
    }

    void CheckUnlocks()
    {
        foreach (StatUnlock unlock in unlocks)
        {
            if (stats.GetStat(unlock.stat) >= unlock.requiredPoints)
                abilities.Unlock(unlock.ability);
        }
    }
}