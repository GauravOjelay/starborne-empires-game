using UnityEngine;

public class BuildingScript : MonoBehaviour
{
    public string buildingType;
    public float rotation;


    //public float position;
    public int planetNumber;

    // Health
    public float health;
    private EntityManager entityManager;
    private UnityEngine.UI.Slider healthBar;


    private void Start()
    {
        // Initialise health information
        health = JSONManager.gameData.BuildingStats.UniversalBuildingConstants.MaxBuildingHealthConstant;

        // Get the health bar
        Transform healthBarTransform = transform.Find("HealthBar/Canvas/Bar");
        healthBar = healthBarTransform.GetComponent<UnityEngine.UI.Slider>();

        entityManager = FindAnyObjectByType<EntityManager>();
    }

    public void Initialise(int planetNumber, string buildingType)
    {
        this.planetNumber = planetNumber;
        this.buildingType = buildingType;
    }

    private void Update()
    {
        RegenerateBuildingHealth();
    }

    public void RegenerateBuildingHealth()
    {
        // Checks entityManager isn't null
        if (entityManager != null)
        {
            // Regenerates the health
            entityManager.RegenerateHealth(
                ref health,
                JSONManager.gameData.BuildingStats.UniversalBuildingConstants.MaxBuildingHealthConstant,
                JSONManager.gameData.BuildingStats.UniversalBuildingConstants.BuildingHealthRegenRateConstant
            );

            // Updates the health bar
            entityManager.UpdateHealthBar(ref healthBar, health, JSONManager.gameData.BuildingStats.UniversalBuildingConstants.MaxBuildingHealthConstant);
        }
        else
        {
            Debug.LogError("EntityManager is null. Cannot update health bar.");
        }
    }
}
