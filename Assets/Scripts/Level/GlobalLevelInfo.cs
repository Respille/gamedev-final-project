using System.Collections.Generic;
using UnityEngine;

public static class GlobalLevelInfo
{
    public static string chosenLevelName = "Level 1"; // can be changed by user
    public static bool paused;
    public static double timeElapsed;
    public static bool isMusicPlaying;
    public static Level CurrentLevel
    {
        get => _currentLevel;
        set
        {
            _currentLevel = value;
            if (value == null)
            {
                SecondsPerBeat = -1;
                return;
            }
            SecondsPerBeat = 1 / _currentLevel.songBpm * 60;
        }
    }
    public static double SecondsPerBeat
    {
        get
        {
            if (_secondsPerBeat <= 0)
            {
                Debug.LogWarning("You are accessing an invalid value of " +
                    "GlobalLevelInfo.SecondsPerBeat. This is most likely " +
                    "because GlobalLevelInfo.CurrentLevel has not been set. " +
                    $"SecondsPerBeat = {_secondsPerBeat}, " +
                    $"CurrentLevel = {_currentLevel}");
            }
            return _secondsPerBeat;
        }
        private set
        {
            _secondsPerBeat = value;
        }
    }

    public static readonly HashSet<string> validLevelNames = new()
    {
        "Level 1",
        "Level 2",
        "Level 3"
    };

    private static Level _currentLevel;
    private static double _secondsPerBeat;

    public static void Reset()
    {
        paused = false;
        CurrentLevel = null;
        timeElapsed = 0;
        isMusicPlaying = false;
    }

    public static int GetHighScore(string levelName)
    {
        return PlayerPrefs.GetInt($"{levelName}_HighScore", 0);
    }

    public static int GetCurrentLevelHighScore()
    {
        return GetHighScore(chosenLevelName);
    }

    private static void SetHighScore(string levelName, int score)
    {
        PlayerPrefs.SetInt($"{levelName}_HighScore", score);
        PlayerPrefs.Save();
    }

    public static void UpdateCurrentLevelHighScore()
    {
        int oldHighScore = GetCurrentLevelHighScore();
        int currentScore = Player.GetScore();
        if (currentScore > oldHighScore)
        {
            SetHighScore(chosenLevelName, currentScore);
        }
    }
}
