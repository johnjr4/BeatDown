using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ScoreText : MonoBehaviour
{
    private TextMeshProUGUI text;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateScore(0);    
    }

    private void OnEnable()
    {
        GameManager.OnSetScore += UpdateScore;
    }

    private void OnDisable()
    {
        GameManager.OnSetScore -= UpdateScore;
    }

    
    private void UpdateScore(int score)
    {
        text.text = score.ToString();
    }
}
