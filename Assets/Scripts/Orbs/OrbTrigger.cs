using UnityEngine;

public class OrbTrigger : MonoBehaviour
{
    private bool isHit = false;

    // note: change layer of orb so that it only interacts
    // with either the sword or a bullet
    private void OnTriggerEnter(Collider other)
    {
        Hit();
    }

    // public, so the orb can be artifically triggered
    public void Hit()
    {
        if (isHit) return;

        isHit = true;
        Destroy(gameObject);
    }
}
