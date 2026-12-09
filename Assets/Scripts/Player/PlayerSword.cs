using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PlayerSword : MonoBehaviour
{
    public static PlayerSword instance;
    public static new Collider collider; // "new" hides deprecated field collider
    public static TrailRenderer trail;

    [SerializeField] private TrailRenderer trailRenderer;

    private void OnEnable()
    {
        if (instance != null)
        {
            Debug.LogWarning($"There seems to be more than one {typeof(PlayerSword)} " +
                $"in the same scene. The original {typeof(PlayerSword)} has been " +
                "disabled.");
            instance.gameObject.SetActive(false);
        }

        instance = this;
        collider = GetComponent<Collider>();
        trail = trailRenderer;
    }

    private void OnDisable()
    {
        instance = null;
        collider = null;
        trail = null;
    }
}
