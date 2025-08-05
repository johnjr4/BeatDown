using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class TempoManager : MonoBehaviour
{
    // Singleton
    private static TempoManager instance;
    public static TempoManager Instance { get { return instance; } }

    // Tempo state
    [Range(30f, 200f)]
    [SerializeField] private int tempoBPM = 100;
    private double tempoBPS;
    private double secondsPerBeat;
    private double timeUntilBeat = 0;
    private int beatNum;

    // Events
    public static System.Action<int> OnBeat;

    // Properties
    public int TempoBPM { get { return tempoBPM; } }
    public double SecondsPerBeat { get { return secondsPerBeat; } }
    public double BeatProgress { get { return (secondsPerBeat - timeUntilBeat) / secondsPerBeat; } } // [0f, 1f]
    public int BeatNum { get { return beatNum; } }

    // Metronome parameters
    [SerializeField] private bool isMetronomeOn = false;
    private float metronomeFlashTime = 0.2f;

    // References
    private AudioSource audioSource;
    [SerializeField] private AudioClip metronomeBeep;
    [SerializeField] private GameObject metronomeIndicator;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        } else if (instance != this)
        {
            Destroy(this);
        }

        audioSource = GetComponent<AudioSource>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetTempo(tempoBPM);
        // TODO: Should this start on beat 0? Is it even relevant?
        beatNum = 1;

        metronomeIndicator.SetActive(false);
    }

    public void SetTempo(int newBPM)
    {
        tempoBPM = newBPM;
        tempoBPS = tempoBPM / 60.0;
        secondsPerBeat = 1 / tempoBPS;
        timeUntilBeat = secondsPerBeat;
    }

    private void OnValidate()
    {
        SetTempo(tempoBPM);
    }

    // Update is called once per frame
    void Update()
    {
        if (timeUntilBeat > 0)
        {
            timeUntilBeat -= Time.deltaTime;
        } else
        {
            Beat();
        }
    }

    private void Beat()
    {
        OnBeat?.Invoke(beatNum++);
        timeUntilBeat = secondsPerBeat;
        if (isMetronomeOn) StartCoroutine(AnimateMetronomeBeep());
    }

    private IEnumerator AnimateMetronomeBeep()
    {
        metronomeIndicator.SetActive(true);
        audioSource.PlayOneShot(metronomeBeep);
        float t = metronomeFlashTime;
        while (t > 0)
        {
            t -= Time.deltaTime;
            yield return null;
        }

        metronomeIndicator.SetActive(false);
    }
}
