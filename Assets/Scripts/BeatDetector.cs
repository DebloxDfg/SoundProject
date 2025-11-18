using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(AudioSource))]
public class BeatDetector : MonoBehaviour
{
    public static BeatDetector Instance { get; private set; }

    public static float Loudness { get; private set; }

    [Header("Analysis Settings")]
    public int sampleRate = 1024;
    public float beatThreshhold = 1.35f;
    public int historyLength = 43;

    [Header("Events")]
    public UnityEvent onBeat;

    private AudioSource source;
    private float[] sample;
    private float[] history;
    int historyPos;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        source = GetComponent<AudioSource>();
        sample = new float[sampleRate];
        history = new float[historyLength];
        historyPos = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (!source.isPlaying) return;

        //pull audio smaples
        source.GetSpectrumData(sample, 0, FFTWindow.BlackmanHarris);

        //compute energy
        float energy = 0;
        for(int i = 0; i< sampleRate; i++)
        {
            energy += sample[i] * sample[i];
        }
        Loudness = energy;

        //moving avarage
        float avgEnergy = 0;
        for (int i = 0;i< history.Length; i++)
        {
            avgEnergy += history[i];
        }
        avgEnergy /= historyLength;

        //detect a beat
        if(energy > beatThreshhold * avgEnergy)
        {
            onBeat.Invoke();
        }

        //push history
        history[historyPos] = energy;
        historyPos = (historyPos + 1) % historyLength;
    }
}
