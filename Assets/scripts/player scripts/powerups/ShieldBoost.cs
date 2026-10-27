using UnityEngine;

public class ShieldBoost : MonoBehaviour
{
    public float ShieldDuration = 30f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerManager manager = other.GetComponentInParent<PlayerManager>();

        if (manager == null && other.attachedRigidbody != null)
        {
            manager = other.attachedRigidbody.GetComponentInParent<PlayerManager>();
        }

        if (manager == null)
        {
            return;
        }

        manager.ActivateShieldBoost(ShieldDuration);
        Destroy(gameObject);
    }
}
