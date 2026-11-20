using UnityEngine;

public class Speedboost : MonoBehaviour
{
    private const float boostDuration = 30f;

    private void OnTriggerEnter(Collider other)
    {
        PlayerMovement playerMovement = other.GetComponentInParent<PlayerMovement>();

        if (playerMovement == null)
        {
            return;
        }

        playerMovement.ActivateSpeedBoost(boostDuration);
        Destroy(gameObject);
    }
}
