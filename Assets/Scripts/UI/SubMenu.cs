using UnityEngine;
using UnityEngine.UI;

// A panel opened from another menu that returns to it with Back (Settings, Controls...).
// Other menus "inherit" from this, so they all get Open and Back for free.
public class SubMenu : MonoBehaviour
{
    [SerializeField] private Button backButton;

    private GameObject returnTo;   // the panel to show again when Back is pressed

    // "virtual" means a child class may add to this method with "override"
    protected virtual void Awake()
    {
        backButton.onClick.AddListener(Back);
    }

    // Hide the calling panel and show this one in its place
    public void Open(GameObject fromPanel)
    {
        returnTo = fromPanel;
        fromPanel.SetActive(false);
        gameObject.SetActive(true);
    }

    protected virtual void Back()
    {
        gameObject.SetActive(false);
        if (returnTo != null) returnTo.SetActive(true);
    }
}
