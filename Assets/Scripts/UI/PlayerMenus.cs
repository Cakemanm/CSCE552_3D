using UnityEngine;
using UnityEngine.InputSystem;

// The single owner of "a menu is open": one menu at a time, cursor, controls and time freeze
public class PlayerMenus : MonoBehaviour
{
    // Scripts switched off while any menu is open (PlayerLook, PlayerAttack, PlayerFirebolt...).
    // Leave empty to use PlayerLook and PlayerAttack.
    [SerializeField] private Behaviour[] disableInMenus;

    private GameObject openPanel;   // the menu that's open, or null
    private bool openPanelClosable; // can Esc close it? (the death screen can't be)

    public bool AnyOpen => openPanel != null;

    void Awake()
    {
        if (disableInMenus == null || disableInMenus.Length == 0)
            disableInMenus = new Behaviour[] { GetComponent<PlayerLook>(), GetComponent<PlayerAttack>() };
    }

    public bool IsOpen(GameObject panel)
    {
        return openPanel == panel;
    }

    // "closable = true" is a default value: callers can leave it out
    public bool Open(GameObject panel, bool freezeTime, bool closable = true)
    {
        if (openPanel != null) return false;   // another menu is already open

        openPanel = panel;
        openPanelClosable = closable;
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

    // Closes whatever menu is open, if it allows it (used by Esc)
    public void CloseCurrent()
    {
        if (openPanel != null && openPanelClosable)
            Close(openPanel);
    }

    void SetGameplayControls(bool on)
    {
        foreach (Behaviour script in disableInMenus)
        {
            if (script != null) script.enabled = on;
        }

        Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !on;
    }

    void Update()
    {
        // In the editor, Esc always frees the cursor. Clicking back into the game re-locks it.
        if (!AnyOpen && Cursor.lockState != CursorLockMode.Locked
            && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}
