using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CharacterSheet : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI headerText;
    [SerializeField] private StatRow[] statRows;
    [SerializeField] private TextMeshProUGUI abilitiesText;   // list of unlocked and locked abilities

    [Header("Investing")]
    [SerializeField] private bool requireCampfire = false;

    public bool AtCampfire { get; set; }
    public bool InvestingAllowed => !requireCampfire || AtCampfire;

    private PlayerStats stats;
    private Health health;
    private PlayerMenus menus;
    private PlayerAbilities abilities;
    private PlayerRespawn respawn;
    private PlayerWallet wallet;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
        health = GetComponent<Health>();
        menus = GetComponent<PlayerMenus>();
        abilities = GetComponent<PlayerAbilities>();
        respawn = GetComponent<PlayerRespawn>();
        wallet = GetComponent<PlayerWallet>();
    }

    void Start()
    {
        foreach (StatRow row in statRows)
            row.Init(stats, this);

        panel.SetActive(false);
    }

    public void OnCharacterSheet(InputValue value)
    {
        if (!value.isPressed) return;

        if (menus.IsOpen(panel))
            menus.Close(panel);
        else
            Open();
    }

    public void Open()
    {
        // Freeze time only when opened at a campfire (resting)
        menus.Open(panel, freezeTime: AtCampfire);
    }

    void Update()
    {
        if (!menus.IsOpen(panel)) return;

        headerText.text = BuildHeader();
        foreach (StatRow row in statRows)
            row.Refresh();
        abilitiesText.text = BuildAbilities();
    }

    string BuildHeader()
    {
        string spawnName = respawn.CurrentSpawn != null ? respawn.CurrentSpawn.DisplayName : "None";
        int coins = wallet != null ? wallet.Coins : 0;
        string investNote = InvestingAllowed ? "" : "\n<i>Rest at a campfire to invest</i>";

        return
            $"<b>LEVEL {stats.Level}</b><pos=55%>IP: {stats.InvestmentPoints}\n" +
            $"Health<pos=55%>{health.CurrentHealth} / {health.MaxHealth}\n" +
            $"Action Points<pos=55%>{stats.CurrentActionPoints} / {stats.MaxActionPoints}\n" +
            $"Coins<pos=55%>{coins}\n" +
            $"Spawn Point<pos=55%>{spawnName}\n" +
            "\n<b>STATS</b>" + investNote;
    }

    string BuildAbilities()
    {
        string text = "<b>ABILITIES</b>\n";

        // Go through every ability that exists, so locked ones show too
        foreach (Ability ability in System.Enum.GetValues(typeof(Ability)))
        {
            string name = TextUtils.Nicify(ability.ToString());

            if (abilities.Has(ability))
                text += name + "\n";
            else
                text += $"<color=#777777>{name} (locked)</color>\n";
        }

        return text;
    }
}
