using UnityEngine;

// Enemy health, movement, and death handling.
// Put this on the enemy prefab.
public class Enemy : MonoBehaviour
{
    public SpawnerEnemy Spawner;
    public bool ItemDrop = false;
    private PlayingUi Ui;
    private ItemDrop Item;

    public Transform Parent;

    [Header("Health")]
    public int Health = 5;
    public string IgnoreCollisionTag = "IgnoreEnemyDamage";

    [Header("Movement")]
    public float MoveSpeed = 3f;

    [SerializeField] private GameObject DeathEffectPrefab;

    private Rigidbody Rb;
    private Transform Player;
    private bool hasDied;

    void Start()
    {
        if (Ui == null)
        {
            Ui = Object.FindAnyObjectByType<PlayingUi>();
        }

        if (Item == null)
        {
            Item = GetComponent<ItemDrop>();
        }
    }

    private void Awake()
    {
        Rb = GetComponent<Rigidbody>();

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            Player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("Enemy could not find a GameObject tagged 'Player'.");
        }
    }

    private void FixedUpdate()
    {
        if (Player == null || Rb == null)
            return;

        // Get direction towards the player
        Vector3 direction = Player.position - Rb.position;

        // Keep movement horizontal
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            direction.Normalize();

            // Move using Rigidbody velocity.
            // This allows the enemy to physically push the player.
            Rb.linearVelocity = new Vector3(
                direction.x * MoveSpeed,
                Rb.linearVelocity.y,
                direction.z * MoveSpeed
            );
        }
        else
        {
            // Stop horizontal movement when very close
            Rb.linearVelocity = new Vector3(
                0f,
                Rb.linearVelocity.y,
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

        if (DeathEffectPrefab != null)
        {
            Transform effectTransform = Parent != null ? Parent : transform;
            GameObject fx = Instantiate(
                DeathEffectPrefab,
                effectTransform.position,
                effectTransform.rotation
            );
            Destroy(fx, 2f);
        }

        if (Spawner != null)
        {
            Spawner.EnemyDied();
        }

        if (Ui != null)
        {
            Ui.SetDeaths();
        }
        else
        {
            Debug.LogError("PlayingUi reference not found! Assign it in the Inspector or ensure a PlayingUi exists in the scene.");
        }

        Destroy(gameObject);
    }
}