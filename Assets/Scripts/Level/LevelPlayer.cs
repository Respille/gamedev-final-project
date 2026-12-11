using System.Collections.Generic;
using UnityEngine;
using GLI = GlobalLevelInfo;

public class LevelPlayer : MonoBehaviour
{
    [System.Serializable]
    public struct LevelEntry
    {
        public string name;
        public Level level;
    }

    [SerializeField] private List<LevelEntry> levelList;

    private bool ongoing = false;
    private static readonly float orbSpawnY = 1.5f;
    private int beat;
    private int lastBeat; // final beat in the level
    private readonly Dictionary<string, Level> levelDict = new();
    private readonly Dictionary<int, Orb> orbDict = new(); // maps beat number to orbs
    private double timeSinceLastBeat;
    private int orbBeat; // beat number for orb spawning
    private double timeSinceLastOrbBeat;

    private void Awake()
    {
        foreach (var entry in levelList)
        {
            levelDict[entry.name] = entry.level;
        }

        GLI.Reset();
        GLI.CurrentLevel = levelDict[GLI.chosenLevelName];
    }

    private void OnEnable()
    {
        EventSystem.LevelStartEvent += StartLevel;
    }

    private void OnDisable()
    {
        EventSystem.LevelStartEvent -= StartLevel;
    }

    private void Start()
    {
        beat = 0;
        lastBeat = GLI.CurrentLevel.lastBeat;

        foreach (Orb orb in GLI.CurrentLevel.orbs)
        {
            // assumes only one orb spawns per beat
            orbDict[orb.beatsFromStart] = orb;
        }
    }

    private void Update()
    {
        if (!ongoing || GLI.paused) return;

        // spawn some orbs in advance before the music
        if (!GLI.isMusicPlaying)
        {
            timeSinceLastOrbBeat += Time.deltaTime;
            if (timeSinceLastOrbBeat >= GLI.SecondsPerBeat)
            {
                timeSinceLastOrbBeat -= GLI.SecondsPerBeat;
                orbBeat++;
                SpawnOrbIfOnOrbBeat();
            }
            return;
        }

        ResyncToMusic();
        //print($"Orb beat: {orbBeat}, beat: {beat}");
        //print($"Time since last orb beat: {timeSinceLastOrbBeat}, time since last beat: {timeSinceLastBeat}");

        if (timeSinceLastOrbBeat >= GLI.SecondsPerBeat)
        {
            timeSinceLastOrbBeat -= GLI.SecondsPerBeat;
            orbBeat++;
            SpawnOrbIfOnOrbBeat();
        }

        if (timeSinceLastBeat >= GLI.SecondsPerBeat)
        {
            timeSinceLastBeat -= GLI.SecondsPerBeat;
            beat++;
            EventSystem.InvokeBeatEvent(beat);
        }

        if (beat > lastBeat)
        {
            ongoing = false; // level complete
            Invoke(nameof(LevelComplete), 2f);
        }
    }

    private void StartLevel()
    {
        ongoing = true;
        timeSinceLastOrbBeat = GLI.CurrentLevel.beatOffset;
        Invoke(nameof(StartSong), (float)GLI.CurrentLevel.orbSpawnDuration);
        
    }

    private void StartSong()
    {
        MusicPlayer.Instance.PlaySong(GLI.CurrentLevel.songName, GLI.CurrentLevel.songOffset);
        GLI.isMusicPlaying = true;
    }

    private void SpawnOrb(Orb orb)
    {
        GameObject prefab = orb.type.GetPrefab();
        float normX = orb.xCoordinate;
        float normZ = orb.yCoordinate;
        Vector3 pos = GroundInfoManager.GetCoordsFromNormalized(normX, normZ);
        pos.y = orbSpawnY;
        GameObject orbObj = Instantiate(prefab, pos, Quaternion.identity);

        if (orbObj.TryGetComponent<OrbBehavior>(out OrbBehavior behavior))
        {
            behavior.targetBeat = orbBeat;
        }
        else
        {
            Debug.LogWarning("Orb has no behavior script attached");
        }
    }

    private void SpawnOrbIfOnOrbBeat()
    {
        if (orbDict.ContainsKey(orbBeat))
        {
            //print($"Orb spawned for beat {orbBeat}");
            SpawnOrb(orbDict[orbBeat]);
        }
    }

    private void ResyncToMusic()
    {
        if (GLI.paused) return;
        GLI.timeElapsed = MusicPlayer.GetTime();
        timeSinceLastBeat = GLI.timeElapsed - beat * GLI.SecondsPerBeat
            + GLI.CurrentLevel.beatOffset;
        timeSinceLastOrbBeat = GLI.timeElapsed + GLI.CurrentLevel.orbSpawnDuration
            - orbBeat * GLI.SecondsPerBeat + GLI.CurrentLevel.beatOffset;
    }

    private void LevelComplete()
    {
        GLI.UpdateCurrentLevelHighScore();
        EventSystem.InvokeLevelCompleteEvent();
    }
}
