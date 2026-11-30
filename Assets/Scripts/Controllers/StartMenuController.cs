using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    public GameObject settingsPage;
    public GameObject creditsPage;

    public void OnStartClick()
    {
        SceneManager.LoadScene("Game");
    }

    public void OnOptionsClick()
    {
        // display UI
        settingsPage.SetActive(true);
    }

    public void OnCreditsClick()
    {
        // display UI
        creditsPage.SetActive(true);
    }

    public void OnQuitClick()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }

    public void OnCloseClick()
    {
        // hide UI
        settingsPage.SetActive(false);
        creditsPage.SetActive(false);
    }
}
