using UnityEngine;
using UnityEngine.InputSystem;

public class BulletShooter : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform bulletSpawnPoint;
    [SerializeField] private float bulletSpeed = 30f;

    // shooting is in LateUpdate to account for changes in player rotation
    // and also to make sure the player is in gun mode
    private void LateUpdate()
    {
        if (GlobalLevelInfo.paused || Mouse.current == null) return;
        if (Mouse.current.leftButton.wasPressedThisFrame &&
            Player.GetWeapon() == Weapon.Gun)
        {
            GameObject bullet = Instantiate(
                bulletPrefab,
                bulletSpawnPoint.position,
                bulletSpawnPoint.rotation
            );

            Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();
            bulletRb.linearVelocity = bulletSpawnPoint.forward * bulletSpeed;

            Destroy(bullet, 1f);
        }
    }
}
