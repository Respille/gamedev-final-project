using UnityEngine;

public class LevelStartManager : MonoBehaviour
{
    [SerializeField] private float startDelay = 2f;

    private void Start()
    {
        EventSystem.InvokeLevelEnter();
        Invoke(nameof(InvokeLevelStart), startDelay);
    }

    private void InvokeLevelStart()
    {
        EventSystem.InvokeLevelStart();
    }
}
