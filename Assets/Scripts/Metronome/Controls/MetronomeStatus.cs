using TMPro;
using UnityEngine;

public class MetronomeStatus : MonoBehaviour
{
    private TextMeshProUGUI text;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        Metronome.OnMetronomeStart += DisplayOn;
        Metronome.OnMetronomeStop += DisplayOff;
    }

    private void OnDisable()
    {
        Metronome.OnMetronomeStart -= DisplayOn;
        Metronome.OnMetronomeStop -= DisplayOff;
    }

    private void DisplayOn()
    {
        text.text = "Metronome is: <color=\"green\">On";
    }

    private void DisplayOff()
    {
        text.text = "Metronome is: <color=\"red\">Off";
    }
}
