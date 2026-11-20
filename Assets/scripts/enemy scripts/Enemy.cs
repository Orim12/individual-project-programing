using UnityEngine;

// Enemy health, movement, and death handling.
// Put this on the enemy prefab.
public class Enemy : MonoBehaviour
{
    public SpawnerEnemy Spawner;
    public bool ItemDrop = false;
    private PlayingUi ui;
    private ItemDrop Item;

    public Transform Parent;

    [Header("Health")]
    public int Health = 5;
    public string IgnoreCollisionTag = "IgnoreEnemyDamage";

    [Header("Movement")]
    public float MoveSpeed = 3f;

    [SerializeField] private GameObject deathEffectPrefab;

    private Rigidbody rb;
    private Transform player;
    private bool hasDied;

    void Start()
    {
        if (ui == null)
        {
            ui = Object.FindAnyObjectByType<PlayingUi>();
        }

        if (Item == null)
        {
            Item = GetComponent<ItemDrop>();
        }
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("Enemy could not find a GameObject tagged 'Player'.");
        }
    }

    private void FixedUpdate()
    {
        if (player == null || rb == null)
            return;

        // Get direction towards the player
        Vector3 direction = player.position - rb.position;

        // Keep movement horizontal
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            direction.Normalize();

            // Move using Rigidbody velocity.
            // This allows the enemy to physically push the player.
            rb.linearVelocity = new Vector3(
                direction.x * MoveSpeed,
                rb.linearVelocity.y,
                direction.z * MoveSpeed
            );
        }
        else
        {
            // Stop horizontal movement when very close
            rb.linearVelocity = new Vector3(
                0f,
                rb.linearVelocity.y,
                0f
            );
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Ignore objects with the specified tags
        if (collision.gameObject.CompareTag(IgnoreCollisionTag) ||
            collision.gameObject.CompareTag("SpawnCube") ||
            collision.gameObject.CompareTag("Player") ||
            collision.gameObject.CompareTag("Enemy"))
        {
            return;
        }

        // Any other collision counts as damage
        Health--;

        if (Health <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (hasDied)
        {
            return;
        }

        hasDied = true;

        if (Item != null)
        {
            Item.Drop(ItemDrop, transform.position);
        }

        if (deathEffectPrefab != null)
        {
            Transform effectTransform = Parent != null ? Parent : transform;
            GameObject fx = Instantiate(
                deathEffectPrefab,
                effectTransform.position,
                effectTransform.rotation
            );
            Destroy(fx, 2f);
        }

        if (Spawner != null)
        {
            Spawner.EnemyDied();
        }

        if (ui != null)
        {
            ui.SetDeaths();
        }
        else
        {
            Debug.LogError("PlayingUi reference not found! Assign it in the Inspector or ensure a PlayingUi exists in the scene.");
        }

        Destroy(gameObject);
    }
}