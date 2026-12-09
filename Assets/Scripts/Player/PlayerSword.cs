using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PlayerSword : MonoBehaviour
{
    public static PlayerSword Instance { get; private set; }
    public static new Collider collider; // "new" hides deprecated field collider
    public static TrailRenderer trail;

    [SerializeField] private TrailRenderer trailRenderer;

    private void OnEnable()
    {
        if (Instance != null)
        {
            Debug.LogWarning($"There seems to be more than one {typeof(PlayerSword)} " +
                $"in the same scene. The original {typeof(PlayerSword)} has been " +
                "disabled.");
            Instance.gameObject.SetActive(false);
        }

        Instance = this;
        collider = GetComponent<Collider>();
        trail = trailRenderer;
    }

    private void OnDisable()
    {
        Instance = null;
        collider = null;
        trail = null;
    }
}
