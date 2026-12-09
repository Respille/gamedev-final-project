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

    public void PlaySong(string songName, float secondsOffset)
    {
        audioSource.clip = songDict[songName];
        audioSource.time = secondsOffset; // starting time
        audioSource.Play();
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
        }
        DontDestroyOnLoad(gameObject);
    }

    private void OnDisable()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}