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
    private PlayerLook look;
    private PlayerAttack attack;
    private bool isOpen;

    void Awake()
    {
        stats = GetComponent<PlayerStats>();
        health = GetComponent<Health>();
        look = GetComponent<PlayerLook>();
        attack = GetComponent<PlayerAttack>();
    }

    void Start()
    {
        foreach (StatRow row in statRows)
            row.Init(stats, this);

        SetOpen(false);
    }

    public void OnCharacterSheet(InputValue value)
    {
        if (value.isPressed)
            SetOpen(!isOpen);
    }

    public void SetOpen(bool open)
    {
        isOpen = open;
        panel.SetActive(open);

        // Free the cursor to click buttons; stop looking and attacking meanwhile
        look.enabled = !open;
        attack.enabled = !open;
        Cursor.lockState = open ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = open;
    }

    void Update()
    {
        if (!isOpen) return;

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