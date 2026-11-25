using UnityEngine;
using UnityEngine.UI;

// "You Died" screen with Respawn and Quit. Goes on the Player.
public class DeathScreen : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject panel;
    [SerializeField] private CanvasGroup fadeGroup;   // on the panel, used to fade it in

    [Header("Buttons")]
    [SerializeField] private Button respawnButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button mainMenuButton;   // optional

    [Header("Timing")]
    [SerializeField] private float showDelay = 1.5f;  // pause before the screen appears
    [SerializeField] private float fadeTime = 1f;

    [Header("Scenes")]
    [SerializeField] private string mainMenuScene = "MainMenu";

    private Health health;
    private PlayerMenus menus;
    private PlayerRespawn respawn;
    private float fadeStartTime;

    void Awake()
    {
        health = GetComponent<Health>();
        menus = GetComponent<PlayerMenus>();
        respawn = GetComponent<PlayerRespawn>();
    }

    void Start()
    {
        panel.SetActive(false);

        respawnButton.onClick.AddListener(Respawn);
        quitButton.onClick.AddListener(GameFlow.Quit);
        if (mainMenuButton != null)
            mainMenuButton.onClick.AddListener(() => GameFlow.LoadScene(mainMenuScene));
    }

    void OnEnable()
    {
        health.Died += OnDied;
    }

    void OnDisable()
    {
        health.Died -= OnDied;
    }

    void OnDied()
    {
        Invoke(nameof(Show), showDelay);
    }

    void Show()
    {
        menus.CloseCurrent();   // close the pause or character sheet if one was opened meanwhile
        menus.Open(panel, freezeTime: true, closable: false);   // Esc can't close it

        fadeGroup.alpha = 0f;
        fadeStartTime = Time.unscaledTime;
    }

    void Update()
    {
        // Fade in using real time, since game time is frozen while this is open
        if (menus.IsOpen(panel) && fadeGroup.alpha < 1f)
            fadeGroup.alpha = Mathf.Clamp01((Time.unscaledTime - fadeStartTime) / fadeTime);
    }

    void Respawn()
    {
        menus.Close(panel);
        respawn.Respawn();
    }
}
