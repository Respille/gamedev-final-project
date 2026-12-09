using UnityEngine.Events;

public static class EventSystem
{
    public static event UnityAction LevelStartEvent;
    public static event UnityAction WeaponChangeEvent;

    public static void InvokeLevelStart()
    {
        LevelStartEvent?.Invoke();
    }

    public static void InvokeWeaponChange()
    {
        WeaponChangeEvent?.Invoke();
    }
}
