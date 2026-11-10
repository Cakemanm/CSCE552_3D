using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CharacterSheet : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI headerText;
    [SerializeField] private StatRow[] statRows;

    [Header("Investing")]
    [SerializeField] private bool requireCampfire = false;   // turn on once campfires exist

    public bool AtCampfire { get; set; }   // a campfire will set this later
    public bool InvestingAllowed => !requireCampfire || AtCampfire;

    private PlayerStats stats;
    private Health health;
    private PlayerMenus menus;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
        health = GetComponent<Health>();
        menus = GetComponent<PlayerMenus>();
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
    }

    string BuildHeader()
    {
        string investNote = InvestingAllowed ? "" : "\n<i>Rest at a campfire to invest</i>";

        return
            $"<b>LEVEL {stats.Level}</b><pos=55%>Investment Points: {stats.InvestmentPoints}\n" +
            $"Health<pos=55%>{health.CurrentHealth} / {health.MaxHealth}\n" +
            $"Action Points<pos=55%>{stats.CurrentActionPoints} / {stats.MaxActionPoints}\n" +
            "\n<b>STATS</b>" + investNote;
    }
}