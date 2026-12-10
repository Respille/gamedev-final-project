public static class GlobalLevelInfo
{
    public static string chosenLevelName = "Level 1"; // can be changed by user
    public static Level CurrentLevel
    {
        get => _currentLevel;
        set
        {
            _currentLevel = value;
            SecondsPerBeat = 1 / _currentLevel.songBpm * 60;
        }
    }
    public static double SecondsPerBeat { get; private set; }

    private static Level _currentLevel;
}
