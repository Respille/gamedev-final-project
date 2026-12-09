using UnityEngine;

public class LevelStartManager : MonoBehaviour
{
    void Start()
    {
        EventSystem.InvokeLevelStart();
    }
}
