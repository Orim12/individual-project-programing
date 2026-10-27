using UnityEngine;

public class Speedboost : MonoBehaviour
{
    private const float BoostDuration = 30f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement playerMovement = other.GetComponentInParent<PlayerMovement>();

        if (playerMovement == null)
        {
            return;
        }

        playerMovement.ActivateSpeedBoost(BoostDuration);
        Destroy(gameObject);
    }
}
