using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlanetManager : MonoBehaviour
{
    public GameObject planetInformationDisplay;
    public TMP_Text planetNameText;
    public TMP_Text planetStatsText;

    public void RotateClouds(ref Quaternion cloudRotation, GameObject clouds, float velocity)
    {
        // Make clouds go round the sky
        cloudRotation *= Quaternion.Euler(0, 0, Time.deltaTime * velocity);
        clouds.transform.rotation = cloudRotation;
    }

    public void AccelerateToPlanet(Collider2D entity, Collider2D planetSurface, float planetRadius)
    {

        if (!entity.CompareTag("bullet") && !entity.CompareTag("missile") && !entity.CompareTag("building") && !entity.CompareTag("missileLauncher") && !entity.CompareTag("sniperTurret") && !entity.CompareTag("superMachineGun") && !entity.CompareTag("machineGun"))
        {
            // Work out direction to accelerate the entity (centre of the planet)
            Vector2 directionToPlanet = (planetSurface.transform.position - entity.transform.position).normalized;

            // Apply the force
            float force = JSONManager.gameData.PlanetStats.GravitationalAccelerationConstant;

            // Only adds force if the entity has a Rigidbody2D component
            if (entity.gameObject.GetComponent<Rigidbody2D>() != null)
            {
                entity.gameObject.GetComponent<Rigidbody2D>().AddForce(directionToPlanet * force);
            }
            

            float distanceFromPlanet = Vector2.Distance(entity.transform.position, planetSurface.transform.position);

            // If the object is the player
            if (entity.CompareTag("player"))
            {

                // If the player is pretty much on the planet's surfce
                if (distanceFromPlanet <= planetRadius + 1.4)
                {
                    PlacePlayerOnPlanet(entity, planetSurface);
                }
                else
                {
                    // Set OnGround to false
                    JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.OnGround = false;
                }
            }
        }
    }


    private void PlacePlayerOnPlanet(Collider2D player, Collider2D planet)
    {
        // Only place the player on the planet if both the planet and player are not null
        if (planet != null || player != null)
        {
            // Work out direction to the centre of the planet
            Vector2 directionToPlanet = (planet.transform.position - player.transform.position).normalized;

            // Calculate the upright rotation (perpendicular to planet surface)
            float angleToUpright = Mathf.Atan2(directionToPlanet.y, directionToPlanet.x) * Mathf.Rad2Deg + 90f;
            Quaternion targetRotation = Quaternion.Euler(0, 0, angleToUpright);

            // Rotate the player so they are facing upwards when on the surface
            player.transform.rotation = targetRotation;

            // Set OnGround to true
            JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.OnGround = true;
        }
    }

    public void LoadPlanetInformationDisplayer(int planetNumber, string planetName, float displayRadius, float planetPopulation, float planetPopulationDemand)
    {
        // Open the display
        planetInformationDisplay.SetActive(true);

        // Set the text for planet name
        planetNameText.text = planetName;

        // Set the text for radius, population & population demand
        // The display radius is different to the actual radius for game purposes
        planetStatsText.text = "radius: " + displayRadius.ToString() + " km"
                        + "\n" + "population: " + planetPopulation.ToString()
                        + "\n" + "pop. demand: " + planetPopulationDemand.ToString();


        // Prevents setting a blank planet name
        if (planetName != "")
        {
            // Sets the currentPlanet variable to the name of the planet 
            JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.CurrentPlanet = planetName;
        }

        // Prevents setting a planet number that doesn't exist
        if (planetNumber > 0 && planetNumber < 9)
        {
            JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.CurrentPlanetNumber = planetNumber;
        }

        JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.OnPlanet = true;
    }

    public void ClosePlanetInformationDisplayer()
    {
        // Set current planet to ""
        JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.CurrentPlanet = "";

        JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.CurrentPlanetNumber = 0;

        // Close the display
        if (planetInformationDisplay != null)
        {
            planetInformationDisplay.SetActive(false);
        }
        
        JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.OnPlanet = false;
    }

































    // Gets either the PopulationDemand or PopulationCount for a given planet
    public int GetPopulationDemandOrCount(int planetNumber, string demandOrCount)
    {
        var gameData = JSONManager.gameData;
        if (gameData == null)
        {
            Debug.LogError("GameData is null.");
            return -1;
        }

        // Retrieve the PlanetStats property from GameData
        var planetStatsProp = gameData.GetType().GetProperty("PlanetStats");
        if (planetStatsProp == null)
        {
            Debug.LogError("PlanetStats property not found on GameData.");
            return -1;
        }

        // Get the actual PlanetStats object
        var planetStats = planetStatsProp.GetValue(gameData);
        if (planetStats == null)
        {
            Debug.LogError("PlanetStats is null.");
            return -1;
        }

        // Dynamically access the specific planet's stats using reflection
        var planetProp = planetStats.GetType().GetProperty($"Planet{planetNumber}Stats");
        if (planetProp == null)
        {
            Debug.LogError($"Planet{planetNumber}Stats property not found.");
            return -1;
        }

        var currentPlanetStats = planetProp.GetValue(planetStats);
        if (currentPlanetStats == null)
        {
            Debug.LogError($"Planet{planetNumber}Stats is null.");
            return -1;
        }

        // Access PlanetPopulationStats from current planet's stats
        var populationStatsProp = currentPlanetStats.GetType().GetProperty("PlanetPopulationStats");
        if (populationStatsProp == null)
        {
            Debug.LogError("PlanetPopulationStats property not found.");
            return -1;
        }

        var planetPopulationStats = populationStatsProp.GetValue(currentPlanetStats);
        if (planetPopulationStats == null)
        {
            Debug.LogError("PlanetPopulationStats is null.");
            return -1;
        }

        // Decide which property to retrieve based on input
        string propertyToGet = demandOrCount == "Demand" ? "PopulationDemand" : "PopulationCount";

        var propertyInfo = planetPopulationStats.GetType().GetProperty(propertyToGet);
        if (propertyInfo == null)
        {
            Debug.LogError($"Property '{propertyToGet}' not found on PlanetPopulationStats.");
            return -1;
        }

        var value = propertyInfo.GetValue(planetPopulationStats);
        if (value == null)
        {
            Debug.LogError($"{propertyToGet} value is null.");
            return -1;
        }

        return (int)value;
    }

    // Sets either the PopulationDemand or PopulationCount for a given planet
    public void SetPopulationDemandOrCount(int planetNumber, string demandOrCount, int value)
    {
        var gameData = JSONManager.gameData;
        if (gameData == null)
        {
            Debug.LogError("GameData is null.");
            return;
        }

        var planetStatsProp = gameData.GetType().GetProperty("PlanetStats");
        if (planetStatsProp == null)
        {
            Debug.LogError("PlanetStats property not found.");
            return;
        }

        var planetStats = planetStatsProp.GetValue(gameData);
        if (planetStats == null)
        {
            Debug.LogError("PlanetStats is null.");
            return;
        }

        var planetProp = planetStats.GetType().GetProperty($"Planet{planetNumber}Stats");
        if (planetProp == null)
        {
            Debug.LogError($"Planet{planetNumber}Stats property not found.");
            return;
        }

        var currentPlanetStats = planetProp.GetValue(planetStats);
        if (currentPlanetStats == null)
        {
            Debug.LogError($"Planet{planetNumber}Stats is null.");
            return;
        }

        var popStatsProp = currentPlanetStats.GetType().GetProperty("PlanetPopulationStats");
        if (popStatsProp == null)
        {
            Debug.LogError("PlanetPopulationStats property not found.");
            return;
        }

        var planetPopulationStats = popStatsProp.GetValue(currentPlanetStats);
        if (planetPopulationStats == null)
        {
            Debug.LogError("PlanetPopulationStats is null.");
            return;
        }

        // Determine which property to set
        string propertyToSet = demandOrCount == "Demand" ? "PopulationDemand" : "PopulationCount";

        var propertyInfo = planetPopulationStats.GetType().GetProperty(propertyToSet);
        if (propertyInfo == null)
        {
            Debug.LogError($"Property '{propertyToSet}' not found on PlanetPopulationStats.");
            return;
        }

        propertyInfo.SetValue(planetPopulationStats, value);
    }

    // Gets the generation rate of a specific resource for a specific planet
    public float GetPlanetResourceRate(int planetNumber, string resourceType)
    {
        var gameData = JSONManager.gameData;
        if (gameData == null)
        {
            Debug.LogError("GameData is null.");
            return -1f;
        }

        // Access PlanetStats and current planet's data
        var planetStats = gameData.GetType().GetProperty("PlanetStats")?.GetValue(gameData);
        if (planetStats == null)
        {
            Debug.LogError("PlanetStats is null or not found.");
            return -1f;
        }

        var currentPlanetStats = planetStats.GetType().GetProperty($"Planet{planetNumber}Stats")?.GetValue(planetStats);
        if (currentPlanetStats == null)
        {
            Debug.LogError($"Planet{planetNumber}Stats is null or not found.");
            return -1f;
        }

        // Access PlanetResourceRates
        var resourceRates = currentPlanetStats.GetType().GetProperty("PlanetResourceRates")?.GetValue(currentPlanetStats);
        if (resourceRates == null)
        {
            Debug.LogError("PlanetResourceRates is null or not found.");
            return -1f;
        }

        // Access property like "GoldPerSecond", "IronPerSecond", etc.
        string resourceProperty = $"{resourceType}PerSecond";
        var resourcePropInfo = resourceRates.GetType().GetProperty(resourceProperty);
        if (resourcePropInfo == null)
        {
            Debug.LogError($"Property '{resourceProperty}' not found on PlanetResourceRates.");
            return -1f;
        }

        var value = resourcePropInfo.GetValue(resourceRates);
        if (value == null)
        {
            Debug.LogError($"{resourceProperty} value is null.");
            return -1f;
        }

        return (float)value;
    }

    // Sets the resource generation rate for a specific resource and planet
    public void SetPlanetResourceRate(int planetNumber, string resourceType, float value)
    {
        var gameData = JSONManager.gameData;
        if (gameData == null)
        {
            Debug.LogError("GameData is null.");
            return;
        }

        var planetStats = gameData.GetType().GetProperty("PlanetStats")?.GetValue(gameData);
        if (planetStats == null)
        {
            Debug.LogError("PlanetStats is null or not found.");
            return;
        }

        var currentPlanetStats = planetStats.GetType().GetProperty($"Planet{planetNumber}Stats")?.GetValue(planetStats);
        if (currentPlanetStats == null)
        {
            Debug.LogError($"Planet{planetNumber}Stats is null or not found.");
            return;
        }

        var resourceRates = currentPlanetStats.GetType().GetProperty("PlanetResourceRates")?.GetValue(currentPlanetStats);
        if (resourceRates == null)
        {
            Debug.LogError("PlanetResourceRates is null or not found.");
            return;
        }

        string resourceProperty = $"{resourceType}PerSecond";
        var resourcePropInfo = resourceRates.GetType().GetProperty(resourceProperty);
        if (resourcePropInfo == null)
        {
            Debug.LogError($"Property '{resourceProperty}' not found on PlanetResourceRates.");
            return;
        }

        resourcePropInfo.SetValue(resourceRates, value);
    }

    // Retrieves the radius of a specific planet
    public float GetRadius(int planetNumber)
    {
        var gameData = JSONManager.gameData;
        if (gameData == null)
        {
            Debug.LogError("GameData is null.");
            return -1f;
        }

        var planetStats = gameData.GetType().GetProperty("PlanetStats")?.GetValue(gameData);
        if (planetStats == null)
        {
            Debug.LogError("PlanetStats is null or not found.");
            return -1f;
        }

        var currentPlanetStats = planetStats.GetType().GetProperty($"Planet{planetNumber}Stats")?.GetValue(planetStats);
        if (currentPlanetStats == null)
        {
            Debug.LogError($"Planet{planetNumber}Stats is null or not found.");
            return -1f;
        }

        // Get radius from PlanetNamePositionSize
        var namePosSize = currentPlanetStats.GetType().GetProperty("PlanetNamePositionSize")?.GetValue(currentPlanetStats);
        if (namePosSize == null)
        {
            Debug.LogError("PlanetNamePositionSize is null or not found.");
            return -1f;
        }

        var radiusProp = namePosSize.GetType().GetProperty("Radius");
        if (radiusProp == null)
        {
            Debug.LogError("Radius property not found.");
            return -1f;
        }

        var value = radiusProp.GetValue(namePosSize);
        if (value == null)
        {
            Debug.LogError("Radius value is null.");
            return -1f;
        }

        return (float)value;
    }

    // Gets the generation rate of a resource produced by buildings
    public float GetBuildingGenRate(string resourceType)
    {
        var gameData = JSONManager.gameData;
        if (gameData == null)
        {
            Debug.LogError("GameData is null.");
            return -1f;
        }

        var totalResourceStats = gameData.GetType().GetProperty("TotalResourceStats")?.GetValue(gameData);
        if (totalResourceStats == null)
        {
            Debug.LogError("TotalResourceStats is null or not found.");
            return -1f;
        }

        // Access the constants that define building gen rates
        var buildingGenRateConstants = totalResourceStats.GetType().GetProperty("BuildingGenRateConstants")?.GetValue(totalResourceStats);
        if (buildingGenRateConstants == null)
        {
            Debug.LogError("BuildingGenRateConstants is null or not found.");
            return -1f;
        }

        // Access property like "OilRate", "IronRate", etc.
        string propertyName = $"{resourceType}Rate";
        var propertyInfo = buildingGenRateConstants.GetType().GetProperty(propertyName);
        if (propertyInfo == null)
        {
            Debug.LogError($"Property '{propertyName}' not found on BuildingGenRateConstants.");
            return -1f;
        }

        var value = propertyInfo.GetValue(buildingGenRateConstants);
        if (value == null)
        {
            Debug.LogError($"{propertyName} value is null.");
            return -1f;
        }

        return (float)value;
    }




    public void ChangePlanetResourceRates(int planetNumber, string building, bool increasing)
    {
        // Gets the radius of the planet
        // Used in resource calculations
        // Bigger radius => more resources
        float radius = GetRadius(planetNumber);

        // Stores the resources each building generates
        List<string> buildingResources = new();

        // Adds to buildingResources the resources of the inputted building
        if (building == "OilRig")
        {
            buildingResources.Add("Oil");
            buildingResources.Add("NetOil");
        }
        else if (building == "MetalMine")
        {
            buildingResources.Add("Iron");
            buildingResources.Add("Titanium");
        }
        else if (building == "CrystalsMine")
        {
            buildingResources.Add("Crystals");
        }
        else if (building == "UraniumMine")
        {
            buildingResources.Add("Uranium");
        }



        // Iterates through each resource the building produces
        foreach (string resource in buildingResources)
        {
            // Gets the current rate at which the planet is producing a resource
            float planetResourceRate = GetPlanetResourceRate(planetNumber, resource);

            // Gets the rate at which the particular resource will be generated
            float buildingResourceGenRate = GetBuildingGenRate(resource);

            // If the rate is increasing (i.e. the building is placed)
            if (increasing)
            {
                // Increase the rate (proportional to radius)
                planetResourceRate += (radius * buildingResourceGenRate);
            }
            // If the rate is decreasing (i.e. the building is destroyed)
            else
            {
                // Decrease the rate
                planetResourceRate -= (radius * buildingResourceGenRate);
            }

            // Sets the new resource rate
            SetPlanetResourceRate(planetNumber, resource, planetResourceRate);
        }
    }
}
