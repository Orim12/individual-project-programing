using UnityEngine;
using System.Collections.Generic;

// Wave-based enemy spawner.
// Add this to an empty GameObject and place your spawn cubes as its children,
// each tagged with the spawnCubeTag. The spawner finds those children on Start,
// spawns a wave of enemies across them, and starts the next wave once every
// enemy of the current wave has died.
public class SpawnerEnemy : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject EnemyPrefab;
    public GameObject SpecialEnemy;
    [Range(0f, 1f)]
    [SerializeField] private float SpecialChance = 0.1f; // 10%

    [Header("Spawn Settings")]
    public string SpawnCubeTag = "SpawnCube";

    [Header("Wave Settings")]
    public int StartingEnemies = 5;
    public float TimeBetweenWaves = 3f;

    private int currentWave = 0;
    private int enemiesAlive = 0;
    private bool nextWaveScheduled;


    // The spawn points found by FindSpawnCubes.
    private List<Transform> SpawnCubes = new List<Transform>();

    private PlayingUi Ui;

    void Start()
    {
        FindSpawnCubes();

        // Without at least one spawn cube nothing can spawn, so log it and stop.
        if (SpawnCubes.Count == 0)
        {
            Debug.LogError("No spawn cubes found! Make sure your cubes have the 'SpawnCube' tag.");
            return;
        }
        if (Ui == null)
        {
            Ui = Object.FindAnyObjectByType<PlayingUi>();
        }

        StartNextWave();
    }

    void FindSpawnCubes()
    {
        SpawnCubes.Clear();

        // Only direct children of this GameObject are considered spawn points.
        foreach (Transform child in transform)
        {
            if (child.CompareTag(SpawnCubeTag))
            {
                SpawnCubes.Add(child);
            }
        }
    }

    void StartNextWave()
    {
        nextWaveScheduled = false;
        currentWave++;

        if (Ui != null)
        {
            Ui.SetWaves(currentWave);
        }
        else
        {
            Debug.LogError("PlayingUi reference not found! Assign it in the Inspector or ensure a PlayingUi exists in the scene.");
        }

        // Wave 1 uses startingEnemies, every wave after that adds enemiesAddedPerWave.
        int enemiesToSpawn =
            StartingEnemies + (currentWave - 1);

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            SpawnEnemy();
        }
    }

    void SpawnEnemy()
    {
        if (SpawnCubes.Count == 0)
        {
            Debug.LogError("There are no spawn cubes!");
            return;
        }

        // Pick a random spawn cube
        int randomIndex = Random.Range(0, SpawnCubes.Count);

        Transform randomCube = SpawnCubes[randomIndex];

        GameObject chosen;
        bool ItemDrop = false;

        if (Random.value < SpecialChance)
        {
            chosen = SpecialEnemy;
            ItemDrop = true;
        }
        else
        {
            chosen = EnemyPrefab;
        }

        // Spawn enemy at the position and rotation of the chosen cube.
        GameObject enemy = Instantiate(
            chosen,
            randomCube.position,
            randomCube.rotation
        );

        // Give enemy reference to this spawner
        Enemy enemyScript = enemy.GetComponent<Enemy>();

        // The enemy reports its death back through this reference.
        if (enemyScript != null)
        {
            enemyScript.Spawner = this;
            if (ItemDrop)
            {
                enemyScript.ItemDrop = true;
            }
        }
        else
        {
            Debug.LogWarning(
                "Enemy prefab is missing the Enemy script!"
            );
        }

        // Track the enemy so we know when the wave is cleared.
        enemiesAlive++;
    }

    // Called by Enemy.Die() when an enemy is destroyed.
    public void EnemyDied()
    {
        if (enemiesAlive <= 0)
        {
            return;
        }

        enemiesAlive--;

        // Last enemy of the wave is gone: schedule the next wave once.
        if (enemiesAlive == 0 && !nextWaveScheduled)
        {
            nextWaveScheduled = true;
            Invoke(
                nameof(StartNextWave),
                TimeBetweenWaves
            );
        }
    }
}
