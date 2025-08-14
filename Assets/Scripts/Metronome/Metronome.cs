using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class Metronome : MonoBehaviour
{
    private float timeZeroReference;
    private double dspTimeZeroReference;

    // Set the bpm
    [SerializeField] private int bpm = 120;
    // Sets the time signature
    [SerializeField] private int signatureHi = 4;
    [SerializeField] private int signatureLo = 4;
    // Sample that next beat starts on
    private double nextBeatSampleIdx = 0.0F;
    private double sampleRate = 0.0F;
    // Index of current beat in range [1, signatureHi]
    private int beatIndex;
    // Number of current beat in range [1, inf)
    private int beatNum;
    private double currSampleNum;
    private double samplesPerBeat;
    // Control variables
    private bool isMetronomeOn = true;
    [SerializeField] private bool isAudioOn;
    [SerializeField] private bool isVisualOn;

    // Asynchronous queue of beat events, because they can't be handled on the audio thread in OnAudioFilterRead
    private ConcurrentQueue<BeatInfo> beatQueue = new ConcurrentQueue<BeatInfo>();
    private Queue<GameBeat> gameBeatQueue = new Queue<GameBeat>();

    // Sound elements
    private AudioSource audioSource;
    [SerializeField] private AudioClip beatSound;

    // Visual elements
    [SerializeField] private Blinker beatBlinker;
    [SerializeField] private Blinker debugBlinker;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        timeZeroReference = Time.time;
        dspTimeZeroReference = AudioSettings.dspTime;
        sampleRate = AudioSettings.outputSampleRate;
        StartMetronome();
    }

    private void Update()
    {
        // Handle beat events on main thread
        while (beatQueue.TryDequeue(out BeatInfo beatInfo))
        {
            debugBlinker.BlinkNum(beatInfo.beatNum);
            gameBeatQueue.Enqueue(new GameBeat(beatInfo, dspTimeZeroReference, timeZeroReference));
        }
        while (gameBeatQueue.Count > 0)
        {
            GameBeat gameBeat = gameBeatQueue.Peek();
            if (Time.time > gameBeat.gameTime)
            {
                Beat(gameBeat);
                gameBeatQueue.Dequeue();
            } else
            {
                break;
            }
        }
    }

    private void Beat(GameBeat gameBeat)
    {
        if (isAudioOn)
            audioSource.PlayOneShot(beatSound);
        if (isVisualOn)
            beatBlinker.BlinkNum(gameBeat.beatInfo.beatNum);
    }


    public void StartMetronome()
    {
        beatNum = 1;
        double startBeatSampleIdx = AudioSettings.dspTime;
        // "Next" (i.e., first) beat should be immediate
        nextBeatSampleIdx = startBeatSampleIdx * sampleRate;
        ChangeTempo(bpm);
        isMetronomeOn = true;
    }

    public void StopMetronome()
    {
        isMetronomeOn = false;
    }

    public void ChangeTempo(int newBpm)
    {
        isMetronomeOn = false;
        bpm = newBpm;
        // Determine sample info
        samplesPerBeat = sampleRate * 60.0F / bpm * 4.0F / signatureLo;
        isMetronomeOn = true;
    }

    public void IncreaseBpmBy(int amtToIncrease)
    {
        ChangeTempo(bpm + amtToIncrease);
    }

    public void DecreaseBpmBy(int amtToDecrease)
    {
        ChangeTempo(bpm - amtToDecrease);
    }

    private void OnValidate()
    {
        ChangeTempo(bpm);
    }

    void OnAudioFilterRead(float[] data, int channels)
    {
        if (!isMetronomeOn)
            return;

        // Audio buffer size
        int dataLen = data.Length / channels;
        int n = 0;

        currSampleNum = AudioSettings.dspTime * sampleRate;

        while (n < dataLen)
        {
            // Trigger beat
            // TODO: Why is it while not if?
            while (currSampleNum + n >= nextBeatSampleIdx)
            {
                // Queue beat event
                //Debug.Log("Tick: " + beatIndex + "/" + signatureHi);
                double scheduledDspTime = AudioSettings.dspTime + (n / sampleRate);
                beatQueue.Enqueue(new BeatInfo(AudioSettings.dspTime, beatNum, beatIndex));
                // Increment relavent beat data
                nextBeatSampleIdx += samplesPerBeat;
                beatNum++;
                beatIndex = (beatNum % signatureHi) + 1;
            }

            n++;
        }
    }
}
