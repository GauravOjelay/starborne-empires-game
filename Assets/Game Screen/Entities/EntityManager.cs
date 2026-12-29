using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EntityManager : MonoBehaviour
{
    public GameObject player;

    // Alien sounds
    private readonly List<AudioSource> hurtSounds = new();
    public AudioSource hurtSound1;
    public AudioSource hurtSound2;
    public AudioSource hurtSound3;
    public AudioSource deathSound;

    // Asteroid sound
    public AudioSource asteroidCollision;


    public void PlayAlienHurtSound()
    {
        // Checks if aliens sounds are enabled
        if (JSONManager.gameData.GameStats.DoAlienSounds)
        {
            if (hurtSounds != null)
            {
                // Play an alien hurt sound
                hurtSounds[Random.Range(0, hurtSounds.Count)].Play();
            }
            else
            {
                Debug.LogError("Can't play hurt sound. Hurt sounds not assigned in EntityManager.");
            }
        }
    }

    public void PlayAlienDeathSound()
    {
        // Checks if aliens sounds are enabled
        if (JSONManager.gameData.GameStats.DoAlienSounds)
        {
            if (deathSound != null)
            {
                // Play alien death sound
                deathSound.Play();
            }
            else
            {
                Debug.LogError("Can't play death sound. Death sound not assigned in EntityManager.");
            }
        }
    }

    public void PlayAsteroidDeathSound()
    {
        // Checks if asteroid sounds are enabled
        if (JSONManager.gameData.GameStats.DoAsteroidSounds)
        {
            if (asteroidCollision != null)
            {
                // Play asteroid death sound
                asteroidCollision.Play();
            }
            else
            {
                Debug.LogError("Can't play asteroid death sound. Asteroid death sound not assigned in EntityManager.");
            }
        }
    }

    private void Start()
    {
        hurtSounds.Add(hurtSound1);
        hurtSounds.Add(hurtSound2);
        hurtSounds.Add(hurtSound3);
    }




    // Puts a force on an entity if it passes the border
    public void KeepInBorder(GameObject gameObject)
    {
        // Only keeps a valid game object in the border
        if (gameObject != null)
        {
            // Works out how far away the object is from (0,0)
            float distanceFromCentre = Vector2.Distance(gameObject.transform.position, Vector2.zero);

            // If the entity is outside the border
            if (distanceFromCentre > JSONManager.gameData.GameStats.BorderRadius)
            {
                if (gameObject.CompareTag("player"))
                {
                    JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.OnBorder = true;
                }
                else
                {
                    JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.OnBorder = false;
                }

                // Calculates the direction and magnitude of force
                Vector2 directionAndMagnitude = -25f * gameObject.transform.position;

                gameObject.GetComponent<Rigidbody2D>().AddForce(directionAndMagnitude);
            }
        }
    
    }





    // Spawns an entity within a certain radius from the player
    public Vector3 GenerateSpawnPosition(float minRadius, float maxRadius)
    {
        Vector3 spawnPosition;
        bool valid;

        do
        {
            // Generate a random spawn radius within min and max radius
            float spawnRadius = UnityEngine.Random.Range(minRadius, maxRadius);

            // Generate a random angle and convert to radians
            float angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;

            // Convert to coordinates
            float spawnX = spawnRadius * Mathf.Cos(angle);
            float spawnY = spawnRadius * Mathf.Sin(angle);

            // Create vector from coordinates
            spawnPosition = new Vector3(spawnX, spawnY);

            // Add to player's position
            spawnPosition += player.transform.position;

            // Check if the position is valid
            valid = CheckValidSpawnPosition(spawnPosition);

        }
        while (!valid); // Repeats until a valid position is generates


        return spawnPosition;
    }


    private bool CheckValidSpawnPosition(Vector2 position)
    {
        bool valid = true;

        // Position is invalid if it's outside the map
        if (position.magnitude >= JSONManager.gameData.GameStats.BorderRadius)
        {
            valid = false;
        }

        // Check if the spawn position is on a collider
        // By checking if a small sphere (radius 1) overlaps with a collider
        // Position is valid if it's on a collider (e.g. a planet)
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, 5f);

        if (colliders.Length > 0)
        {
            valid = false;
        }

        return valid;
    }




















    public void DamageEntity(float amount, GameObject gameObject)
    {
        bool dead = false;

        // Get the current health
        float health = GetHealth(gameObject);


        // Prevents negative health
        if (health - amount <= 0)
        {
            health = 0;

            // Kills the entity
            dead = true;

        }
        else
        {
            // Reduces the health
            health -= amount;
        }

        // Kills entity if dead == true
        if (dead)
        {
            KillEntity(gameObject);
        }
        else
        {
            // If it's an alien
            if (gameObject.CompareTag("alien"))
            {
                // Play the alien hurt sound
                PlayAlienHurtSound();
            }
        }

        // Set the new health
        SetHealth(gameObject, health);
    }


    // Gets the health of an entity
    private float GetHealth(GameObject gameObject)
    {
        float health = 0;

        // If it's an asteroid
        if (gameObject.CompareTag("asteroid"))
        {
            if (gameObject.TryGetComponent<AsteroidScript>(out AsteroidScript asteroidScript))
            {
                health = asteroidScript.health;
            }
            else
            {
                Debug.LogWarning("AsteroidScript component not found on asteroid GameObject.");
            }
        }
        // If it's an alien
        else if (gameObject.CompareTag("alien"))
        {
            if (gameObject.TryGetComponent<AlienScript>(out AlienScript alienScript))
            {
                health = alienScript.health;
            }
            else
            {
                Debug.LogWarning("AlienScript component not found on alien GameObject.");
            }
        }
        // If it's the player
        else if (gameObject.CompareTag("player"))
        {
            if (gameObject.TryGetComponent<PlayerManager>(out PlayerManager playerManager))
            {
                health = playerManager.health;
            }
            else
            {
                Debug.LogWarning("PlayerManager component not found on player GameObject.");
            }
        }

        // If it's a building
        else
        {
            if (gameObject.CompareTag("building") || gameObject.CompareTag("machineGun") || gameObject.CompareTag("superMachineGun") || gameObject.CompareTag("sniperTurret") || gameObject.CompareTag("missileLauncher"))
            {

                // Gets the buildingScript component from the gameObject
                // Prevents accessing health from preview buildings (where buildignScript is null)
                if (gameObject.TryGetComponent<BuildingScript>(out var buildingScript))
                {
                    health = buildingScript.health;
                }
                else if (gameObject.TryGetComponent<TurretScript>(out var turretScript))
                {
                    health = turretScript.health;
                }
            }

        }
        return health;
    }

    // Sets the health of an entity
    private void SetHealth(GameObject gameObject, float health)
    {
        // If it's an asteroid
        if (gameObject.CompareTag("asteroid"))
        {
            if (gameObject.TryGetComponent<AsteroidScript>(out AsteroidScript asteroidScript))
            {
                asteroidScript.health = health;
            }
            else
            {
                Debug.LogWarning("AsteroidScript component not found on asteroid GameObject.");
            }
        }

        // If it's an alien
        if (gameObject.CompareTag("alien"))
        {
            if (gameObject.TryGetComponent<AlienScript>(out AlienScript alienScript))
            {
                alienScript.health = health;
            }
            else
            {
                Debug.LogWarning("AlienScript component not found on alien GameObject.");
            }
        }

        // If it's the player
        if (gameObject.CompareTag("player"))
        {
            if (gameObject.TryGetComponent<PlayerManager>(out PlayerManager playerManager))
            {
                playerManager.health = health;
            }
            else
            {
                Debug.LogWarning("PlayerManager component not found on player GameObject.");
            }
        }

        // If it's a building
        if (gameObject.CompareTag("building") || gameObject.CompareTag("machineGun") || gameObject.CompareTag("superMachineGun") || gameObject.CompareTag("sniperTurret") || gameObject.CompareTag("missileLauncher")) 
        {
            // Get the BuildingScript component from the gameObject
            if (gameObject.TryGetComponent<BuildingScript>(out var buildingScript))
            {
                buildingScript.health = health;
            }
            else if (gameObject.TryGetComponent<TurretScript>(out var turretScript))
            {
                turretScript.health = health;
            }
        }



        

    }


    public void RegenerateHealth(ref float health, float maxHealth, float regenRate)
    {
        if (health < maxHealth)
        {
            health += regenRate * Time.deltaTime;
        }
    }


    public void UpdateHealthBar(ref Slider healthBar, float health, float maxHealth)
    {
        // Updates the health bar
        healthBar.value = health / maxHealth;

        if (healthBar.value == 1)
        {
            healthBar.gameObject.SetActive(false);
        }
        else
        {
            healthBar.gameObject.SetActive(true);
        }
    }


    private void KillEntity(GameObject gameObject)
    {
        // If it's an asteroid
        if (gameObject.CompareTag("asteroid"))
        {
            if (gameObject.TryGetComponent<AsteroidScript>(out AsteroidScript asteroidScript))
            {
                asteroidScript.KillAsteroid();
            }
            else
            {
                Debug.LogWarning("AsteroidScript component not found on asteroid GameObject.");
            }
        }
        // If it's the player
        if (gameObject.CompareTag("player"))
        {
            if (gameObject.TryGetComponent<PlayerManager>(out PlayerManager playerManager))
            {
                playerManager.KillPlayer();
            }
            else
            {
                Debug.LogWarning("PlayerManager component not found on player GameObject.");
            }
        }
        // If it's an alien
        if (gameObject.CompareTag("alien"))
        {
            if (gameObject.TryGetComponent<AlienScript>(out AlienScript alienScript))
            {
                alienScript.KillAlien();
            }
            else
            {
                Debug.LogWarning("AlienScript component not found on alien GameObject.");
            }
        }

        // If it's a building
        else
        {
            if (gameObject.CompareTag("building") || gameObject.CompareTag("machineGun") || gameObject.CompareTag("superMachineGun") || gameObject.CompareTag("sniperTurret") || gameObject.CompareTag("missileLauncher")) 
            {
                // Get the building's script, type and planet
                if (gameObject.TryGetComponent<BuildingScript>(out var buildingScript))
                {
                    string buildingType = buildingScript.buildingType;
                    int planetNumber = buildingScript.planetNumber;

                    // Get BuildingManager to destroy the building
                    BuildingManager buildingManager = FindAnyObjectByType<BuildingManager>();

                    buildingManager.PlaceOrDestroyBuilding(planetNumber, gameObject, buildingType, false);

                }
                else if (gameObject.TryGetComponent<TurretScript>(out var turretScript))
                {
                    string turretType = turretScript.turretType;

                    // Get BuildingManager to destroy the building
                    BuildingManager buildingManager = FindAnyObjectByType<BuildingManager>();

                    buildingManager.PlaceOrDestroyBuilding(0, gameObject, turretType, false);
                }
            }
        }       
    }
}
