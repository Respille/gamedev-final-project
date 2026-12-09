using UnityEngine;

public class BulletHitDetection : MonoBehaviour
{
    [SerializeField] private LayerMask hitLayers = ~0;

    private Vector3 previousPosition;

    private void Start()
    {
        previousPosition = transform.position;
    }

    private void FixedUpdate()
    {
        Vector3 currentPosition = transform.position;
        Vector3 travel = currentPosition - previousPosition;
        float distance = travel.magnitude;

        // raycast to the previous position to see if it hits an orb
        if (distance > 0f &&
            Physics.Raycast(
                previousPosition,
                travel / distance,
                out RaycastHit hit,
                distance,
                hitLayers,
                QueryTriggerInteraction.Collide
            ))
        {
            GameObject hitObject = hit.collider.gameObject;
            transform.position = hit.point;
            if (hitObject.TryGetComponent<OrbTrigger>(out OrbTrigger orb))
            {
                orb.Hit();
            }
            //transform.position = hit.point;
            //Destroy(gameObject);
            //return;
        }

        previousPosition = currentPosition;
    }
}
