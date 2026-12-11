using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    [System.Serializable]
    public struct SongEntry
    {
        public string name;
        public AudioClip song;
    }

    public static MusicPlayer Instance { get; private set; }
    [SerializeField] private List<SongEntry> songs;

    private AudioSource audioSource;
    private readonly Dictionary<string, AudioClip> songDict = new();
    private double scheduledStartDspTime; // DSP time is for higher precision
    private double dspTimePausedAt;
    private double songStartOffset; // in seconds

    public void PlaySong(string songName, double secondsOffset)
    {
        audioSource.Stop();
        audioSource.loop = false;
        audioSource.clip = songDict[songName];
        songStartOffset = secondsOffset;
        audioSource.timeSamples = Mathf.RoundToInt((float)
            secondsOffset * audioSource.clip.frequency);

        // delay start by a little bit to make sure it loads
        scheduledStartDspTime = AudioSettings.dspTime + 0.1;
        audioSource.PlayScheduled(scheduledStartDspTime);
    }

    public void PlayLoop(string songName)
    {
        audioSource.Stop();
        audioSource.loop = true;
        audioSource.clip = songDict[songName];
        audioSource.Play();
    }

    public void StopPlaying()
    {
        audioSource.Stop();
    }

    private void Pause()
    {
        audioSource.Pause();
        dspTimePausedAt = AudioSettings.dspTime;
    }

    private void Unpause()
    {
        audioSource.UnPause();
        double durationPaused = AudioSettings.dspTime - dspTimePausedAt;
        scheduledStartDspTime += durationPaused; // to adjust for the pause
    }

    public static double GetTime()
    {
        if (Instance == null)
        {
            Debug.LogWarning("There is no MusicPlayer Instance");
            return 0f;
        }
        return Instance.songStartOffset +
            System.Math.Max(0.0, AudioSettings.dspTime - Instance.scheduledStartDspTime);
    }

    private void Awake()
    {
        foreach (var entry in songs)
        {
            songDict[entry.name] = entry.song;
        }
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            print($"{nameof(MusicPlayer)} already exists, destroying new instance");
            Destroy(gameObject);
            return;
        }
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
        EventSystem.PauseEvent += Pause;
        EventSystem.UnpauseEvent += Unpause;
    }

    private void OnDisable()
    {
        if (Instance == this)
        {
            Instance = null;
        }
        EventSystem.PauseEvent -= Pause;
        EventSystem.UnpauseEvent -= Unpause;
    }
}