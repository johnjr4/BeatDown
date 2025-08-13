using System;
using System.Collections.Concurrent;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class Metronome : MonoBehaviour
{
    // Set the bpm
    [SerializeField] private double bpm = 140.0F;
    // Sets the time signature
    [SerializeField] private int signatureHi = 4;
    [SerializeField] private int signatureLo = 4;
    // Sample that next tick starts on
    private double nextTick = 0.0F;
    private double sampleRate = 0.0F;
    // Index of current beat in range [1, signatureHi]
    private int beatIndex = 0; // start at 0 because we always increment first
    // Number of current beat in range [1, inf)
    private int beatNum;
    // Control variables
    private bool isMetronomeOn = true;
    [SerializeField] private bool isAudioOn;
    [SerializeField] private bool isVisualOn;

    // Asynchronous queue of beat events, because they can't be handled on the audio thread in OnAudioFilterRead
    private ConcurrentQueue<BeatInfo> beatQueue = new ConcurrentQueue<BeatInfo>();

    // Sound elements
    private AudioSource audioSource;
    [SerializeField] private AudioClip beatSound;

    // Visual elements
    [SerializeField] private Blinker beatBlinker;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        beatIndex = signatureHi;
        double startTick = AudioSettings.dspTime;
        sampleRate = AudioSettings.outputSampleRate;
        nextTick = startTick * sampleRate;
        isMetronomeOn = true;
    }

    private void Update()
    {
        // Handle beat events on main thread
        while (beatQueue.TryDequeue(out BeatInfo beatInfo))
        {
            Beat(beatInfo);
        }
    }

    private void Beat(BeatInfo beatInfo)
    {
        if (isAudioOn)
            audioSource.PlayOneShot(beatSound);
        if (isVisualOn)
            beatBlinker.Blink();
    }



    void OnAudioFilterRead(float[] data, int channels)
    {
        if (!isMetronomeOn)
            return;

        // Determine sample info
        double samplesPerTick = sampleRate * 60.0F / bpm * 4.0F / signatureLo;
        double sample = AudioSettings.dspTime * sampleRate;
        int dataLen = data.Length / channels;
        int n = 0;


        while (n < dataLen)
        {
            // Trigger beat
            // TODO: Why is it while not if?
            while (sample + n >= nextTick)
            {
                // Relevant beat data
                nextTick += samplesPerTick;
                beatNum++;
                beatIndex = (beatNum % signatureHi) + 1;
                //Debug.Log("Tick: " + beatIndex + "/" + signatureHi);
                // Queue beat event
                beatQueue.Enqueue(new BeatInfo(AudioSettings.dspTime, beatNum));
            }

            n++;
        }
    }
}
