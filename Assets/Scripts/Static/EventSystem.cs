using UnityEngine.Events;

public static class EventSystem
{
    public static event UnityAction LevelEnterEvent;
    public static event UnityAction LevelStartEvent; // level start has a delay
    public static event UnityAction WeaponChangeEvent;
    public static event UnityAction<int> BeatEvent; // so stuff can sync to song beats
    public static event UnityAction<int> OrbHitEvent;
    public static event UnityAction ScoreChangeEvent;
    public static event UnityAction PauseEvent;
    public static event UnityAction UnpauseEvent;
    public static event UnityAction LevelCompleteEvent;

    public static void InvokeLevelEnterEvent()
    {
        LevelEnterEvent?.Invoke();
    }

    public static void InvokeLevelStartEvent()
    {
        LevelStartEvent?.Invoke();
    }

    public static void InvokeWeaponChangeEvent()
    {
        WeaponChangeEvent?.Invoke();
    }

    public static void InvokeBeatEvent(int beatNum)
    {
        BeatEvent?.Invoke(beatNum);
    }

    public static void InvokeOrbHitEvent(int score)
    {
        OrbHitEvent?.Invoke(score);
    }

    public static void InvokeScoreChangeEvent()
    {
        ScoreChangeEvent?.Invoke();
    }

    public static void InvokePauseEvent()
    {
        PauseEvent?.Invoke();
    }

    public static void InvokeUnpauseEvent()
    {
        UnpauseEvent?.Invoke();
    }

    public static void InvokeLevelCompleteEvent()
    {
        LevelCompleteEvent?.Invoke();
    }
}
