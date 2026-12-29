using UnityEngine;

public class MissileScript : MonoBehaviour
{
    private Vector2 initialPos;

    private EntityManager entityManager;

    // Missile data
    private float range;
    private float damage;
    private float velocity;
    private float acceleration = 0;
    private float jerk;
    private Vector3 forwardDirection;
    private string missileType;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // References entity manager
        entityManager = FindAnyObjectByType<EntityManager>();

        // Record initial position for distance travelled calculations
        initialPos = transform.position;
    }

    // Gets the missile's data depending on it's type (e.g. player or turret)
    public void GetData(string missileType)
    {
        this.missileType = missileType;

        // Get the turret's damage multiplier
        float turretDamageMultiplier = JSONManager.gameData.BuildingStats.TurretStats.TurretDamageMultiplier;

        if (missileType == "player")
        {
            range = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.MissileRange;
            damage = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.MissileDamage;
            velocity = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.MissileInitialVelocity;
            acceleration = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.MissileInitialAcceleration;
            jerk = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.MissileJerk;
        }

        else if (missileType == "MissileLauncher")
        {
            range = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.MissileRange;
            damage = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.MissileDamage * turretDamageMultiplier;
            velocity = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.MissileInitialVelocity;
            acceleration = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.MissileInitialAcceleration;
            jerk = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.MissileJerk;
        }

        // If the missileType is not recognised
        else
        {
            Debug.LogError("Missile type not recognised: " + missileType);
        }

        // Get the direction the missile is facing
        forwardDirection = transform.up;

        // Normalize to keep the same speed in all directions
        forwardDirection.Normalize();

    }

    // Update is called once per frame
    void Update()
    {
        entityManager.KeepInBorder(gameObject);

        float distanceTravelled = Vector2.Distance(initialPos, transform.position);

        if (distanceTravelled > 0)
        {
            // If the missile has travelled further than the range
            if (distanceTravelled >= range)
            {
                // Destroy the missile if it's travelled further than the range
                Destroy(gameObject);

                // Reduce the count
                JSONManager.gameData.AsteroidStats.Count -= 1;
            }
        }

        // Update acceleration and velocity
        acceleration += jerk * Time.deltaTime;
        velocity += acceleration * Time.deltaTime;

        // Update the missile's position (move in this direction)
        transform.position += (Time.deltaTime * velocity * forwardDirection);
    }


    // Called when the missile collides with an object
    void OnCollisionEnter2D(Collision2D collision)
    {
        bool destroyMissile = false;
        bool dealDamage = false;

        // If the collider is a planet
        if (collision.gameObject.CompareTag("planet"))
        {
            destroyMissile = true; // Destroy the missile
            dealDamage = false;   // Don't deal damage
        }

        else if (collision.gameObject.CompareTag("asteroid"))
        {
            destroyMissile = true;   // Destroy the missile
            dealDamage = true;      // Deal damage
        }


        // Disables damage if turret damage is disabled
        if (missileType == "MissileLauncher")
        {
            if (!JSONManager.gameData.GameStats.DoTurretDamage)
            {
                dealDamage = false;
            }
        }

        if (dealDamage)
        {
            // Damage the entity
            entityManager.DamageEntity(damage, collision.gameObject);
        }

        if (destroyMissile)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        bool destroyMissile = false;
        bool dealDamage = false;

        // If the collider is a building
        if (collision.gameObject.CompareTag("building") || collision.gameObject.CompareTag("machineGun") || collision.gameObject.CompareTag("superMachineGun") || collision.gameObject.CompareTag("sniperTurret") || collision.gameObject.CompareTag("missileLauncher"))
        {
            if (missileType == "player")
            {
                destroyMissile = true; // Destroy the bullet
                dealDamage = true;    // Deal damage
            }
        }

        else if (collision.gameObject.CompareTag("alien"))
        {
            destroyMissile = true;   // Destroy the missile
            dealDamage = true;      // Deal damage
        }

        // Disables damage if turret damage is disabled
        if (missileType == "MissileLauncher")
        {
            if (!JSONManager.gameData.GameStats.DoTurretDamage)
            {
                dealDamage = false;
            }
        }

        if (dealDamage)
        {
            // Damage the entity
            entityManager.DamageEntity(damage, collision.gameObject);
        }

        if (destroyMissile)
        {
            Destroy(gameObject);
        }
    }
}
