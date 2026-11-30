using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TimeController : MonoBehaviour
{
    public Color dayColor;
    public float dayBrightness = 1f;
    public Color nightColor;
    public float nightBrightness = 0.5f;
    public Light2D globalLight;
    public float gameDurationMinutes = 30;

    public float totalSeconds;
    private float totalMinutes;
    public Color currentColor;
    public float currentBrightness;

    private bool gameOver = false;

    public TextMeshProUGUI timerText;

    // Update is called once per frame
    void Update()
    {
        // do we want this to run even when the game is technically paused?

        if (gameOver) return;

        totalSeconds += Time.deltaTime;
        totalMinutes = totalSeconds / 60f;

        if (totalMinutes < gameDurationMinutes)
        {
            currentColor = Color.Lerp(dayColor, nightColor, totalMinutes / gameDurationMinutes);
            globalLight.color = currentColor;

            currentBrightness = 1 - (totalMinutes / gameDurationMinutes) / 2f;
            globalLight.intensity = currentBrightness;

            timerText.text = $"You need to leave for the festival in {Mathf.RoundToInt(gameDurationMinutes - totalMinutes)} minutes";
        }
        else
        {
            if (!PauseController.isGamePaused)
            {
                // End the Game
                gameOver = true;
                // Call an EndGame function
                GameOverController.Instance.EndGame();
            }
        }
    }
}
