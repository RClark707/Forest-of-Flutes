using UnityEngine;
using UnityEngine.InputSystem;

public class MenuController : MonoBehaviour
{
    public GameObject menuCanvas;
    public GameObject controlsText;
    public GameObject timerText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        menuCanvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (InputSystem.actions.FindAction("Inventory").WasReleasedThisFrame())
        {
            if (!menuCanvas.activeSelf && PauseController.isGamePaused) return;
            menuCanvas.SetActive(!menuCanvas.activeSelf);
            controlsText.SetActive(!menuCanvas.activeSelf);
            timerText.SetActive(!menuCanvas.activeSelf);
            PauseController.SetPause(menuCanvas.activeSelf);
        }
    }

    public void OnExitButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
