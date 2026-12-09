using UnityEngine.Events;

public static class EventSystem
{
    public static event UnityAction LevelEnterEvent;
    public static event UnityAction LevelStartEvent; // level start has a delay
    public static event UnityAction WeaponChangeEvent;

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
}
