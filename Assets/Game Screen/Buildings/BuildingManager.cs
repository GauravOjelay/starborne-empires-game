using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BuildingManager : MonoBehaviour
{
    // Buildings
    public GameObject city;
    public GameObject oilRig;
    public GameObject metalMine;
    public GameObject crystalsMine;
    public GameObject uraniumMine;

    // Turrets
    public GameObject machineGun;
    public GameObject superMachineGun;
    public GameObject sniperTurret;
    public GameObject missileLauncher;

    // PlanetManager
    PlanetManager planetManager;

    // Notice to press enter to place the building
    public GameObject enterToPlaceNotice;

    // Building preview information
    private GameObject activePreview;
    private string activePreviewName;

    // Costs of the building
    public GameObject costsDisplay;
    public TextMeshProUGUI oilCostDisplay;
    public TextMeshProUGUI ironCostDisplay;
    public TextMeshProUGUI titaniumCostDisplay;
    public TextMeshProUGUI uraniumCostDisplay;
    public TextMeshProUGUI crystalsCostDisplay;
    public TextMeshProUGUI demandDisplay;

    // Notice if the player can't afford the building
    public GameObject notEnoughPlanetPopulationNotice;
    public GameObject notEnoughUniversalPopulationNotice;
    public GameObject notEnoughResourcesNotice;

    // Building overlapping
    private readonly float overlapCooldown = 0.1f; // Check every 0.1 seconds
    private float timeSinceLastCheck = 0f;
    private bool overlapping = false;

    // Placement sound
    public AudioSource placementSound;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Initialise planetManager
        planetManager = FindAnyObjectByType<PlanetManager>();
    }

    // Update is called once per frame
    void Update()
    {
        ManageInputs();

        ManagePreviews();
    }


    private void ManageInputs()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)) // Selecting a city
        {
            HideBuildingPreview();
            activePreviewName = "City";
            activePreview = city;
        }

        if (Input.GetKeyDown(KeyCode.Alpha2)) // Selecting an oil rig
        {
            HideBuildingPreview();
            activePreviewName = "OilRig";
            activePreview = oilRig;
        }

        if (Input.GetKeyDown(KeyCode.Alpha3)) // Selecting a metal mine
        {
            HideBuildingPreview();
            activePreviewName = "MetalMine";
            activePreview = metalMine;
        }

        if (Input.GetKeyDown(KeyCode.Alpha4)) // Selecting a crystals mine
        {
            HideBuildingPreview();
            activePreviewName = "CrystalsMine";
            activePreview = crystalsMine;
        }

        if (Input.GetKeyDown(KeyCode.Alpha5)) // Selecting a uranium mine
        {
            HideBuildingPreview();
            activePreviewName = "UraniumMine";
            activePreview = uraniumMine;
        }

        if (Input.GetKeyDown(KeyCode.Alpha6)) // Selecting a machine gun
        {
            HideBuildingPreview();
            activePreviewName = "MachineGun";
            activePreview = machineGun;
        }

        if (Input.GetKeyDown(KeyCode.Alpha7)) // Selecting a super machine gun
        {
            HideBuildingPreview();
            activePreviewName = "SuperMachineGun";
            activePreview = superMachineGun;
        }

        if (Input.GetKeyDown(KeyCode.Alpha8)) // Selecting a sniper turret
        {
            HideBuildingPreview();
            activePreviewName = "SniperTurret";
            activePreview = sniperTurret;
        }

        if (Input.GetKeyDown(KeyCode.Alpha9)) // Selecting a missile launcher
        {
            HideBuildingPreview();
            activePreviewName = "MissileLauncher";
            activePreview = missileLauncher;
        }

        // Hides the building preview if esc is pressed
        if (Input.GetKeyDown(KeyCode.Escape) && activePreview != null)
        {
            HideBuildingPreview();
        }

    }


    private void ManagePreviews()
    {
        // Update the timer
        timeSinceLastCheck += Time.deltaTime;

        // If the preview isn't null, and if the timer passes the cooldown
        if (activePreview != null && timeSinceLastCheck >= overlapCooldown)
        {
            // Load the preview
            LoadBuildingPreview(activePreview);

            // Reset the timer
            timeSinceLastCheck = 0f;
        }

        // Hides the building preview if the player is off the ground
        if (!JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.OnGround && activePreview != null)
        {
            // Doesn't execute if the building is a turret
            if (activePreviewName != "MachineGun" && activePreviewName != "SuperMachineGun" && activePreviewName != "SniperTurret" && activePreviewName != "MissileLauncher")
            {
                HideBuildingPreview();
            }
        }


        // If the building preview is enabled, and if the preview isn't overlapping with a building
        if (activePreview != null && !overlapping)
        {
            // If the player presses enter
            if (Input.GetKeyDown(KeyCode.Return)) 
            {
                // Place the building
                PlaceOrDestroyBuilding(
                    JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.CurrentPlanetNumber,
                    activePreview,
                    activePreviewName,
                    true
                    );

                HideBuildingPreview();
            }
        }
    }


    private void LoadBuildingPreview(GameObject gameObject)
    {
        // Only loads buildings when the player is on the ground
        // Or if the selected building is a turret
        if (JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.OnGround
            || activePreviewName == "MachineGun"
            || activePreviewName == "SuperMachineGun"
            || activePreviewName == "SniperTurret"
            || activePreviewName == "MissileLauncher"
            )
        {

            // Makes this building visible
            gameObject.SetActive(true);

            // Enable the place notice
            enterToPlaceNotice.SetActive(true);
            
            // Change its color if it's overlapping and not a turret
            if (activePreviewName != "MachineGun" && activePreviewName != "SuperMachineGun" && activePreviewName != "SniperTurret" && activePreviewName != "MissileLauncher")
            {
                OverlapColorChange(gameObject);
            }            

            // Gets the costs and the population demand of the building
            Dictionary<string, float> costsAndDemand = GetBuildingCostAndDemand(activePreviewName);

            // Displays the costs of the building
            oilCostDisplay.text = costsAndDemand["Oil"].ToString();
            ironCostDisplay.text = costsAndDemand["Iron"].ToString();
            titaniumCostDisplay.text = costsAndDemand["Titanium"].ToString();
            uraniumCostDisplay.text = costsAndDemand["Uranium"].ToString();
            crystalsCostDisplay.text = costsAndDemand["Crystals"].ToString();
            demandDisplay.text = "Population demand: " + costsAndDemand["Demand"].ToString();
            costsDisplay.SetActive(true);
        }
    }

    private void OverlapColorChange(GameObject gameObject)
    {
        if (IsNearOtherBuildings(transform.position, 4))
        {
            // Make it slightly red if buildings are overlapping it
            gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 0.35f, 0.35f);

            // Set overlapping to true
            overlapping = true;

        }
        else
        {
            // Reset to its default colour if no buildings overlap it
            gameObject.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1);

            // Enable the place notice
            enterToPlaceNotice.SetActive(true);

            // Set overlapping to false
            overlapping = false;
        }

    }

    private void HideBuildingPreview()
    {
        // Hide all building game objects
        city.SetActive(false);
        oilRig.SetActive(false);
        metalMine.SetActive(false);
        crystalsMine.SetActive(false);
        uraniumMine.SetActive(false);
        machineGun.SetActive(false);
        superMachineGun.SetActive(false);
        sniperTurret.SetActive(false);
        missileLauncher.SetActive(false);

        // Hide the notice
        enterToPlaceNotice.SetActive(false);

        // Sets the preview to null
        activePreview = null;
        activePreviewName = null;

        // Hides the costs display
        costsDisplay.SetActive(false);

        overlapping = false;
    }

    private bool IsNearOtherBuildings(Vector2 position, float scanRadius)
    {
        // Get all colliders in the radius
        Collider2D[] colliders = Physics2D.OverlapCircleAll(position, scanRadius);

        if (colliders.Length > 0)
        {
            // Iterates through each of the colliders
            foreach (Collider2D col in colliders)
            {
                // Skip the current building (in order to avoid detecting itself)
                if (col.gameObject == activePreview)
                {
                    continue;
                }

                // Check if the collider has the building tag
                if (col.CompareTag("building")) 
                {
                    return true;
                }
            }
        }
        return false; // No building is overlapping the preview
    }




    public void PlaceOrDestroyBuilding(int planetNumber, GameObject building, string buildingType, bool placing)
    {
        // Find out if the player can afford the building (if placing)
        bool canAfford = false;

        if (placing)
        {
            canAfford = CheckAffordabilityAndDemand(planetNumber, buildingType);
        }

        // Gets the costs and the population demand of the building
        Dictionary<string, float> costsAndDemand = GetBuildingCostAndDemand(buildingType);

        float oilCostToBuy = costsAndDemand["Oil"];
        float ironCostToBuy = costsAndDemand["Iron"];
        float titaniumCostToBuy = costsAndDemand["Titanium"];
        float uraniumCostToBuy = costsAndDemand["Uranium"];
        float crystalsCostToBuy = costsAndDemand["Crystals"];
        int demandOfBuilding = (int)costsAndDemand["Demand"];

        if (buildingType == "City")
        {

            // Gets the planet's population
            int planetPopulationCount = planetManager.GetPopulationDemandOrCount(planetNumber, "Count");

            // Gets how much a city adds to the population
            int cityPopulation = JSONManager.gameData.BuildingStats.UniversalBuildingConstants.CityPopulationCountConstant;

                
            // Change the planet's population count
            // Change the universal population
            if (placing && canAfford) // If the city is getting placed and can be afforded
            {
                JSONManager.gameData.TotalResourceStats.TotalCounts.UniversalPopulationCount += cityPopulation;
                planetPopulationCount += cityPopulation;
            }
            else if (!placing) // If the city is getting destroyed
            {
                JSONManager.gameData.TotalResourceStats.TotalCounts.UniversalPopulationCount -= cityPopulation;
                planetPopulationCount -= cityPopulation;
            }

            // Set the planet's new population count
            planetManager.SetPopulationDemandOrCount(planetNumber, "Count", planetPopulationCount);
        }

        // If it's on (or can be on) a planet
        if (buildingType == "OilRig" || buildingType == "MetalMine" || buildingType == "CrystalsMine" || buildingType == "UraniumMine")
        {
               
            // Get the planet's population demand
            int planetPopulationDemand = planetManager.GetPopulationDemandOrCount(planetNumber, "Demand");


            // Change the planet's population demand
            if (placing && canAfford) // If the building is getting placed and can be afforded
            {
                planetPopulationDemand += demandOfBuilding;

                // Change the planet's rate at which it produces the resource
                planetManager.ChangePlanetResourceRates(planetNumber, buildingType, placing);
            }
            else if (!placing) // If the building is getting destroyed
            {
                planetPopulationDemand -= demandOfBuilding;

                // Change the planet's rate at which it produces the resource
                planetManager.ChangePlanetResourceRates(planetNumber, buildingType, placing);
            }

            // Store the planet's new population demand
            planetManager.SetPopulationDemandOrCount(planetNumber, "Demand", planetPopulationDemand);
        }



        if (placing && canAfford)
        {
            // Increase and store the universal population demand
            JSONManager.gameData.TotalResourceStats.TotalCounts.UniversalPopulationDemand += demandOfBuilding;

            // Take away from the player's resources
            JSONManager.gameData.TotalResourceStats.TotalCounts.OilCount -= oilCostToBuy;
            JSONManager.gameData.TotalResourceStats.TotalCounts.IronCount -= ironCostToBuy;
            JSONManager.gameData.TotalResourceStats.TotalCounts.TitaniumCount -= titaniumCostToBuy;
            JSONManager.gameData.TotalResourceStats.TotalCounts.UraniumCount -= uraniumCostToBuy;
            JSONManager.gameData.TotalResourceStats.TotalCounts.CrystalsCount -= crystalsCostToBuy;



            // Play the building placement sound if the sound is enabled
            if (JSONManager.gameData.GameStats.DoBuildingSounds)
            {
                if (placementSound != null)
                {
                    // Play the building sound
                    placementSound.Play();
                }
                else
                {
                    Debug.LogError("Can't play building placement sound. Placement sound not assigned to BuildingManager.");
                }
            }

            GameObject newBuilding;

            if (buildingType == "MachineGun" || buildingType == "SuperMachineGun" || buildingType == "SniperTurret" || buildingType == "MissileLauncher") // If it's a turret
            {
                // Place the turret
                newBuilding = PlaceBuildingGameObject(buildingType, building.transform.position.x, building.transform.position.y, building.transform.position.z, 0, planetNumber);
            }
            else
            {
                // Place the building
                newBuilding = PlaceBuildingGameObject(buildingType, building.transform.position.x, building.transform.position.y, building.transform.position.z, transform.rotation.eulerAngles.z, planetNumber);
            }


            // Create the building data
            IndividualBuildingPositionData buildingData = new()
            {
                BuildingType = buildingType, 

                // Get the position of the building
                PositionX = newBuilding.transform.position.x,  
                PositionY = newBuilding.transform.position.y,
                PositionZ = newBuilding.transform.position.z,

                // Get the rotation of the building
                Rotation = newBuilding.transform.rotation.eulerAngles.z, 

                // Get the planet number
                PlanetNumber = planetNumber,
            };

            // Add the building data to the buildings list
            JSONManager.gameData.BuildingStats.BuildingData.Add(buildingData);
        }
        else if (!placing)
        {
            // Decrease and store the universal population demand
            JSONManager.gameData.TotalResourceStats.TotalCounts.UniversalPopulationDemand -= demandOfBuilding;

            // The building item to remove from the list
            IndividualBuildingPositionData itemToRemove = null;

            // Iterates through each building's data
            foreach (IndividualBuildingPositionData data in JSONManager.gameData.BuildingStats.BuildingData)
            {
                // Locate the building's data (compares the positions to find the correct building)
                if (building.transform.position.x == data.PositionX)
                {
                    // Removes the building from the building data list
                    itemToRemove = data;
                }
            }

            // Remove the item
            JSONManager.gameData.BuildingStats.BuildingData.Remove(itemToRemove);

            // Destroy the building
            Destroy(building);
        }

        // Calculates the new resource rates after placing or destroying a building
        ResourceManager resourceManager = FindAnyObjectByType<ResourceManager>();
        resourceManager.CalculateRates();
        
    }


    public GameObject PlaceBuildingGameObject(string buildingType, float positionX, float positionY, float positionZ, float rotation, int planetNumber)
    {
        GameObject buildingToPlace = null;

        // Gets the building GameObject based on the string buildingType
        switch (buildingType)
        {
            case "City":
                buildingToPlace = city;
                break;
            case "OilRig":
                buildingToPlace = oilRig;
                break;
            case "MetalMine":
                buildingToPlace = metalMine;
                break;
            case "CrystalsMine":
                buildingToPlace = crystalsMine;
                break;
            case "UraniumMine":
                buildingToPlace = uraniumMine;
                break;
            case "MachineGun":
                buildingToPlace = machineGun;
                break;
            case "SuperMachineGun":
                buildingToPlace = superMachineGun;
                break;
            case "SniperTurret":
                buildingToPlace = sniperTurret;
                break;
            case "MissileLauncher":
                buildingToPlace = missileLauncher;
                break;
        }

        Vector3 vector3Position = new(positionX, positionY, positionZ);
        Quaternion quaternionRotation = Quaternion.Euler(0f, 0f, rotation);
        
        // Place the building
        GameObject newBuilding = Instantiate(buildingToPlace, vector3Position, quaternionRotation);
        newBuilding.SetActive(true);
        SceneManager.MoveGameObjectToScene(newBuilding, SceneManager.GetSceneByName("GameScene"));

        if (buildingType == "MachineGun" || buildingType == "SuperMachineGun" || buildingType == "SniperTurret" || buildingType == "MissileLauncher") // If it's a turret
        {
            // Add the turret script
            newBuilding.AddComponent<TurretScript>();

            // Get the turret script
            TurretScript turretScript = newBuilding.GetComponent<TurretScript>();

            // Initialise
            turretScript.Initialise(buildingType);
        }
        else 
        {
            // Add the building script
            newBuilding.AddComponent<BuildingScript>();

            // Get the building script
            BuildingScript buildingScript = newBuilding.GetComponent<BuildingScript>();

            // Initialise it with the current planet and building type
            buildingScript.Initialise(planetNumber, buildingType);
        }

        return newBuilding;
    }















    public Dictionary<string, float> GetBuildingCostAndDemand(string buildingType)
    {
        Dictionary<string, float> costsAndDemand = new(); // Resource name, resource count

        // Source (for using reflection): Chat GPT
        // Access BuildingStats from GameData
        var buildingStats = typeof(GameData).GetProperty("BuildingStats").GetValue(JSONManager.gameData);

        // Access BuildingPrices within BuildingStats
        var buildingPrices = buildingStats.GetType().GetProperty("BuildingPrices").GetValue(buildingStats);
        var specificBuilding = buildingPrices.GetType().GetProperty(buildingType).GetValue(buildingPrices);

        // Retrieve resource costs using reflection
        float oilCostToBuy = (float)specificBuilding.GetType().GetProperty("Oil").GetValue(specificBuilding);
        float ironCostToBuy = (float)specificBuilding.GetType().GetProperty("Iron").GetValue(specificBuilding);
        float titaniumCostToBuy = (float)specificBuilding.GetType().GetProperty("Titanium").GetValue(specificBuilding);
        float uraniumCostToBuy = (float)specificBuilding.GetType().GetProperty("Uranium").GetValue(specificBuilding);
        float crystalsCostToBuy = (float)specificBuilding.GetType().GetProperty("Crystals").GetValue(specificBuilding);
        float populationDemand = (int)specificBuilding.GetType().GetProperty("Population").GetValue(specificBuilding);

        costsAndDemand.Add("Oil", oilCostToBuy);
        costsAndDemand.Add("Iron", ironCostToBuy);
        costsAndDemand.Add("Titanium", titaniumCostToBuy);
        costsAndDemand.Add("Uranium", uraniumCostToBuy);
        costsAndDemand.Add("Crystals", crystalsCostToBuy);
        costsAndDemand.Add("Demand", populationDemand);

        return costsAndDemand;
    }















    public bool CheckAffordabilityAndDemand(int planetNumber, string buildingType)
    {
        // Get the player's resources
        float playerTotalOil = JSONManager.gameData.TotalResourceStats.TotalCounts.OilCount;
        float playerTotalIron = JSONManager.gameData.TotalResourceStats.TotalCounts.IronCount;
        float playerTotalTitanium = JSONManager.gameData.TotalResourceStats.TotalCounts.TitaniumCount;
        float playerTotalUranium = JSONManager.gameData.TotalResourceStats.TotalCounts.UraniumCount;
        float playerTotalCrystals = JSONManager.gameData.TotalResourceStats.TotalCounts.CrystalsCount;


        // Determines whether the player is able to place the building based on their resources
        bool canBuild = false;

        // Gets the costs and the population demand of the building
        Dictionary<string, float> costsAndDemand = GetBuildingCostAndDemand(buildingType);

        if (buildingType == "City")
        {
            // Retrieve the cost of building a city
            float cityOilCost = JSONManager.gameData.BuildingStats.BuildingPrices.City.Oil;
            if (playerTotalOil >= cityOilCost)
            {
                canBuild = true;
            }

        }
        else
        {
            float oilCostToBuy = costsAndDemand["Oil"];
            float ironCostToBuy = costsAndDemand["Iron"];
            float titaniumCostToBuy = costsAndDemand["Titanium"];
            float uraniumCostToBuy = costsAndDemand["Uranium"];
            float crystalsCostToBuy = costsAndDemand["Crystals"];
            int demandOfBuilding = (int)costsAndDemand["Demand"];


            // If the player can afford it
            if (playerTotalOil >= oilCostToBuy && playerTotalIron >= ironCostToBuy && playerTotalTitanium >= titaniumCostToBuy && playerTotalUranium >= uraniumCostToBuy && playerTotalCrystals >= crystalsCostToBuy)
            {
                // If it can be placed on a planet
                if (buildingType == "OilRig" || buildingType == "MetalMine" || buildingType == "CrystalsMine" || buildingType == "UraniumMine")
                {
                    // Get the planet's population demand and population count
                    float planetPopulationDemand = planetManager.GetPopulationDemandOrCount(planetNumber, "Demand");
                    float planetPopulationCount = planetManager.GetPopulationDemandOrCount(planetNumber, "Count");


                    // If there's enough planet population to accomodate for the building
                    if (planetPopulationCount >= planetPopulationDemand + demandOfBuilding)
                    {
                        canBuild = true;
                    }
                    else
                    {
                        // Load the "not enough planet population" notice
                        notEnoughPlanetPopulationNotice.SetActive(true);
                        Invoke(nameof(HideNotEnoughPlanetPopulationNotice), 2);
                    }
                }
                else // If it's a turret
                {
                    // Get the universal population demand and population count
                    float universalPopulationDemand = JSONManager.gameData.TotalResourceStats.TotalCounts.UniversalPopulationDemand;
                    float universalPopulationCount = JSONManager.gameData.TotalResourceStats.TotalCounts.UniversalPopulationCount;


                    // If there's enough universal population to accomodate for the turret
                    if (universalPopulationCount >= universalPopulationDemand + demandOfBuilding)
                    {
                        canBuild = true;
                    }

                    else
                    {
                        // Load the "not enough universal population" notice
                        notEnoughUniversalPopulationNotice.SetActive(true);
                        Invoke(nameof(HideNotEnoughUniversalPopulationNotice), 2);
                    }

                }
            }

            else // If the player can't afford it
            {
                // Load the "not enough resources" notice
                notEnoughResourcesNotice.SetActive(true);
                Invoke(nameof(HideNotEnoughResourcesNotice), 2);
            }
        }

        // Return whether the player can build or not
        return canBuild;
    }


    private void HideNotEnoughPlanetPopulationNotice()
    {
        notEnoughPlanetPopulationNotice.SetActive(false);
    }

    private void HideNotEnoughUniversalPopulationNotice()
    {
        notEnoughUniversalPopulationNotice.SetActive(false);
    }

    private void HideNotEnoughResourcesNotice()
    {
        notEnoughResourcesNotice.SetActive(false);
    }
}