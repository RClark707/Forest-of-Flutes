using System.Threading.Tasks;
using Unity.Cinemachine;
using UnityEngine;

public class ScreenFader : MonoBehaviour
{
    public static ScreenFader Instance { get; private set; }

    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float fadeDuration = 0.5f;
    [SerializeField] CinemachineCamera vcam;

    CinemachinePositionComposer composer;
    Vector3 originalDamping;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            composer = vcam.GetComponent<CinemachinePositionComposer>();
            originalDamping = composer.Damping;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // we want to wait for our screen to fade to and from black
    async Task Fade(float targetTransparency)
    {
        float start = canvasGroup.alpha, t = 0;
        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(start, targetTransparency, t / fadeDuration);
            await Task.Yield(); // backup to ensure this works smoothly
        }
        canvasGroup.alpha = targetTransparency; // backup to ensure this works smoothly
    }


    public async Task FadeOut()
    {
        await Fade(1); // fade to black
        SetDamping(Vector3.zero);
    }

    public async Task FadeIn()
    {
        await Fade(0); // fade to transparent
        SetDamping(originalDamping);
    }

    void SetDamping(Vector3 damping)
    {
        if (!composer) return;

        composer.Damping = damping;
    }
}
