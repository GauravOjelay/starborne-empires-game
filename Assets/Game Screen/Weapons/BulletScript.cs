using UnityEngine;

public class BulletScript : MonoBehaviour
{
    private Vector2 initialPos;
    private EntityManager entityManager;

    // Bullet data
    private float range;
    private float damage;
    private float velocity;
    private Vector3 forwardDirection;
    private string bulletType;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // References entity manager
        entityManager = FindAnyObjectByType<EntityManager>();

        // Record initial position for distance travelled calculations
        initialPos = transform.position;
    }

    // Gets the bullet's data depending on it's type (e.g. player, alien, turret)
    public void GetData(string bulletType)
    {
        this.bulletType = bulletType;

        // Get the turret's damage multiplier
        float turretDamageMultiplier = JSONManager.gameData.BuildingStats.TurretStats.TurretDamageMultiplier;

        if (bulletType == "player")
        {
            range = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.BulletRange;
            damage = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.BulletDamage;
            velocity = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.BulletVelocity;
        }
        else if (bulletType == "alien")
        {
            range = JSONManager.gameData.AlienStats.BulletRange;
            damage = JSONManager.gameData.AlienStats.BulletDamage;
            velocity = JSONManager.gameData.AlienStats.BulletSpeed;
        }
        else if (bulletType == "MachineGun")
        {
            range = JSONManager.gameData.BuildingStats.TurretStats.MachineGun.Range;
            damage = JSONManager.gameData.BuildingStats.TurretStats.MachineGun.DamagePerHit * turretDamageMultiplier;
            velocity = JSONManager.gameData.BuildingStats.TurretStats.MachineGun.Speed;
        }
        else if (bulletType == "SuperMachineGun")
        {
            range = JSONManager.gameData.BuildingStats.TurretStats.SuperMachineGun.Range;
            damage = JSONManager.gameData.BuildingStats.TurretStats.SuperMachineGun.DamagePerHit * turretDamageMultiplier;
            velocity = JSONManager.gameData.BuildingStats.TurretStats.SuperMachineGun.Speed;
        }
        else if (bulletType == "SniperTurret")
        {
            range = JSONManager.gameData.BuildingStats.TurretStats.SniperTurret.Range;
            damage = JSONManager.gameData.BuildingStats.TurretStats.SniperTurret.DamagePerHit * turretDamageMultiplier;
            velocity = JSONManager.gameData.BuildingStats.TurretStats.SniperTurret.Speed;
        }
        // If the bulletType is not recognised
        else 
        { 
            Debug.LogError("Bullet type not recognised: " + bulletType);
        }

        // Get the direction the bullet is facing
        forwardDirection = transform.up;

        // Normalize to keep the same speed in all directions
        forwardDirection.Normalize();

    }

    // Update is called once per frame
    void Update()
    {
        float distanceTravelled = Vector2.Distance(initialPos, transform.position);

        // Ensures the bullet is not destroyed if it hasn't moved
        if (distanceTravelled > 0)
        {
            if (distanceTravelled >= range)
            {
                // Destroy the bullet if it's travelled further than the range
                Destroy(gameObject);
            }
        }

        // Update the bullet's position (move in this direction)
        transform.position += (Time.deltaTime * velocity * forwardDirection);
    }

    // Called when the bullet collides with an object (asteroid, player)
    void OnCollisionEnter2D(Collision2D collision)
    {
        bool destroyBullet = false;
        bool dealDamage = false;

        // If the collider is a planet 
        if (collision.gameObject.CompareTag("planet"))
        {
            destroyBullet = true; // Destroy the bullet
            dealDamage = false;   // Don't deal damage
        }

        // If the collider is the player
        else if (collision.gameObject.CompareTag("player"))
        {
            if (bulletType == "alien")
            {
                // If alien damage is enabled
                if (JSONManager.gameData.GameStats.DoAlienDamage)
                {
                    destroyBullet = true;      // Destroy the bullet
                    dealDamage = true;         // Deal damage
                }

                // If alien damage is disabled
                else
                {
                    destroyBullet = true;       // Destroy the bullet
                    dealDamage = false;         // Don't deal damage
                }
            }
        }

        // If the collider is an asteroid
        else if (collision.gameObject.CompareTag("asteroid"))
        {
            destroyBullet = true;   // Destroy the bullet
            dealDamage = true;      // Deal damage
        }

        // Disables damage if turret damage is disabled
        if (bulletType == "MachineGun" || bulletType == "SuperMachineGun" || bulletType == "SniperTurret")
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

        if (destroyBullet)
        {
            // Delete the bullet's game object
            Destroy(gameObject); 
        }
    }

    // Called when a bullet enters a trigger (alien, building)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        bool destroyBullet = false;
        bool dealDamage = false;

        // If the collider is a building
        if (collision.gameObject.CompareTag("building") || collision.gameObject.CompareTag("machineGun") || collision.gameObject.CompareTag("superMachineGun") || collision.gameObject.CompareTag("sniperTurret") || collision.gameObject.CompareTag("missileLauncher"))
        {
            // If the alien fired the bullet
            if (bulletType == "alien")
            {
                // If alien damage is enabled
                if (JSONManager.gameData.GameStats.DoAlienDamage)
                {
                    destroyBullet = true;     // Destroy the bullet
                    dealDamage = true;        // Deal damage
                }

                // If alien damage is disabled
                else
                {
                    destroyBullet = true;    // Destroy the bullet
                    dealDamage = false;      // Don't deal damage
                }
            }

            // If the player fired the bullet
            else if (bulletType == "player")
            {
                destroyBullet = true;       // Destroy the bullet
                dealDamage = true;          // Deal damage
            }
        }
        
        else if (collision.gameObject.CompareTag("alien"))
        {
            if (bulletType != "alien")
            {
                destroyBullet = true;       // Destroy the bullet
                dealDamage = true;          // Deal damage
            }
        }


        // Disables damage if turret damage is disabled
        if (bulletType == "MachineGun" || bulletType == "SuperMachineGun" || bulletType == "SniperTurret")
        {
            // If turret damage is disabled
            if (!JSONManager.gameData.GameStats.DoTurretDamage)
            {
                dealDamage = false;     // Don't deal damage
            }
        }

        if (dealDamage)
        {
            // Damage the entity
            entityManager.DamageEntity(damage, collision.gameObject);
        }

        if (destroyBullet)
        {
            // Delete the bullet's game object
            Destroy(gameObject);
        }
    }
}