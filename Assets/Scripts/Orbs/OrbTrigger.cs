using UnityEngine;

[RequireComponent(typeof(OrbBehavior))]
public class OrbTrigger : MonoBehaviour
{
    private bool isHit = false;
    private OrbBehavior behavior;

    private void Awake()
    {
        behavior = GetComponent<OrbBehavior>();
    }

    // layer of orb means it can only interact with sword or bullet
    private void OnTriggerEnter(Collider other)
    {
        Hit();
    }

    // public, so the orb can be artifically triggered
    public void Hit()
    {
        if (isHit) return;

        isHit = true;
        EventSystem.InvokeOrbHitEvent(behavior.ScoreValue);
        Destroy(gameObject);
    }
}
