using UnityEngine;

public class AsteroidScript : MonoBehaviour
{
    private Vector3 velocity;
    private float angularVelocity;
    private EntityManager entityManager;
    private Quaternion rotation = Quaternion.identity;
    public float health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // References entity manager
        entityManager = FindAnyObjectByType<EntityManager>();

        // Spawn the asteroid with velocity and angular velocity
        GenerateRandomVelocity();
        GenerateRandomAngularVelocity();

        // Increase the stored asteroid count
        JSONManager.gameData.AsteroidStats.Count += 1;

        // Load the health
        health = JSONManager.gameData.AsteroidStats.MaxHealth;
    }





    // Update is called once per frame
    void Update()
    {
        // Update the position
        transform.position += velocity * Time.deltaTime;

        // Update the rotation
        rotation.z += angularVelocity * Time.deltaTime;
        transform.rotation = rotation;

        // Accesses entity manager only if it's not null
        if (entityManager != null)
        {
            // Keep it within the broder
            entityManager.KeepInBorder(gameObject);
        }
    }


    // Spawn with a random velocity between two bounds with a random direction
    private void GenerateRandomVelocity()
    {
        // Velocity magnitude
        float minVelocity = JSONManager.gameData.AsteroidStats.MinSpawnVelocity;
        float maxVelocity = JSONManager.gameData.AsteroidStats.MaxSpawnVelocity;

        // Generate a random magnitude between min and max
        float velocityMagnitude = UnityEngine.Random.Range(minVelocity, maxVelocity);

        // Generate a random angle and change to rad
        float angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;

        // Convert to vector
        Vector2 velocityDirection = new(Mathf.Cos(angle), Mathf.Sin(angle));
        velocityDirection.Normalize();

        // Find resultant velocity vector
        velocity = velocityDirection * velocityMagnitude;
    }


    // Spawn with a random angular velocity between two bounds and CW or ACW
    private void GenerateRandomAngularVelocity()
    {
        float minAngularVelocity = JSONManager.gameData.AsteroidStats.MinSpawnAngularVelocity;
        float maxAngularVelocity = JSONManager.gameData.AsteroidStats.MaxSpawnAngularVelocity;

        // Generate a random magnitude between min and max
        float angularVelocityMagnitude = UnityEngine.Random.Range(minAngularVelocity, maxAngularVelocity);

        // Generates -1 for anti-clockwise and 1 for clockwise
        int angularVelocityDirection = UnityEngine.Random.Range(0, 1);

        if (angularVelocityDirection == 0)
        {
            angularVelocityDirection = -1;
        }

        angularVelocity = angularVelocityDirection * angularVelocityMagnitude;
    }


    // Destroys the asteroid if it makes contact with a planet
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("planet"))
        {
            KillAsteroid();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("building"))
        {
            // If asteroid damage is enabled
            if (JSONManager.gameData.GameStats.DoAsteroidDamage)
            {
                // Damage the building
                entityManager.DamageEntity(JSONManager.gameData.AsteroidStats.BuildingDamage, collision.gameObject);
            }
        }
    }

    public void KillAsteroid()
    {
        // Reduce the count
        JSONManager.gameData.AsteroidStats.Count -= 1;

        // Play the asteroid death sound
        entityManager.PlayAsteroidDeathSound();

        // Destroy the game object
        Destroy(gameObject);
    }

}
