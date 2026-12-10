using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRotation : MonoBehaviour
{
    // Should be set to the y-coordinate of the gun's barrel.
    // The player's rotation is affected by this to make sure
    // the gun shoots in the right direction.
    [SerializeField] private float gunHeight = 1.866f;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        // Finding where the "mouse ray" reaches a y-value the same as the gun
        Plane gunHeightPlane = new(Vector3.up, new Vector3(0, gunHeight, 0));
        if (gunHeightPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            hitPoint.y = transform.position.y; // making sure player doesn't look up or down
            transform.LookAt(hitPoint);
        }
    }
}
