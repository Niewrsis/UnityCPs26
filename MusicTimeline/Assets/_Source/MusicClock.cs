using System;
using UnityEngine;

public class MusicClock : MonoBehaviour
{
    [SerializeField] private float bpm = 120f;
    [SerializeField] private int beatsPerBar = 4;
    [SerializeField] private AudioSource musicSource;

    private double dspStartTime;
    private double secondsPerBeat;
    private int lastBeatIndex = -1;
    private bool isPlaying;

    public float BPM => bpm;
    public double SecondsPerBeat => secondsPerBeat;
    public bool IsPlaying => isPlaying;

    public event Action<int, double> OnBeat;
    public event Action<int> OnBar;

    private void Start()
    {
        secondsPerBeat = 60.0 / bpm;
    }

    public void StartMusic()
    {
        dspStartTime = AudioSettings.dspTime + 0.1;
        musicSource.PlayScheduled(dspStartTime);
        isPlaying = true;
        lastBeatIndex = -1;
    }

    private void Update()
    {
        if (!isPlaying) return;

        double musicTime = AudioSettings.dspTime - dspStartTime;
        int currentBeat = Mathf.FloorToInt((float)(musicTime / secondsPerBeat));

        if (currentBeat > lastBeatIndex)
        {
            lastBeatIndex = currentBeat;
            double beatTime = dspStartTime + currentBeat * secondsPerBeat;
            OnBeat?.Invoke(currentBeat, beatTime);

            if (currentBeat % beatsPerBar == 0)
                OnBar?.Invoke(currentBeat / beatsPerBar);
        }
    }

    public double GetTimeToNextBeat()
    {
        double musicTime = AudioSettings.dspTime - dspStartTime;
        double currentBeatExact = musicTime / secondsPerBeat;
        int nextBeat = Mathf.CeilToInt((float)currentBeatExact);
        return (nextBeat - currentBeatExact) * secondsPerBeat;
    }

    public float GetExactBeat()
    {
        double musicTime = AudioSettings.dspTime - dspStartTime;
        return (float)(musicTime / secondsPerBeat);
    }
}