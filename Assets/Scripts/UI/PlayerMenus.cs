using UnityEngine;

// The single owner of "a menu is open": one menu at a time, cursor, controls and time freeze
public class PlayerMenus : MonoBehaviour
{
    private GameObject openPanel;   // the menu that's open, or null

    private PlayerLook look;
    private PlayerAttack attack;

    public bool AnyOpen => openPanel != null;

    void Awake()
    {
        look = GetComponent<PlayerLook>();
        attack = GetComponent<PlayerAttack>();
    }

    public bool IsOpen(GameObject panel)
    {
        return openPanel == panel;
    }

    public bool Open(GameObject panel, bool freezeTime)
    {
        if (openPanel != null) return false;   // another menu is already open

        openPanel = panel;
        panel.SetActive(true);
        SetGameplayControls(false);
        Time.timeScale = freezeTime ? 0f : 1f;
        return true;
    }

    public void Close(GameObject panel)
    {
        if (openPanel != panel) return;   // only the open menu can be closed

        openPanel = null;
        panel.SetActive(false);
        SetGameplayControls(true);
        Time.timeScale = 1f;
    }

    void SetGameplayControls(bool on)
    {
        look.enabled = on;
        attack.enabled = on;
        Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !on;
    }
}