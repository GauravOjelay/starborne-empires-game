using UnityEngine;

public class AlienManager : MonoBehaviour
{

    // Alien game object
    public GameObject alien;

    // Timer
    private float alienTimer = 0;

    // Entity manager (used for spawning)
    private EntityManager entityManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // References entity manager
        entityManager = FindAnyObjectByType<EntityManager>();
    }

    // Update is called once per frame
    void Update()
    {
        alienTimer += Time.deltaTime;

        // If the time between alien spawns is > spawnRate
        if (alienTimer > JSONManager.gameData.AlienStats.SpawnRate)
        {
            // If count < maxCount
            if (JSONManager.gameData.AlienStats.Count < JSONManager.gameData.AlienStats.MaxCount)
            {
                // If alien spawning is enabled
                if (JSONManager.gameData.GameStats.DoAlienSpawning)
                {
                    SpawnAlien();
                }
            }
        }
    }

    private void SpawnAlien()
    {
        // Reset the timer to allow more alien to spawn afterwards
        alienTimer = 0;

        // Only spawn the alien if entityManager is not null
        if (entityManager != null)
        {
            // Get the alien's spawn position
            Vector3 spawnPosition = entityManager.GenerateSpawnPosition
                (JSONManager.gameData.AlienStats.MinSpawnRadius, JSONManager.gameData.AlienStats.MaxSpawnRadius);

            // Spawn the alien
            Instantiate(alien, spawnPosition, Quaternion.identity);

            // Increase the stored alien count
            JSONManager.gameData.AlienStats.Count += 1;
        }
        else
        {
            Debug.LogError("EntityManager is null. Cannot spawn alien.");
        }
    }
}
