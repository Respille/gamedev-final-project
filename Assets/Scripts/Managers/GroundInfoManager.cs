using UnityEngine;
using static UnityEngine.ParticleSystem;

public class GroundInfoManager : MonoBehaviour
{
    public static GroundInfoManager Instance { get; private set; }
    [SerializeField] private GameObject ground;

    private static float leastX;
    private static float mostX;
    private static float leastZ;
    private static float mostZ;

    // gets real world coordinates from normalized x and z values (as in from 0 to 1)
    // returns a Vector3 for convenience
    public static Vector3 GetCoordsFromNormalized(float normX, float normZ)
    {
        float x = normX * (mostX - leastX) + leastX;
        float z = normZ * (mostZ - leastZ) + leastZ;
        return new Vector3(x, 0f, z);
    }

    private void OnEnable()
    {
        if (Instance != null)
        {
            Debug.LogWarning($"There seems to be more than one {typeof(GroundInfoManager)} " +
                $"in the same scene. The original {typeof(GroundInfoManager)} has been " +
                "disabled.");
            Instance.gameObject.SetActive(false);
        }

        Instance = this;
        Bounds bounds = ground.GetComponent<Collider>().bounds;

        leastX = bounds.min.x;
        mostX = bounds.max.x;
        leastZ = bounds.min.z;
        mostZ = bounds.max.z;
    }

    private void OnDisable()
    {
        Instance = null;
    }
}
