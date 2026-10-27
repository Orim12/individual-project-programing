using UnityEngine;

public class AttackBoost : MonoBehaviour
{
    private const float BoostDuration = 30f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerShooting playerShooting = other.GetComponentInParent<PlayerShooting>();

        if (playerShooting == null && other.attachedRigidbody != null)
        {
            playerShooting = other.attachedRigidbody.GetComponentInChildren<PlayerShooting>();
        }

        if (playerShooting == null)
        {
            return;
        }

        playerShooting.ActivateAttackBoost(BoostDuration);
        Destroy(gameObject);
    }
}