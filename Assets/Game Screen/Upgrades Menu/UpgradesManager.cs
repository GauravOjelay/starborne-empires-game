using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradesManager : MonoBehaviour
{
    // Back and upgrades menu buttons
    public Button backButton;
    public GameObject upgradesMenu;

    // Crystal count display
    public TMP_Text crystalCountDisplay;

    // Upgrades list
    // { GameObject upgrade, string upgradeType, Button upgButton, TMP_Text levelDisplay }
    private readonly List<List<object>> upgradesList = new();

    // Upgrade game objects
    // Contains the buttons, progress bar and upgrade level displays
    public GameObject health;
    public GameObject healthRegenRate;
    public GameObject bulletReloadRate;
    public GameObject bulletDamage;
    public GameObject bulletRange;
    public GameObject missileDamage;
    public GameObject maxVelocity;
    public GameObject resourceMultiplier;
    public GameObject turretReloadRateMultiplier;
    public GameObject turretDamageMultiplier;

    // Level displays
    // Displays the level of each upgrade
    public TMP_Text healthLevelDisplay;
    public TMP_Text healthRegenRateLevelDisplay;
    public TMP_Text bulletReloadRateLevelDisplay;
    public TMP_Text bulletDamageLevelDisplay;
    public TMP_Text bulletRangeLevelDisplay;
    public TMP_Text missileDamageLevelDisplay;
    public TMP_Text maxVelocityLevelDisplay;
    public TMP_Text resourceMultiplierLevelDisplay;
    public TMP_Text turretReloadRateMultiplierLevelDisplay;
    public TMP_Text turretDamageMultiplierLevelDisplay;

    // Upgrade buttons
    public Button healthUpgBtn;
    public Button healthRegenRateUpgBtn;
    public Button bulletReloadRateUpgBtn;
    public Button bulletDamageUpgBtn;
    public Button bulletRangeUpgBtn;
    public Button missileDamageUpgBtn;
    public Button maxVelocityUpgBtn;
    public Button resourceMultiplierUpgBtn;
    public Button turretReloadRateMultiplierUpgBtn;
    public Button turretDamageMultiplierUpgBtn;
    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Add to the upgrades list
        upgradesList.Add(new List<object> { health, "Health", healthUpgBtn, healthLevelDisplay });
        upgradesList.Add(new List<object> { healthRegenRate, "HealthRegenRate", healthRegenRateUpgBtn, healthRegenRateLevelDisplay });
        upgradesList.Add(new List<object> { bulletReloadRate, "BulletReloadRate", bulletReloadRateUpgBtn, bulletReloadRateLevelDisplay });
        upgradesList.Add(new List<object> { bulletDamage, "BulletDamage", bulletDamageUpgBtn, bulletDamageLevelDisplay });
        upgradesList.Add(new List<object> { bulletRange, "BulletRange", bulletRangeUpgBtn, bulletRangeLevelDisplay });
        upgradesList.Add(new List<object> { missileDamage, "MissileDamage", missileDamageUpgBtn, missileDamageLevelDisplay });
        upgradesList.Add(new List<object> { maxVelocity, "MaxVelocity", maxVelocityUpgBtn, maxVelocityLevelDisplay });
        upgradesList.Add(new List<object> { resourceMultiplier, "ResourceMultiplier", resourceMultiplierUpgBtn, resourceMultiplierLevelDisplay });
        upgradesList.Add(new List<object> { turretReloadRateMultiplier, "TurretReloadRateMultiplier", turretReloadRateMultiplierUpgBtn, turretReloadRateMultiplierLevelDisplay });
        upgradesList.Add(new List<object> { turretDamageMultiplier, "TurretDamageMultiplier", turretDamageMultiplierUpgBtn, turretDamageMultiplierLevelDisplay });

        // Set up button onClick listeners
        healthUpgBtn.onClick.AddListener(() => OnUpgradeButtonPressed(healthUpgBtn));
        healthRegenRateUpgBtn.onClick.AddListener(() => OnUpgradeButtonPressed(healthRegenRateUpgBtn));
        bulletReloadRateUpgBtn.onClick.AddListener(() => OnUpgradeButtonPressed(bulletReloadRateUpgBtn));
        bulletDamageUpgBtn.onClick.AddListener(() => OnUpgradeButtonPressed(bulletDamageUpgBtn));
        bulletRangeUpgBtn.onClick.AddListener(() => OnUpgradeButtonPressed(bulletRangeUpgBtn));
        missileDamageUpgBtn.onClick.AddListener(() => OnUpgradeButtonPressed(missileDamageUpgBtn));
        maxVelocityUpgBtn.onClick.AddListener(() => OnUpgradeButtonPressed(maxVelocityUpgBtn));
        resourceMultiplierUpgBtn.onClick.AddListener(() => OnUpgradeButtonPressed(resourceMultiplierUpgBtn));
        turretReloadRateMultiplierUpgBtn.onClick.AddListener(() => OnUpgradeButtonPressed(turretReloadRateMultiplierUpgBtn));
        turretDamageMultiplierUpgBtn.onClick.AddListener(() => OnUpgradeButtonPressed(turretDamageMultiplierUpgBtn));
        backButton.onClick.AddListener(OnBackPressed);
    }

    // Update is called once per frame
    void Update()
    {
        // The button is green if affordable, and dark green if not affordable
        ManageButtonColours();

        // Show the player how many crystals they have
        DisplayCrystalCount();

        // Show the information such as the current level and upgrade cost
        DisplayUpgradesInformation();
    }

    private void DisplayUpgradesInformation()
    {
        // Iterates through each list in the upgrades 2D list
        for (int i = 0; i < upgradesList.Count; i++)
        {
            // Get the upgrade game object
            GameObject upgradeGameObject = (GameObject)upgradesList[i][0];

            // Get the upgrade type
            string upgradeType = (string)upgradesList[i][1];

            // Get the button 
            Button button = (Button)upgradesList[i][2];

            // Get the level display
            TMP_Text levelDisplay = (TMP_Text)upgradesList[i][3];

            // Get the level
            int level = GetLevel(upgradeType);

            // If the level is less than the max level (10)
            if (level < 10)
            {
                // Show the cost of the next upgrade
                DisplayUpgradeCost(button, upgradeType);

                // Show how far away the user is away from max level
                DisplayUpgradeBar(upgradeGameObject, level);

                // Display the level number
                DisplayLevel(levelDisplay, level);
            }
            else
            {
                // The upgrade bar will be full if the level is 10
                DisplayUpgradeBar(upgradeGameObject, 10);
            }
        }
    }

    private void DisplayCrystalCount()
    {
        // Display the crystal count, rounded to the nearest integer
        crystalCountDisplay.text = Mathf.Round(JSONManager.gameData.TotalResourceStats.TotalCounts.CrystalsCount).ToString();
    }

    private void DisplayUpgradeCost(Button upgradeBtn, string upgradeType)
    {
        // Get the text which displays the upgrade cost
        TMP_Text upgradeCostText = upgradeBtn.GetComponentInChildren<TMP_Text>();

        // Get the upgrade cost
        float upgradeCost = GetUpgradeCost(upgradeType, GetLevel(upgradeType) + 1);

        // Round the upgrade cost
        upgradeCost = Mathf.Round(upgradeCost);

        // Display the upgrade cost
        upgradeCostText.text = $"upgrade: {upgradeCost}";
    }

    private void DisplayUpgradeBar(GameObject upgrade, int level)
    {
        // Get the upgrade bar
        Slider upgradeBar = upgrade.GetComponentInChildren<Slider>();

        // Set the upgrade bar's value to the current level / max level
        upgradeBar.value = level / 10f;
    }

    private void DisplayLevel(TMP_Text levelDisplay, int level)
    {
        // Sets the level display's text to the current level
        levelDisplay.text = $"Level {level}";
    }



    private void ManageButtonColours()
    {
        // Get the player's crystal count
        float crystalCount = JSONManager.gameData.TotalResourceStats.TotalCounts.CrystalsCount;


        // Iterates through each list in the upgrades 2D list
        for (int i = 0; i < upgradesList.Count; i++)
        {
            // Get the upgrade type
            string upgradeType = (string)upgradesList[i][1];

            // Get the button 
            Button button = (Button)upgradesList[i][2];

            // Get the level display
            TMP_Text levelDisplay = (TMP_Text)upgradesList[i][3];

            // Get the current level of the upgrade
            int level = GetLevel(upgradeType);

            // If the level is less than 10
            if (level < 10)
            {
                // Get the upgrade cost for the next level (if it's not max level)
                float upgradeCost = GetUpgradeCost(upgradeType, level + 1);

                // If the player can afford the upgrade
                if (crystalCount > upgradeCost)
                {
                    // Enable the button to be clicked
                    EnableButton(button);
                }
                else
                {
                    // Disable the button from being clicked
                    DisableButton(button);
                }
            }

            // If the level is 10
            else
            {
                // Display that the button is max level
                DisplayMaxLevel(button, levelDisplay);
            }
        }
    }

    private void DisableButton(Button button)
    {
        // Make the button unselectable
        button.interactable = false;
    }

    private void EnableButton(Button button)
    {
        // Make the button selectable
        button.interactable = true;
    }

    private void DisplayMaxLevel(Button button, TMP_Text levelDisplay)
    {
        // Load "max level" text
        levelDisplay.text = "Max level";

        // Disable the button
        DisableButton(button);
    }


    private void OnBackPressed()
    {
        // Close the menu
        upgradesMenu.SetActive(false);
    }

    private void OnUpgradeButtonPressed(Button button)
    {

        string upgradeType = "";

        // The for loop below finds the string upgradeType based on the button
        // Iterates through each list in the upgrades 2D list
        for (int i = 0; i < upgradesList.Count; i++)
        {
            // If the button in the list matches the inputted button
            if ((Button)upgradesList[i][2] == button)
            {
                // Set the upgrade type to the one in this list
                upgradeType = (string)upgradesList[i][1];

                // Break from the loop
                break;
            }
        }

        // Get current level
        int level = GetLevel(upgradeType);

        // Deduct from the player's crystal count
        JSONManager.gameData.TotalResourceStats.TotalCounts.CrystalsCount -= GetUpgradeCost(upgradeType, level);

        // Increase the upgrade level
        SetLevel(upgradeType, level + 1);

        // Apply the upgrade
        UpdateGameWithUpgrade(upgradeType);
    }












    // Get and set methods with reflection
    // Using ChatGPT
    private float GetUpgradeCost(string upgradeType, int level)
    {
        // The dictionary of costs, <levelX, cost>
        var upgradesStats = JSONManager.gameData?.UpgradesStats;
        if (upgradesStats == null)
        {
            Debug.LogError("UpgradesStats is null. Cannot get upgrade cost.");
            return -1f;
        }

        // Get the property for the specified upgrade type 
        var upgradeTypeProp = typeof(UpgradesStats).GetProperty(upgradeType);
        if (upgradeTypeProp == null)
        {
            Debug.LogError($"Property '{upgradeType}' not found in UpgradesStats.");
            return -1f;
        }

        var upgradeTypeInstance = upgradeTypeProp.GetValue(upgradesStats);
        if (upgradeTypeInstance == null)
        {
            Debug.LogError($"Upgrade type '{upgradeType}' instance is null.");
            return -1f;
        }

        // Get the UpgCosts dictionary property from the upgrade type
        var upgCostsProp = upgradeTypeInstance.GetType().GetProperty("UpgCosts");
        if (upgCostsProp == null)
        {
            Debug.LogError($"UpgCosts property not found in {upgradeType}.");
            return -1f;
        }

        if (upgCostsProp.GetValue(upgradeTypeInstance) is not Dictionary<string, float> upgradeCosts)
        {
            Debug.LogError($"UpgCosts dictionary is null or of wrong type in {upgradeType}.");
            return -1f;
        }

        // Compose the level key string (e.g., "level3")
        string levelKey = "level" + level.ToString();

        // Check if the dictionary contains the requested level
        if (!upgradeCosts.ContainsKey(levelKey))
        {
            Debug.LogError($"Level key '{levelKey}' not found in UpgCosts for {upgradeType}.");
            return -1f;
        }

        // Get the upgrade cost of the level
        float cost = upgradeCosts[levelKey];

        // Return the upgrade cost
        return cost;
    }


    private int GetLevel(string upgradeType)
    {
        // Ensure UpgradesStats exists
        var upgradesStats = JSONManager.gameData?.UpgradesStats;
        if (upgradesStats == null)
        {
            Debug.LogError("UpgradesStats is null.");
            return -1;
        }

        // Get the property for the upgrade type
        var upgradeProp = typeof(UpgradesStats).GetProperty(upgradeType);
        if (upgradeProp == null)
        {
            Debug.LogError($"Property '{upgradeType}' not found in UpgradesStats.");
            return -1;
        }

        // Get the instance of the upgrade
        var upgradeInstance = upgradeProp.GetValue(upgradesStats);
        if (upgradeInstance == null)
        {
            Debug.LogError($"Upgrade instance '{upgradeType}' is null.");
            return -1;
        }

        // Get the 'Level' property
        var levelProp = upgradeInstance.GetType().GetProperty("Level");
        if (levelProp == null)
        {
            Debug.LogError($"'Level' property not found in upgrade '{upgradeType}'.");
            return -1;
        }

        // Try to get and cast the value
        object levelObj = levelProp.GetValue(upgradeInstance);
        if (levelObj == null || levelObj is not int level)
        {
            Debug.LogError($"Failed to retrieve or cast 'Level' for '{upgradeType}'.");
            return -1;
        }

        // Return the current level
        return level;
    }


    private void SetLevel(string upgradeType, int level)
    {
        var upgradesStats = JSONManager.gameData?.UpgradesStats;
        if (upgradesStats == null)
        {
            Debug.LogError("UpgradesStats is null.");
            return;
        }

        // Get the property for the upgrade type
        var upgradeProp = typeof(UpgradesStats).GetProperty(upgradeType);
        if (upgradeProp == null)
        {
            Debug.LogError($"Property '{upgradeType}' not found in UpgradesStats.");
            return;
        }

        // Get the instance of the upgrade
        var upgradeInstance = upgradeProp.GetValue(upgradesStats);
        if (upgradeInstance == null)
        {
            Debug.LogError($"Upgrade instance '{upgradeType}' is null.");
            return;
        }

        // Get the 'Level' property
        var levelProp = upgradeInstance.GetType().GetProperty("Level");
        if (levelProp == null)
        {
            Debug.LogError($"'Level' property not found in upgrade '{upgradeType}'.");
            return;
        }

        // Set the level value
        try
        {
            levelProp.SetValue(upgradeInstance, level);
        }
        catch (Exception ex)
        {
            Debug.LogError($"Failed to set level for '{upgradeType}': {ex.Message}");
        }
    }


    private float GetUpgradeValue(string upgradeType, int level)
    {
        var upgradesStats = JSONManager.gameData?.UpgradesStats;
        if (upgradesStats == null)
        {
            Debug.LogError("UpgradesStats is null.");
            return -1f;
        }

        // Get the property for the upgrade type
        var upgradeProp = typeof(UpgradesStats).GetProperty(upgradeType);
        if (upgradeProp == null)
        {
            Debug.LogError($"Property '{upgradeType}' not found in UpgradesStats.");
            return -1f;
        }

        // Get the upgrade instance
        var upgradeInstance = upgradeProp.GetValue(upgradesStats);
        if (upgradeInstance == null)
        {
            Debug.LogError($"Upgrade instance '{upgradeType}' is null.");
            return -1f;
        }

        // Get the 'Values' property (dictionary of values)
        var valuesProp = upgradeInstance.GetType().GetProperty("Values");
        if (valuesProp == null)
        {
            Debug.LogError($"'Values' property not found in upgrade '{upgradeType}'.");
            return -1f;
        }

        // Cast the property value to a Dictionary<string, float>
        var upgradeValues = valuesProp.GetValue(upgradeInstance) as Dictionary<string, float>;
        if (upgradeValues == null)
        {
            Debug.LogError($"Failed to cast 'Values' property to Dictionary<string, float> for '{upgradeType}'.");
            return -1f;
        }

        string levelKey = "level" + level;

        // Check if the level key exists
        if (!upgradeValues.ContainsKey(levelKey))
        {
            Debug.LogError($"'{levelKey}' not found in Values dictionary for '{upgradeType}'.");
            return -1f;
        }

        // Return the value for the specified level
        return upgradeValues[levelKey];
    }





    private void UpdateGameWithUpgrade(string upgradeType)
    {
        // Get the upgrade value of the current level
        float upgradeValue = GetUpgradeValue(upgradeType, GetLevel(upgradeType));

        // Update the new stat with the upgrade with switch-cases statemnet
        switch (upgradeType)
        {
            case "Health":
                JSONManager.gameData.PlayerInfo.PlayerStats.PlayerHealth.MaxHealth = upgradeValue;
                break;

            case "HealthRegenRate":
                JSONManager.gameData.PlayerInfo.PlayerStats.PlayerHealth.HealthRegenRate = upgradeValue;
                break;

            case "BulletReloadRate":
                JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.BulletReloadRate = upgradeValue;
                break;

            case "BulletDamage":
                JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.BulletDamage = upgradeValue;
                break;

            case "BulletRange":
                JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.BulletRange = upgradeValue;
                break;

            case "MissileDamage":
                JSONManager.gameData.PlayerInfo.PlayerStats.PlayerWeapons.MissileDamage = upgradeValue;
                break;

            case "MaxVelocity":
                JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.MaxVelocity = upgradeValue;
                break;

            case "ResourceMultiplier":
                JSONManager.gameData.TotalResourceStats.TotalRates.ResourceMultiplier = upgradeValue;
                break;

            case "TurretReloadRateMultiplier":
                JSONManager.gameData.BuildingStats.TurretStats.TurretReloadRateMultiplier = upgradeValue;
                break;

            case "TurretDamageMultiplier":
                JSONManager.gameData.BuildingStats.TurretStats.TurretDamageMultiplier = upgradeValue;
                break;
        }
    }
}
