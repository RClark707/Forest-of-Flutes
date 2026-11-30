using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestPopupUIController : MonoBehaviour
{
    public static QuestPopupUIController Instance { get; private set; }

    public GameObject popupPrefab;
    public int maxPopups = 5;
    public float popupDuration = 3f;

    private readonly Queue<GameObject> activePopups = new();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ShowQuestPickup(string questName)
    {
        // Debug.Log("Quest recieved!");
        GameObject newPopup = Instantiate(popupPrefab, transform);
        // newPopup.GetComponentInChildren<TMP_Text>().text = questName; // if we want a unique quest name or New Quest!

        activePopups.Enqueue(newPopup);
        if (activePopups.Count > maxPopups)
        {
            Destroy(activePopups.Dequeue());
        }

        // fade old popups
        StartCoroutine(FadeOutAndDestroy(newPopup));
    }

    private IEnumerator FadeOutAndDestroy(GameObject popup)
    {
        yield return new WaitForSeconds(popupDuration);
        if (popup == null) yield break;

        CanvasGroup cg = popup.GetComponent<CanvasGroup>();
        for (float timePassed = 0f; timePassed < 1f; timePassed += Time.deltaTime)
        {
            if (popup == null) yield break;
            cg.alpha = 1f - timePassed;
            yield return null;
        }

        Destroy(popup);
    }

}
