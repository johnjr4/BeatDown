using UnityEngine;

public class SafeAreaScaler : MonoBehaviour
{
    RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Rect safeArea = Screen.safeArea;

        Vector2 screenSize = new Vector2(Screen.width, Screen.height);

        // Get normalized anchor values [0,1]
        Vector2 anchorMin = safeArea.min / screenSize;
        Vector2 anchorMax = safeArea.max / screenSize;

        // Anchor to safe area
        rectTransform.anchorMin = anchorMin;
        rectTransform.anchorMax = anchorMax;

        // Reset offsets and position (I guess this is needed?)
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
        rectTransform.anchoredPosition = Vector2.zero;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
