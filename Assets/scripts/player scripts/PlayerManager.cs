using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerManager : MonoBehaviour
{

    [Header("Health")]
    public int Health = 5;
    public string IgnoreCollisionTag = "IgnoreEnemyDamage";
    private PlayingUi Ui;
    public bool ShieldBoost = false;
    private float shieldBoostTimeRemaining;

    void Start()
    {
        // Auto-find UI if not assigned in Inspector
        if (Ui == null)
        {
            Ui = Object.FindAnyObjectByType<PlayingUi>();
        }

        if (Ui != null)
        {
            Ui.SetHealth(Health);
        }
        else
        {
            Debug.LogError("PlayingUi reference not found! Assign it in the Inspector or ensure a PlayingUi exists in the scene.");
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

        if (Ui != null)
        {
            Ui.SetHealth(Health);
        }

        if (GameStats.Waves == 6)
        {
            SceneManager.LoadScene("win");
        }

        if (Health <= 0)
        {
            //set waves
            //set enemies dead
            SceneManager.LoadScene("end");
        }
    }
}
