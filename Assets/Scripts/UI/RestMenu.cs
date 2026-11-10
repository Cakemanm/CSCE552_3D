using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RestMenu : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private Transform travelList;        // buttons are created in here
    [SerializeField] private Button travelButtonPrefab;
    [SerializeField] private Button levelUpButton;
    [SerializeField] private Button leaveButton;
    [SerializeField] private float leaveDistance = 4f;    // walking this far away ends "at the campfire"

    private PlayerRespawn respawn;
    private CharacterSheet sheet;
    private PlayerMenus menus;

    private Campfire restingAt;   // the fire we're at, or null

    void Awake()
    {
        respawn = GetComponent<PlayerRespawn>();
        sheet = GetComponent<CharacterSheet>();
        menus = GetComponent<PlayerMenus>();
    }

    void Start()
    {
        panel.SetActive(false);
        levelUpButton.onClick.AddListener(OpenLevelUp);
        leaveButton.onClick.AddListener(Close);
    }

    // ---------- Opening and closing ----------

    public void Open(Campfire fire)
    {
        restingAt = fire;
        sheet.AtCampfire = true;

        titleText.text = "Resting at " + fire.DisplayName;
        BuildTravelList(fire);
        menus.Open(panel, freezeTime: true);
    }

    public void Close()
    {
        menus.Close(panel);
    }

    // ---------- Buttons ----------

    void BuildTravelList(Campfire current)
    {
        // Clear the buttons from last time
        foreach (Transform child in travelList)
            Destroy(child.gameObject);

        // One button per unlocked fire, except the one we're at
        foreach (Campfire fire in respawn.UnlockedCampfires)
        {
            if (fire == current) continue;

            Button button = Instantiate(travelButtonPrefab, travelList);
            button.GetComponentInChildren<TextMeshProUGUI>().text = fire.DisplayName;
            button.onClick.AddListener(() => TravelTo(fire));
        }
    }

    void TravelTo(Campfire fire)
    {
        Close();
        respawn.TeleportTo(fire);
        restingAt = fire;   // you arrive beside the new fire
    }

    void OpenLevelUp()
    {
        Close();
        sheet.Open();   // still at the campfire, so time stays frozen
    }

    // ---------- Leaving the fire ----------

    void Update()
    {
        if (restingAt == null) return;

        float distance = Vector3.Distance(transform.position, restingAt.transform.position);
        if (distance > leaveDistance)
        {
            restingAt = null;
            sheet.AtCampfire = false;
        }
    }
}