using System.Collections.Generic;
using Newtonsoft.Json;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class JSONManager : MonoBehaviour
{
    public static GameData gameData;
    private static string targetFilePath;

    public void LoadGameData()
    {
        // Contains default game data
        string defaultFilePath = Path.Combine(Application.streamingAssetsPath, "DefaultGameData.json");

        // Contains the modified game data
        targetFilePath = Path.Combine(Application.streamingAssetsPath, "GameData.json");


        // Check if the file exists before attempting to write to it
        // Check if the target file exists, if not, copy the default file
        if (!File.Exists(targetFilePath))
        {
            File.Copy(defaultFilePath, targetFilePath);
        }

        string jsonContent = File.ReadAllText(targetFilePath);
        gameData = JsonConvert.DeserializeObject<GameData>(jsonContent);

        // Load the game scene and wait until it's loaded (Source: Chat GPT)
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene("GameScene", LoadSceneMode.Additive);
    }


    // Source: Chat GPT
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Ensure the correct scene is loaded
        if (scene.name == "GameScene")
        {
            // Now it's safe to find BuildingManager
            BuildingManager buildingManager = FindAnyObjectByType<BuildingManager>();

            // Iterates through all the building data and places the buildings
            foreach (IndividualBuildingPositionData data in gameData.BuildingStats.BuildingData)
            {
                if (buildingManager != null)
                {
                    // Places the building if the BuildingManager is not null
                    buildingManager.PlaceBuildingGameObject(data.BuildingType, data.PositionX, data.PositionY, data.PositionZ, data.Rotation, data.PlanetNumber);

                }
                else
                {
                    Debug.LogError("BuildingManager is null. Cannot place building game object.");
                }
            }

            // Unsubscribe from the event after use
            SceneManager.sceneLoaded -= OnSceneLoaded;

            // Unload the menu scene now that game scene is loaded
            SceneManager.UnloadSceneAsync("MenuScene");
        }
    }



    public static void SaveGameData()
    {
        // Resets the number of asteroids and aliens to 0
        gameData.AlienStats.Count = 0;
        gameData.AsteroidStats.Count = 0;

        // Serialize gameData object to JSON string
        string json = JsonConvert.SerializeObject(gameData, Formatting.Indented);

        // Write JSON string to file
        File.WriteAllText(targetFilePath, json);

        // Un-freeze time
        Time.timeScale = 1f;
    }

    public static void DeleteGameData()
    {
        targetFilePath = Path.Combine(Application.streamingAssetsPath, "GameData.json");

        // Check if the file exists before attempting to delete it
        if (File.Exists(targetFilePath))
        {
            File.Delete(targetFilePath);
        }
    }
}

// Structure

public class GameData
{
    public GameStats GameStats { get; set; }
    public BuildingStats BuildingStats { get; set; }
    public PlanetStats PlanetStats { get; set; }
    public PlayerInfo PlayerInfo { get; set; }
    public XpLevelStats XpLevelStats { get; set; }
    public AlienStats AlienStats { get; set; }
    public AsteroidStats AsteroidStats { get; set; }
    public UpgradesStats UpgradesStats { get; set; }
    public TotalResourceStats TotalResourceStats { get; set; }
}

public class GameStats
{
    public bool HasGameStarted { get; set; }
    public string PlayerName { get; set; }
    public float BorderRadius { get; set; }
    public bool RunInBackground { get; set; }
    public bool DoAlienSpawning { get; set; }
    public bool DoAlienDamage {  get; set; }
    public bool DoAsteroidSpawning { get; set; }
    public bool DoAsteroidDamage { get; set; }
    public bool DoTurretDamage { get; set; }
    public bool DoPlanetSounds { get; set; }
    public bool DoAlienSounds { get; set; }
    public bool DoWeaponSounds { get; set; }
    public bool DoBuildingSounds { get; set; }
    public bool DoAsteroidSounds { get; set; }
}

public class BuildingStats
{
    public UniversalBuildingConstants UniversalBuildingConstants { get; set; }
    public BuildingPrices BuildingPrices { get; set; }
    public TurretStats TurretStats { get; set; }
    public List<IndividualBuildingPositionData> BuildingData { get; set; }
}

public class UniversalBuildingConstants
{
    public int CityPopulationCountConstant { get; set; }
    public int CityPopulationDemandConstant { get; set; }
    public int OilRigPopulationDemandConstant { get; set; }
    public int MetalMinePopulationDemandConstant { get; set; }
    public int CrystalsMinePopulationDemandConstant { get; set; }
    public int UraniumMinePopulationDemandConstant { get; set; }
    public int MachineGunPopulationDemandConstant { get; set; }
    public int SuperMachineGunPopulationDemandConstant { get; set; }
    public int MissileLauncherPopulationDemandConstant { get; set; }
    public int SniperTurretPopulationDemandConstant { get; set; }
    public float MaxBuildingHealthConstant { get; set; }
    public float BuildingHealthRegenRateConstant { get; set; }
    public float DisplayBuildMenuFromDistanceInRadiiConstant { get; set; }
}

public class BuildingPrices
{
    public Prices City { get; set; }
    public Prices OilRig { get; set; }
    public Prices MetalMine { get; set; }
    public Prices CrystalsMine { get; set; }
    public Prices UraniumMine { get; set; }
    public Prices MachineGun { get; set; }
    public Prices SuperMachineGun { get; set; }
    public Prices SniperTurret { get; set; }
    public Prices MissileLauncher { get; set; }
}

public class Prices
{
    public int Population { get; set; }
    public float Oil { get; set; }
    public float Iron { get; set; }
    public float Titanium { get; set; }
    public float Crystals { get; set; }
    public float Uranium { get; set; }
}


public class TurretStats
{
    public float TurretDamageMultiplier { get; set; }
    public float TurretReloadRateMultiplier { get; set; }
    public TurretProperties MachineGun { get; set; }
    public TurretProperties SuperMachineGun { get; set; }
    public TurretProperties MissileLauncher { get; set; }
    public TurretProperties SniperTurret { get; set; }
}

public class TurretProperties
{
    public float Range { get; set; }
    public float Speed { get; set; }
    public float ReloadRate { get; set; }
    public float DamagePerHit { get; set; }
}

public class PlanetStats
{
    public int GravitationalAccelerationConstant { get; set; }
    public Planet Planet1Stats { get; set; }
    public Planet Planet2Stats { get; set; }
    public Planet Planet3Stats { get; set; }
    public Planet Planet4Stats { get; set; }
    public Planet Planet5Stats { get; set; }
    public Planet Planet6Stats { get; set; }
    public Planet Planet7Stats { get; set; }
    public Planet Planet8Stats { get; set; }
}

public class Planet
{
    public PlanetNamePositionSize PlanetNamePositionSize { get; set; }
    public PlanetPopulationStats PlanetPopulationStats { get; set; }
    public PlanetBuildingCounts PlanetBuildingCounts { get; set; }
    public PlanetResourceRates PlanetResourceRates { get; set; }
}

public class PlanetNamePositionSize
{
    public string GameName { get; set; }
    public float XPositionOfCentre { get; set; }
    public float YPositionOfCentre { get; set; }
    public float Radius { get; set; }
    public float DisplayRadius { get; set; }
    public float GravitationalRadius { get; set; }
    public float CloudVelocity { get; set; }
}

public class PlanetPopulationStats
{
    public int PopulationCount { get; set; }
    public int PopulationDemand { get; set; }
}

public class PlanetBuildingCounts
{
    public int CityCount { get; set; }
    public int OilRigCount { get; set; }
    public int MetalMineCount { get; set; }
    public int CrystalsMineCount { get; set; }
    public int UraniumMineCount { get; set; }
}

public class PlanetResourceRates
{
    public float NetOilPerSecond { get; set; }
    public float OilPerSecond { get; set; }
    public float IronPerSecond { get; set; }
    public float TitaniumPerSecond { get; set; }
    public float CrystalsPerSecond { get; set; }
    public float UraniumPerSecond { get; set; }
}

public class PlayerInfo
{
    public PlayerConstants PlayerConstants { get; set; }
    public PlayerStats PlayerStats { get; set; }
}

public class PlayerConstants
{
    public float AccelerationRate { get; set; }
    public float DecelerationRate { get; set; }
    public float DecelerationThreshold { get; set; }
    public float DecelerationDamage { get; set; }
    public float ShiftSpeedMultiplier { get; set; }
}

public class PlayerStats
{
    public PlayerPosition PlayerPosition { get; set; }
    public PlayerHealth PlayerHealth { get; set; }
    public PlayerWeapons PlayerWeapons { get; set; }
}

public class PlayerPosition
{
    public float XPosition { get; set; }
    public float YPosition { get; set; }
    public float ZPosition { get; set; }
    public int Rotation { get; set; }
    public string CurrentPlanet { get; set; }
    public int CurrentPlanetNumber { get; set; }
    public bool OnGround { get; set; }
    public bool OnPlanet { get; set; }
    public bool OnBorder {  get; set; }
    public float Velocity { get; set; }
    public float PreviousFrameVelocity { get; set; }
    public float MaxVelocity { get; set; }
    public float CurrentTime { get; set; }
    public float PreviousTime { get; set; }
}

public class PlayerHealth
{
    public float Health { get; set; }
    public float MaxHealth { get; set; }
    public float HealthRegenRate { get; set; }
}

public class PlayerWeapons
{
    public float BulletRange { get; set; }
    public float BulletReloadRate { get; set; }
    public float BulletDamage { get; set; }
    public float BulletVelocity { get; set; }
    public float MissileRange { get; set; }
    public float MissileReloadRate { get; set; }
    public float MissileDamage { get; set; }
    public float MissileInitialVelocity { get; set; }
    public float MissileInitialAcceleration { get; set; }
    public float MissileJerk { get; set; }


}

public class XpLevelStats
{
    public int CurrentLevel { get; set; }
    public XpLevel XpLevel1 { get; set; }
    public XpLevel XpLevel2 { get; set; }
    public XpLevel XpLevel3 { get; set; }
    public XpLevel XpLevel4 { get; set; }
    public XpLevel XpLevel5 { get; set; }
    public XpLevel XpLevel6 { get; set; }
    public XpLevel XpLevel7 { get; set; }
    public XpLevel XpLevel8 { get; set; }
    public XpLevel XpLevel9 { get; set; }
    public XpLevel XpLevel10 { get; set; }
}

public class XpLevel
{
    public float NetOil { get; set; }
    public float AlienSpawnRate { get; set; }
    public int MaxAliens { get; set; }
    public float AlienHP { get; set; }
    public float AlienDamage { get; set; }
    public float AsteroidSpawnVelocity { get; set; }
    public float AsteroidHP { get; set; }
}

public class AlienStats
{
    public PathFindingSettings PathFindingSettings { get; set; }
    public int Count { get; set; }
    public int MaxCount { get; set; }
    public float SpawnRate { get; set; }
    public float MaxHealth { get; set; }
    public float BulletDamage { get; set; }
    public float BulletSpeed { get; set; }
    public float BulletReloadRate { get; set; }
    public float BulletRange { get; set; }
    public float MinSpawnRadius { get; set; }
    public float MaxSpawnRadius { get; set; }
    public float HostileRadius { get; set; }
    public float AttackingRange { get; set; }
    public float Velocity {  get; set; }
    public float Acceleration { get; set; }
}

public class PathFindingSettings
{
    public bool DisplayNodeGizmos { get; set; }
    public float NodeDensity { get; set; }
    public float XSize { get; set; }
    public float YSize { get; set; }
    public float NodeEnabledCheckInterval { get; set; }
    public float PathFindingUpdateInterval { get; set; }
}

public class AsteroidStats
{
    public float MinSpawnRadius { get; set; }
    public float MaxSpawnRadius { get; set; }
    public int Count { get; set; }
    public int MaxCount { get; set; }
    public float SpawnRate { get; set; }
    public float MinSpawnVelocity { get; set; }
    public float MaxSpawnVelocity { get; set; }
    public float MinSpawnAngularVelocity { get; set; }
    public float MaxSpawnAngularVelocity { get; set; }
    public float MaxHealth { get; set; }
    public float BuildingDamage { get; set; }
}

public class UpgradesStats
{
    public Upgrade Health { get; set; }
    public Upgrade HealthRegenRate { get; set; }
    public Upgrade BulletReloadRate { get; set; }
    public Upgrade BulletDamage { get; set; }
    public Upgrade BulletRange { get; set; }
    public Upgrade MissileDamage { get; set; }
    public Upgrade MaxVelocity { get; set; }
    public Upgrade ResourceMultiplier { get; set; }
    public Upgrade TurretReloadRateMultiplier { get; set; }
    public Upgrade TurretDamageMultiplier { get; set; }
}

public class Upgrade
{
    public int Level { get; set; }
    public Dictionary<string, float> Values { get; set; }
    public Dictionary<string, float> UpgCosts { get; set; }
}

public class TotalResourceStats
{
    public TotalCounts TotalCounts { get; set; }
    public TotalRates TotalRates { get; set; }
    public BuildingGenRateConstants BuildingGenRateConstants { get; set; }
}

public class TotalCounts
{
    public float NetOilCount { get; set; }
    public float OilCount { get; set; }
    public float IronCount { get; set; }
    public float TitaniumCount { get; set; }
    public float CrystalsCount { get; set; }
    public float UraniumCount { get; set; }
    public int UniversalPopulationCount { get; set; }
    public int UniversalPopulationDemand { get; set; }
}

public class TotalRates
{
    public float NetOilPerSecond { get; set; }
    public float OilPerSecond { get; set; }
    public float IronPerSecond { get; set; }
    public float TitaniumPerSecond { get; set; }
    public float CrystalsPerSecond { get; set; }
    public float UraniumPerSecond { get; set; }
    public float ResourceMultiplier { get; set; }
}

public class BuildingGenRateConstants
{
    public float NetOilRate { get; set; }
    public float OilRate { get; set; }
    public float IronRate { get; set; }
    public float TitaniumRate { get; set; }
    public float CrystalsRate { get; set; }
    public float UraniumRate { get; set; }
}

public class IndividualBuildingPositionData
{
    public string BuildingType { get; set; }
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float PositionZ { get; set; }
    public float Rotation { get; set; }
    public int PlanetNumber { get; set; }
}