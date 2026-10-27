using UnityEngine;

// Spawns bullets for the player.
// Put this on a child object of the player (PlayerMovement finds it there).
// Set Bullet to the bullet prefab and parent to the Transform that marks
// the muzzle: bullets spawn slightly in front of it and face its up axis.
public class PlayerShooting : MonoBehaviour
{
    public GameObject Bullet;
    public Transform Parent;
    public float MuzzleOffset = 0.4f;
    public float FireCooldown = 0.25f;
    public bool IsShooting = false;

    public AudioSource GunAudio;

    private float nextFireTime;
    private float attackBoostTimeRemaining;
    private float normalFireCooldown;

    void Start()
    {
        GunAudio = GetComponent<AudioSource>();
        normalFireCooldown = FireCooldown;
    }

    void Update()
    {
        // IsShooting is a held state written every frame by PlayerMovement, so the
        // cooldown is what limits the rate while the attack button stays down.
        if (!IsShooting)
        {
            return;
        }

        // Still cooling down from the previous shot.
        if (Time.time < nextFireTime)
        {
            return;
        }

        // Nothing to spawn with, so warn instead of throwing a null reference error.
        if (Bullet == null || Parent == null)
        {
            Debug.LogWarning("Bullet or parent reference is not assigned.", this);
            return;
        }

        // Start the cooldown, then spawn at the muzzle with the muzzle's rotation.
        nextFireTime = Time.time + FireCooldown;
        // Instantiate the bullet ate the parent position and rotation.
        GameObject newBullet = Instantiate(Bullet, Parent.position + Parent.up * MuzzleOffset, Parent.rotation);

        // Remember who fired it, so the bullet ignores collisions with the player.
        newBullet.GetComponent<BulletDespawn>().Owner = gameObject;

        GunAudio.Play();
    }

    void LateUpdate()
    {
        if (attackBoostTimeRemaining <= 0f)
        {
            return;
        }

        attackBoostTimeRemaining -= Time.deltaTime;

        if (attackBoostTimeRemaining <= 0f)
        {
            attackBoostTimeRemaining = 0f;
            FireCooldown = normalFireCooldown;
        }
    }

    public void ActivateAttackBoost(float duration)
    {
        if (attackBoostTimeRemaining <= 0f)
        {
            normalFireCooldown = FireCooldown;
            FireCooldown = normalFireCooldown * 0.5f;
        }

        attackBoostTimeRemaining = duration;
    }
}
