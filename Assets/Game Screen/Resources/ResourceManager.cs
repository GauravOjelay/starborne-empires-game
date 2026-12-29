using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResourceManager : MonoBehaviour
{
    // Planet manager
    PlanetManager planetManager;

    // Resource update timer & interval
    private float rateTimer = 0;
    private readonly float rateUpdateInterval = 1;

    // Resource displays
    public TMP_Text resourceCountsDisplay;
    public TMP_Text resourceRatesDisplay;
    public TMP_Text populationDisplay;
    public TMP_Text netOilDisplay;

    // Level display
    public Slider xpLevelBar;
    public TMP_Text levelDisplay;

    private void Start()
    {
        // Get planet manager
        planetManager = FindAnyObjectByType<PlanetManager>();
    }
    

    private void Update()
    {
        // Increases the timer
        rateTimer += Time.deltaTime;

        // If the timer is greater than the update interval
        if (rateTimer > rateUpdateInterval)
        {
            // Reset the timer
            rateTimer = 0;

            // Calculate the new resource generation rates
            CalculateRates();
        }
    }

    public void CalculateRates() 
    {
        // Sets the temporary resource rates to 0
        float netOilPerSecond = 0;
        float oilPerSecond = 0;
        float ironPerSecond = 0;
        float titaniumPerSecond = 0;
        float uraniumPerSecond = 0;
        float crystalsPerSecond = 0;

        // Iterates through all the planets
        for (int i = 1; i < 9; i++)
        {
            netOilPerSecond += planetManager.GetPlanetResourceRate(i, "NetOil");
            oilPerSecond += planetManager.GetPlanetResourceRate(i, "Oil");
            ironPerSecond += planetManager.GetPlanetResourceRate(i, "Iron");
            titaniumPerSecond += planetManager.GetPlanetResourceRate(i, "Titanium");
            uraniumPerSecond += planetManager.GetPlanetResourceRate(i, "Uranium");
            crystalsPerSecond += planetManager.GetPlanetResourceRate(i, "Crystals");
        }

        // Get the resource multiplier
        float resourceMultiplier = JSONManager.gameData.TotalResourceStats.TotalRates.ResourceMultiplier;

        // Multiply each resource by the resource multiplier
        netOilPerSecond *= resourceMultiplier;
        oilPerSecond *= resourceMultiplier;
        ironPerSecond *= resourceMultiplier;
        titaniumPerSecond *= resourceMultiplier;
        uraniumPerSecond *= resourceMultiplier;
        crystalsPerSecond *= resourceMultiplier;

        // Update the new resource rates
        JSONManager.gameData.TotalResourceStats.TotalRates.NetOilPerSecond = netOilPerSecond;
        JSONManager.gameData.TotalResourceStats.TotalRates.OilPerSecond = oilPerSecond;
        JSONManager.gameData.TotalResourceStats.TotalRates.IronPerSecond = ironPerSecond;
        JSONManager.gameData.TotalResourceStats.TotalRates.TitaniumPerSecond = titaniumPerSecond;
        JSONManager.gameData.TotalResourceStats.TotalRates.UraniumPerSecond = uraniumPerSecond;
        JSONManager.gameData.TotalResourceStats.TotalRates.CrystalsPerSecond = crystalsPerSecond;

        // Update resource counts per second
        UpdateResourceCounts();
    }


    public void UpdateResourceCounts()
    {
        // Add to each resource
        // The rate at which it is being generated per second
        JSONManager.gameData.TotalResourceStats.TotalCounts.NetOilCount += JSONManager.gameData.TotalResourceStats.TotalRates.NetOilPerSecond;
        JSONManager.gameData.TotalResourceStats.TotalCounts.OilCount += JSONManager.gameData.TotalResourceStats.TotalRates.OilPerSecond;
        JSONManager.gameData.TotalResourceStats.TotalCounts.IronCount += JSONManager.gameData.TotalResourceStats.TotalRates.IronPerSecond;
        JSONManager.gameData.TotalResourceStats.TotalCounts.TitaniumCount += JSONManager.gameData.TotalResourceStats.TotalRates.TitaniumPerSecond;
        JSONManager.gameData.TotalResourceStats.TotalCounts.UraniumCount += JSONManager.gameData.TotalResourceStats.TotalRates.UraniumPerSecond;
        JSONManager.gameData.TotalResourceStats.TotalCounts.CrystalsCount += JSONManager.gameData.TotalResourceStats.TotalRates.CrystalsPerSecond;

        // Display the resources
        DisplayResources();
    }


    public void DisplayResources()
    {
        // Displays the resource counts, rounded to the nearest integer
        if (resourceCountsDisplay != null)
        {
            resourceCountsDisplay.text =
                Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalCounts.OilCount).ToString() + "\n" +
                Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalCounts.IronCount).ToString() + "\n" +
                Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalCounts.TitaniumCount).ToString() + "\n" +
                Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalCounts.UraniumCount).ToString() + "\n" +
                Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalCounts.CrystalsCount).ToString();
        }
        else
        {
            Debug.LogError("Resource counts display is null. Cannot update resource counts display.");
        }

        // Displays the rate of resource production per second, rounded to the nearest integer
        if (resourceRatesDisplay != null)
        {
            resourceRatesDisplay.text =
                "(" + Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalRates.OilPerSecond).ToString() + "/sec)" + "\n" +
                "(" + Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalRates.IronPerSecond).ToString() + "/sec)" + "\n" +
                "(" + Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalRates.TitaniumPerSecond).ToString() + "/sec)" + "\n" +
                "(" + Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalRates.UraniumPerSecond).ToString() + "/sec)" + "\n" +
                "(" + Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalRates.CrystalsPerSecond).ToString() + "/sec)";
        }
        else
        {
            Debug.LogError("Resource rates display is null. Cannot update resource rates display.");
        }

        // Displays the universal population and universal population demand
        if (populationDisplay != null)
        {
            populationDisplay.text =
                "universal population: " + JSONManager.gameData.TotalResourceStats.TotalCounts.UniversalPopulationCount + "\n" +
                "universal pop. demand: " + JSONManager.gameData.TotalResourceStats.TotalCounts.UniversalPopulationDemand;
        }
        else
        {
            Debug.LogError("Population display is null. Cannot update population display.");
        }


        if (netOilDisplay != null)
        {
            // Show the net oil
            netOilDisplay.text = "Net oil: " + Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalCounts.NetOilCount).ToString();
        }
        else
        {
            Debug.LogError("Net oil display is null. Cannot update net oil display.");
        }

        // Update the bar
        UpdateLevelBar();

        // Check for player level upgrades
        CheckAndUpgradePlayerLevel();

        if (levelDisplay != null)
        {
            // Show the player's level
            levelDisplay.text = "Level: " + JSONManager.gameData.XpLevelStats.CurrentLevel;
        }
        else
        {
            Debug.LogError("Level display is null. Cannot show the level.");
        }
    }

    private void CheckAndUpgradePlayerLevel()
    {
        // Get the player's current level
        int currentLevel = JSONManager.gameData.XpLevelStats.CurrentLevel;

        // If the level is less than 10 (the max level)
        if (currentLevel < 10)
        {
            // Get the player's net oil
            float netOil = JSONManager.gameData.TotalResourceStats.TotalCounts.NetOilCount;

            // Find the net oil required for the next level
            float requiredNetOil = GetNetOilForLevel(currentLevel + 1);

            // If the player's net oil is greater than the net oil required for the next upgrade
            if (netOil > requiredNetOil)
            {
                // Upgrade the player's XP level
                JSONManager.gameData.XpLevelStats.CurrentLevel += 1;

                MakeGameHarder(JSONManager.gameData.XpLevelStats.CurrentLevel);
            }

        }
    }

    // Makes the game harder
    // Makes aliens and asteroids more dangerous
    private void MakeGameHarder(int level)
    {
        var xpLevel = JSONManager.gameData.XpLevelStats.GetType().GetProperty($"XpLevel{level}")?.GetValue(JSONManager.gameData.XpLevelStats);

        JSONManager.gameData.AlienStats.SpawnRate = (float)xpLevel.GetType().GetProperty("AlienSpawnRate")?.GetValue(xpLevel);
        JSONManager.gameData.AlienStats.MaxCount = (int)xpLevel.GetType().GetProperty("MaxAliens")?.GetValue(xpLevel);
        JSONManager.gameData.AlienStats.MaxHealth = (float)xpLevel.GetType().GetProperty("AlienHP")?.GetValue(xpLevel);
        JSONManager.gameData.AlienStats.BulletDamage = (float)xpLevel.GetType().GetProperty("AlienDamage")?.GetValue(xpLevel);
        JSONManager.gameData.AsteroidStats.MinSpawnAngularVelocity = (float)xpLevel.GetType().GetProperty("AsteroidSpawnVelocity")?.GetValue(xpLevel);
        JSONManager.gameData.AsteroidStats.MaxHealth = (float)xpLevel.GetType().GetProperty("AsteroidHP")?.GetValue(xpLevel);
    }

    // Find the net oil required for the level with reflection
    // E.g. JSONManager.gameData.XpLevelStats.XpLevel2.NetOil
    // Source: ChatGPT
    private float GetNetOilForLevel(int level)
    {
        // Construct the property name for the given level (e.g., "XpLevel5")
        string nextLevelPropertyName = $"XpLevel{level}";

        // Get the XpLevelStats object from game data
        var xpLevelStats = JSONManager.gameData?.XpLevelStats;
        if (xpLevelStats == null)
        {
            Debug.LogError("XpLevelStats is null. Cannot retrieve XP level data.");
            return -1f;
        }

        // Use reflection to get the PropertyInfo for the specific level property
        var propertyInfo = xpLevelStats.GetType().GetProperty(nextLevelPropertyName);
        if (propertyInfo == null)
        {
            Debug.LogError($"Property '{nextLevelPropertyName}' not found in XpLevelStats.");
            return -1f;
        }

        // Get the value of the level property and cast it to XpLevel
        var nextLevelObj = propertyInfo.GetValue(xpLevelStats);
        if (nextLevelObj == null)
        {
            Debug.LogError($"Property '{nextLevelPropertyName}' returned null.");
            return -1f;
        }

        // Try to cast to XpLevel
        if (nextLevelObj is not XpLevel nextLevel)
        {
            Debug.LogError($"Failed to cast '{nextLevelPropertyName}' to XpLevel.");
            return -1f;
        }

        // Get the NetOil value from the XpLevel object
        float requiredNetOil = nextLevel.NetOil;

        // Return the required NetOil
        return requiredNetOil;
    }


    private void UpdateLevelBar()
    {
        // Get the player's current level
        int currentLevel = JSONManager.gameData.XpLevelStats.CurrentLevel;

        if (currentLevel < 10)
        {
            // Get the current net oil
            float currentNetOil = JSONManager.gameData.TotalResourceStats.TotalCounts.NetOilCount;

            // The net oil needed to get the current level
            float netOilForCurrentLevel = GetNetOilForLevel(currentLevel);

            // The net oil needed to get the next level
            float netOilForNextLevel = GetNetOilForLevel(currentLevel + 1);

            // Work out xpBarFill amount
            float xpBarFill = (currentNetOil - netOilForCurrentLevel) / (netOilForNextLevel - netOilForCurrentLevel);

            // Set the fill
            xpLevelBar.value = xpBarFill;
        }
        else
        {
            // Set xpBar's value to 100% at level 10
            xpLevelBar.value = 1;
        }
    }
}
