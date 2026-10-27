using UnityEngine;

// Handles the lifetime of a bullet and removes it once it hits something.
// Attach this script to the bullet prefab so every spawned bullet cleans itself up.
public class BulletDespawn : MonoBehaviour
{
    public float Lifetime = 3f;
    public GameObject Owner;

    void Start()
    {
        // Safety net: destroy the bullet after its lifetime, even if it hits nothing.
        Destroy(gameObject, Lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        // Hit our own owner (e.g. the player we just left): ignore it and keep flying.
        if (collision.gameObject == Owner)
            return;

        // Hit anything else: the bullet is spent, so remove it.
        Destroy(gameObject);
    }
}
