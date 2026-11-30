using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FontManager : MonoBehaviour
{
    public TMP_FontAsset[] fonts;

    private int fontIndex = 0;
    public int curFontIndex
    {
        get
        {
            return fontIndex;
        }
        set
        {
            if (fontIndex < fonts.Length)
            {
                fontIndex = value;
                ResetFont(fontIndex);
            }
        }
    }

    private TextMeshProUGUI[] allText;
    private TMP_Dropdown fontDropDown;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Sold me a bill of goods!
        allText = Resources.FindObjectsOfTypeAll<TextMeshProUGUI>();

        ResetFont(curFontIndex);

        fontDropDown = FindAnyObjectByType<TMP_Dropdown>(FindObjectsInactive.Include);

        fontDropDown.onValueChanged.AddListener((int value) => curFontIndex = value);
        fontDropDown.value = curFontIndex;
    }

    public void ResetFont(int newFontIndex)
    {
        // store this for when we switch scenes
        fontIndex = newFontIndex;

        foreach (TextMeshProUGUI text in allText)
        {
            text.font = fonts[fontIndex];
        }

        if (InventoryController.Instance)
        {
            foreach (GameObject go in InventoryController.Instance.GrabInventoryItems())
            {
                go.GetComponentInChildren<TextMeshProUGUI>().font = fonts[fontIndex];
            }
        }
    }
}
