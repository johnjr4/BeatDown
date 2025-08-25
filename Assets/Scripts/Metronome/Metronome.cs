using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class Metronome : MonoBehaviour
{
    // Singleton
    private static Metronome instance;
    public static Metronome Instance { get { return instance; } }

    // Time References
    private float timeZeroReference;
    private double dspTimeZeroReference;

    // Tempo and time signature
    [SerializeField] private int bpm = 120;
    [SerializeField] private int signatureHi = 4;
    [SerializeField] private int signatureLo = 4;
    // Sample that next beat starts on
    private double nextBeatSampleIdx = 0.0F;
    private double sampleRate = 0.0F;
    // Index of current beat in range [1, signatureHi]
    private int beatIndex;
    // Number of current beat in range [1, inf)
    private int beatNum;
    // Sample that dspTime indicates when OnAudioFilterRead is called
    private double currSampleNum;
    private double samplesPerBeat;
    // Control variables
    private bool isMetronomeOn = false;
    private bool isShutdown = false;
    private int countdownBeatsRemaining = -1;
    private System.Action currentCallback;
    private bool triggerCallbackNow;
    [SerializeField] private bool isAudioOn;
    [SerializeField] private bool isVisualOn;

    // Asynchronous queue of beat events, because they can't be handled on the audio thread in OnAudioFilterRead
    private ConcurrentQueue<BeatInfo> beatQueue = new ConcurrentQueue<BeatInfo>();
    private Queue<GameBeat> gameBeatQueue = new Queue<GameBeat>();

    // Sound elements
    private AudioSource audioSource;
    [SerializeField] private AudioClip beatSound;
    private NativeArray<float> beatSoundData;
    private int beatSoundIndex = 0;
    private bool isCurrentlyWritingSound = false;
    private float outputLatency;
    // The calculated latency helps a lot but it still seems to lag a bit behind, so this helps
    [Range(0f, 30e-3f)]
    [SerializeField] private float extraAudioLatency = 10e-3f;

    // Visual elements
    [SerializeField] private Blinker beatBlinker;
    //[SerializeField] private Blinker debugBlinker;

    // Public properties and events
    public static event System.Action<GameBeat> OnGameBeat;
    public static event System.Action OnMetronomeStart;
    public static event System.Action OnMetronomeStop;

    public int Bpm { get { return bpm; } }
    public double SecondsPerBeat { get; private set; }
    public int BeatNum { get { return beatNum; } }
    public int BeatIndex { get { return beatIndex; } }
    public bool IsMetronomeOn { get { return isMetronomeOn; } }

    private void Awake()
    {
        StopMetronome();

        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(this);
        }

        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        sampleRate = AudioSettings.outputSampleRate;

        AudioSettings.GetDSPBufferSize(out int bufferSize, out int numBuffers);
        outputLatency = (bufferSize * numBuffers) / (float)AudioSettings.outputSampleRate + extraAudioLatency;

        print($"SampleRate: {sampleRate}");
        print($"Output latency: {outputLatency * 1000}ms");

        // Can't start metronome by default because it gets out of sync. Assuming it's startup problem
    }

    private void OnEnable()
    {
        GameManager.OnDifficultyChange += ChangeDifficulty;
        GameManager.OnPauseToggle += TogglePauseMetronome;
    }

    private void OnDisable()
    {
        GameManager.OnDifficultyChange -= ChangeDifficulty;
        GameManager.OnPauseToggle -= TogglePauseMetronome;
    }

    private void Update()
    {
        // Handle beat events on main thread
        while (beatQueue.TryDequeue(out BeatInfo beatInfo))
        {
            // Queue a *delayed* GameBeat based on the calculated output latency
            gameBeatQueue.Enqueue(new GameBeat(beatInfo, dspTimeZeroReference, timeZeroReference, outputLatency));
            if (beatInfo.triggerCallback) triggerCallbackNow = true;
        }
        while (gameBeatQueue.Count > 0)
        {
            GameBeat gameBeat = gameBeatQueue.Peek();
            if (Time.time > gameBeat.gameTime)
            {
                Beat(gameBeat);
                gameBeatQueue.Dequeue();
                if (triggerCallbackNow)
                {
                    currentCallback.Invoke();
                    triggerCallbackNow = false;
                }
            } else
            {
                break;
            }
        }
    }

    private void TogglePauseMetronome(bool isPaused)
    {
        AudioListener.pause = isPaused;
        isMetronomeOn = !isPaused;
    }

    private void Beat(GameBeat gameBeat)
    {
        //Debug.Log($"GameBeat {gameBeat.beatInfo.beatNum} at {gameBeat.gameTime} (diff of {gameBeat.gameTime - timeZeroReference} from ref) (diff of {(Time.time - gameBeat.gameTime) * 1000}ms from real time)");
        //Debug.Log($"GameBeat {gameBeat.beatInfo.beatNum} at {gameBeat.unbufferedGameTime} (diff of {gameBeat.unbufferedGameTime - timeZeroReference} from ref) (diff of {(Time.time - gameBeat.unbufferedGameTime) * 1000}ms from real time)");
        OnGameBeat?.Invoke(gameBeat);
        if (isVisualOn)
            beatBlinker.BlinkNum(gameBeat.beatInfo.beatNum);
    }


    public void StartMetronome()
    {
        // Initialize time references variables
        timeZeroReference = Time.time;
        dspTimeZeroReference = AudioSettings.dspTime;

        // Initialize audio data
        int numSamples = beatSound.samples * beatSound.channels;
        beatSoundData = new NativeArray<float>(numSamples, Allocator.Persistent);
        beatSound.GetData(beatSoundData, 0);

        // Beat val
        beatNum = 1;

        // Calculate when next beat is
        double startBeatSampleIdx = AudioSettings.dspTime;
        nextBeatSampleIdx = startBeatSampleIdx * sampleRate; // "Next" (i.e., first) beat should be immediate

        // Initialize tempo
        ChangeTempo(bpm);

        // Enable metronome
        isMetronomeOn = true;

        OnMetronomeStart?.Invoke();
    }

    public void StopMetronome()
    {
        isMetronomeOn = false;
        beatSoundData.Dispose();
        OnMetronomeStop?.Invoke();
    }

    private void InitializeCountdown(int numBeats, System.Action callback)
    {
        if (countdownBeatsRemaining > 0)
        {
            Debug.LogError("Countdown initiated while metronome still starting/stopping!");
            return;
        }
        countdownBeatsRemaining = numBeats;
        currentCallback = callback;
    }

    private IEnumerator Delay(float delay, System.Action callback)
    {
        float delayRemaining = delay;
        while (delayRemaining > 0)
        {
            delayRemaining -= Time.deltaTime;
            //Debug.Log($"Delay remaining: {delayRemaining}");
            yield return null;
        }
        callback.Invoke();
    }

    public void CountdownStartMetronome(int numBeats, System.Action callback, float delay = 0f)
    {
        isShutdown = false;
        System.Action action = () =>
        {
            InitializeCountdown(numBeats, callback);
            StartMetronome();
        };
        if (delay > 0)
        {
            StartCoroutine(Delay(delay, action));
        } else
        {
            action.Invoke();
        }
    }

    public void CountdownStopMetronome(int numBeats, System.Action callback)
    {
        isShutdown = true;
        InitializeCountdown(numBeats, () =>
        {
            StopMetronome();
            callback();
        });
    }

    private void OnDestroy()
    {
        StopMetronome();
    }

    private void ChangeDifficulty(DifficultySetting difficulty)
    {
        ChangeTempo(difficulty.Bpm);
    }

    public void ChangeTempo(int newBpm)
    {
        bool initialMetronomeState = isMetronomeOn;

        isMetronomeOn = false;
        
        bpm = newBpm;
        // Calculate persistent info
        samplesPerBeat = sampleRate * 60.0F / bpm * 4.0F / signatureLo;
        SecondsPerBeat = (1.0 / bpm) * 60.0f;

        isMetronomeOn = initialMetronomeState;
    }

    public void IncreaseBpmBy(int amtToIncrease)
    {
        ChangeTempo(bpm + amtToIncrease);
    }

    public void DecreaseBpmBy(int amtToDecrease)
    {
        ChangeTempo(bpm - amtToDecrease);
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        if (!isMetronomeOn)
            return;

        // Audio buffer size
        int dataLen = data.Length / channels;
        // Sample index, not data index, since `data` lays channel samples consecutively (i.e., [0L, 0R, 1L, 1R, ...)
        int n = 0;

        currSampleNum = AudioSettings.dspTime * sampleRate;

        while (n < dataLen)
        {
            // Trigger beat
            // TODO: Why is it while not if?
            while (currSampleNum + n >= nextBeatSampleIdx)
            {
                //Debug.Log("Tick: " + beatIndex + "/" + signatureHi);

                // Fill buffer with audio
                if (isAudioOn)
                {
                    isCurrentlyWritingSound = true;
                }

                // Queue beat event
                double scheduledDspTime = AudioSettings.dspTime + (n / sampleRate);
                //Debug.Log($"Audio Beat {beatNum} at {scheduledDspTime} (diff of {scheduledDspTime - dspTimeZeroReference} from ref)");
                bool isFinalCountdownBeat = countdownBeatsRemaining == (isShutdown ? 1 : 0);
                BeatInfo currentBeat = new BeatInfo(scheduledDspTime, beatNum, beatIndex, countdownBeatsRemaining > 0, isFinalCountdownBeat);
                beatQueue.Enqueue(currentBeat);

                // Increment relavent beat data
                nextBeatSampleIdx += samplesPerBeat;
                beatNum++;
                beatIndex = (beatNum % signatureHi) + 1;
                // Increment less relevant beat data
                countdownBeatsRemaining--;
            }

            // If the sound is being written to this buffer, handle that here
            if (isCurrentlyWritingSound)
            {
                for (int j = 0; j < channels; j++)
                {
                    data[n * channels + j] = beatSoundData[beatSoundIndex];
                }
                beatSoundIndex++;
                if (beatSoundIndex >= beatSoundData.Length)
                {
                    beatSoundIndex = 0;
                    isCurrentlyWritingSound = false;
                }
            }

            n++;
        }
    }
}
