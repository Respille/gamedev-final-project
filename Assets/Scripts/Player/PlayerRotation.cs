using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerRotation : MonoBehaviour
{
    [SerializeField] private Transform bulletSpawnPoint;
    // if the point to look at based on the mouse is at least this far from
    // the bullet spawn point, rotation is based on it instead of the player
    [SerializeField] private float distanceThreshold = 4f;
    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        if (GlobalLevelInfo.paused || Mouse.current == null) return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = mainCamera.ScreenPointToRay(mousePosition);
        float gunHeight = bulletSpawnPoint.position.y;

        // Finding where the "mouse ray" reaches a y-value the same as the gun
        Plane gunHeightPlane = new(Vector3.up, new Vector3(0, gunHeight, 0));
        if (gunHeightPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            Vector3 vectorToTarget = hitPoint - bulletSpawnPoint.position;

            // if weapon is gun and target is far enoguh, make sure the gun is
            // what's pointing at the mouse
            if (Player.GetWeapon() == Weapon.Gun && vectorToTarget.magnitude > distanceThreshold)
            {
                Quaternion correction =
                    Quaternion.FromToRotation(bulletSpawnPoint.forward, vectorToTarget);

                // apply the correction to the entire player
                transform.rotation = correction * transform.rotation;
            }
            else
            {
                hitPoint.y = transform.position.y; // making sure player doesn't look up or down
                transform.LookAt(hitPoint);
            }
        }
    }
}
