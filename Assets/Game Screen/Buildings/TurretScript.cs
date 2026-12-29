using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class TurretScript : MonoBehaviour
{
    // Weapons manager
    WeaponsManager weaponsManager;

    // Turret sound effetc
    private AudioSource turretSound;

    // Weapon timer & range
    private float reloadTimer = 0f;
    private float defaultReloadRate; // The default reload rate of each turret
    private float multipliedReloadRate; // The reload rate with the multiplier taken into account
    private float range;

    // Healthbar
    private UnityEngine.UI.Slider healthBar;

    // Turret and weapon types
    public string turretType;
    private string weaponType;

    // Weapon prefabs
    private GameObject bulletPrefab;
    private GameObject missilePrefab;

    // Health
    public float health;
    EntityManager entityManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Get the weapons manager
        weaponsManager = FindAnyObjectByType<WeaponsManager>();

        // Get entity manager
        entityManager = FindAnyObjectByType<EntityManager>();

        // Get health
        health = JSONManager.gameData.BuildingStats.UniversalBuildingConstants.MaxBuildingHealthConstant;

        // Get the health bar
        Transform healthBarTransform = transform.Find("HealthBar/Canvas/Bar");
        healthBar = healthBarTransform.GetComponent<UnityEngine.UI.Slider>();

        // Get the bullet and missile prefab
        bulletPrefab = Resources.Load<GameObject>("PlayerBullet");
        missilePrefab = Resources.Load<GameObject>("Missile");

        turretSound = GetComponent<AudioSource>();
    }

    public void Initialise(string turretType)
    {
        this.turretType = turretType;

        if (turretType == "MachineGun")
        {
            // Gets the machine gun stats
            defaultReloadRate = JSONManager.gameData.BuildingStats.TurretStats.MachineGun.ReloadRate;
            range = JSONManager.gameData.BuildingStats.TurretStats.MachineGun.Range;
            weaponType = "bullet";
        }
        else if (turretType == "SuperMachineGun")
        {
            // Gets the super machine gun stats
            defaultReloadRate = JSONManager.gameData.BuildingStats.TurretStats.SuperMachineGun.ReloadRate;
            range = JSONManager.gameData.BuildingStats.TurretStats.SuperMachineGun.Range;
            weaponType = "bullet";
        }
        else if (turretType == "SniperTurret")
        {
            // Gets the sniper turret stats
            defaultReloadRate = JSONManager.gameData.BuildingStats.TurretStats.SniperTurret.ReloadRate;
            range = JSONManager.gameData.BuildingStats.TurretStats.SniperTurret.Range;
            weaponType = "bullet";
        }

        else if (turretType == "MissileLauncher")
        {
            // Gets the missile launcher stats
            defaultReloadRate = JSONManager.gameData.BuildingStats.TurretStats.MissileLauncher.ReloadRate;
            range = JSONManager.gameData.BuildingStats.TurretStats.MissileLauncher.Range;
            weaponType = "missile";
        }

    }

    private void FireTarget()
    {
        // Scan for aliens or asteroids
        Collider2D[] entities = Physics2D.OverlapCircleAll(transform.position, range);
        
        // List containing only asteroids and aliens
        List<Collider2D> asteroidsAndAliens = new();

        // Iterates through the full entity collider list
        foreach (Collider2D entity in entities)
        {
            // Filters to only aliens and asteroids
            if (entity.CompareTag("alien") || entity.CompareTag("asteroid"))
            {
                // Add to asteroid and aliens list
                asteroidsAndAliens.Add(entity);
            }
        }

        // Sets shortest distance to infinity
        float shortestDistance = float.PositiveInfinity;

        // Sets closest collider to null
        Collider2D closestCollider = null;

        // Iterates through each entity
        foreach (Collider2D asteroidOrAlien in asteroidsAndAliens)
        {
            // Works out the distance from the entity and turret
            float newDistance = Vector2.Distance(asteroidOrAlien.transform.position, transform.position);
            
            // If the distance is less than the shortest recorded distance
            if (newDistance < shortestDistance)
            {
                shortestDistance = newDistance; // Store the new distance
                closestCollider = asteroidOrAlien; // Store the collider
            }
        }

        // If there is a collider within the given range
        if (closestCollider != null)
        {
            // Work out angle between turret and collider
            Vector2 direction = (closestCollider.transform.position - transform.position).normalized;

            // Work out angle of bullet
            float angleOfWeapon = (Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg) - 90;

            // Work out angle of turret
            float angleOfTurret = (Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg + 180);

            // Convert to z-rotation
            Quaternion weaponRotation = Quaternion.Euler(0, 0, angleOfWeapon);
            Quaternion turretRotation = Quaternion.Euler(0, 0, angleOfTurret);

            // Set the turret's rotation in the direction of the entity
            gameObject.transform.rotation = turretRotation;


            AudioSource sound;

            // Sets sound to null if building sounds is disabled
            if (!JSONManager.gameData.GameStats.DoBuildingSounds)
            {
                sound = null;
            }
            else
            {
                sound = turretSound;
            }

            if (weaponsManager != null)
            {
                if (turretType == "MissileLauncher")
                {
                    // Instantiate the missile prefab
                    weaponsManager.ManageWeaponFiring(ref reloadTimer, multipliedReloadRate, weaponType, turretType, missilePrefab, transform.position, weaponRotation, null, sound);
                }
                else
                {
                    // Intantiate the bullet prefab
                    weaponsManager.ManageWeaponFiring(ref reloadTimer, multipliedReloadRate, weaponType, turretType, bulletPrefab, transform.position, weaponRotation, null, sound);
                }
            }
            else
            {
                Debug.LogError("WeaponsManager is null. Cannot fire weapon.");
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Aim towards the target
        FireTarget();

        // Regenerate health
        entityManager.RegenerateHealth(ref health, JSONManager.gameData.BuildingStats.UniversalBuildingConstants.MaxBuildingHealthConstant, JSONManager.gameData.BuildingStats.UniversalBuildingConstants.BuildingHealthRegenRateConstant);

        // Updates the health bar
        entityManager.UpdateHealthBar(ref healthBar, health, JSONManager.gameData.BuildingStats.UniversalBuildingConstants.MaxBuildingHealthConstant);
    
        // Update the multiplied reload rate (in case there are any changes to it from upgrades)
        multipliedReloadRate = defaultReloadRate / JSONManager.gameData.BuildingStats.TurretStats.TurretReloadRateMultiplier;
    }
}