using UnityEngine.Events;

public static class EventSystem
{
    public static event UnityAction LevelEnterEvent;
    public static event UnityAction LevelStartEvent; // level start has a delay
    public static event UnityAction WeaponChangeEvent;
    public static event UnityAction<int> BeatEvent; // so stuff can sync to song beats
    public static event UnityAction<int> OrbHitEvent;
    public static event UnityAction ScoreChangeEvent;

    public static void InvokeLevelEnter()
    {
        LevelEnterEvent?.Invoke();
    }

    public static void InvokeLevelStart()
    {
        LevelStartEvent?.Invoke();
    }

    public static void InvokeWeaponChange()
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
}
