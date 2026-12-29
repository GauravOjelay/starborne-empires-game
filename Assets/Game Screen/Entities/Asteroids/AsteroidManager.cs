using System.Collections.Generic;
using UnityEngine;

public class AsteroidManager : MonoBehaviour
{
    // Asteroid objects
    public GameObject asteroid1;
    public GameObject asteroid2;
    public GameObject asteroid3;
    public GameObject asteroid4;
    public GameObject asteroid5;
    public GameObject asteroid6;
    public GameObject asteroid7;

    private readonly List<GameObject> asteroidList = new();

    // Timer
    private float asteroidTimer = 0;

    // Entity manager (used for spawning)
    private EntityManager entityManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Adds the asteroids to the list. Source: ChatGPT
        asteroidList.AddRange(new[] { asteroid1, asteroid2, asteroid3, asteroid4, asteroid5, asteroid6, asteroid7 });

        // References entity manager
        entityManager = FindAnyObjectByType<EntityManager>();
    }

    // Update is called once per frame
    void Update()
    {
        asteroidTimer += Time.deltaTime;

        // If the time between asteroid spawns is > spawnRate
        if (asteroidTimer > JSONManager.gameData.AsteroidStats.SpawnRate)
        {
            // If count < maxCount
            if (JSONManager.gameData.AsteroidStats.Count < JSONManager.gameData.AsteroidStats.MaxCount)
            {
                // If asteroid spawning is enabled
                if (JSONManager.gameData.GameStats.DoAsteroidSpawning)
                {
                    SpawnAsteroid();
                }
            }
        }
    }

    private void SpawnAsteroid()
    {
        // Reset the timer to allow more asteroid to spawn afterwards
        asteroidTimer = 0;

        // Select a random asteroid from the list
        int index = UnityEngine.Random.Range(0, asteroidList.Count);
        GameObject asteroidToSpawn = asteroidList[index];

        // Get the asteroid's spawn position
        Vector3 spawnPosition = entityManager.GenerateSpawnPosition
            (JSONManager.gameData.AsteroidStats.MinSpawnRadius, JSONManager.gameData.AsteroidStats.MaxSpawnRadius);

        // Only spawns if the position is not null
        if (spawnPosition != null)
        {
            // Spawn the asteroid
            Instantiate(asteroidToSpawn, spawnPosition, Quaternion.identity);
        }
    }
}
