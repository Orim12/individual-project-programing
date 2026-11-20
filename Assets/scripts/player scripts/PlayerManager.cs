using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{

    [Header("Health")]
    public int Health = 5;
    public string IgnoreCollisionTag = "IgnoreEnemyDamage";
    private PlayingUi ui;
    public bool ShieldBoost = false;
    private float shieldBoostTimeRemaining;

    void Start()
    {
        // Auto-find UI if not assigned in Inspector
        if (ui == null)
        {
            ui = Object.FindAnyObjectByType<PlayingUi>();
        }

        if (ui != null)
        {
            ui.SetHealth(Health);
        }
        else
        {
            Debug.LogError("Playingui reference not found! Assign it in the Inspector or ensure a Playingui exists in the scene.");
        }
    }

    void Update()
    {
        if (!ShieldBoost)
        {
            return;
        }

        shieldBoostTimeRemaining -= Time.deltaTime;

        if (shieldBoostTimeRemaining <= 0f)
        {
            shieldBoostTimeRemaining = 0f;
            ShieldBoost = false;
        }
    }

    void FixedUpdate()
    {
        if (Gamestats.Waves == 11)
        {
            SceneManager.LoadScene("win");
        }
    }

    public void ActivateShieldBoost(float duration)
    {
        if (duration <= 0f)
        {
            ShieldBoost = false;
            shieldBoostTimeRemaining = 0f;
            return;
        }

        ShieldBoost = true;
        shieldBoostTimeRemaining = duration;
    }

    void OnCollisionEnter(Collision collision)
    {
        // Ignore objects with the specified tags
        if (collision.gameObject.CompareTag(IgnoreCollisionTag) ||
            collision.gameObject.CompareTag("SpawnCube") ||
            collision.gameObject.CompareTag("Player") ||
            collision.gameObject.CompareTag("bullet") ||
            ShieldBoost)
        {
            return;
        }

        // Any other collision counts as damage
        Health--;

        if (ui != null)
        {
            ui.SetHealth(Health);
        }

        if (Health <= 0)
        {
            //set waves
            //set enemies dead
            SceneManager.LoadScene("end");
        }
    }
}
