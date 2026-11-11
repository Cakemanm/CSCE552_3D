using UnityEngine;
using UnityEngine.SceneManagement;

// Loading scenes and quitting, usable from any menu: GameFlow.LoadScene("MainMenu")
public static class GameFlow
{
    public static void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;   // a paused game would otherwise stay frozen in the new scene
        SceneManager.LoadScene(sceneName);
    }

    public static void Quit()
    {
#if UNITY_EDITOR
        // Application.Quit does nothing in the editor, so stop Play mode instead
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
