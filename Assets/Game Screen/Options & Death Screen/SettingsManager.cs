using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    // Settings

    // Alien spawning
    public TMP_Text alienSpawningText;
    public Button alienSpawningEnable;
    public Button alienSpawningDisable;

    // Alien damage
    public TMP_Text alienDamageText;
    public Button alienDamageEnable;
    public Button alienDamageDisable;

    // Asteroid spawning
    public TMP_Text asteroidSpawningText;
    public Button asteroidSpawningEnable;
    public Button asteroidSpawningDisable;

    // Asteroid damage
    public TMP_Text asteroidDamageText;
    public Button asteroidDamageEnable;
    public Button asteroidDamageDisable;

    // Turret damage
    public TMP_Text turretDamageText;
    public Button turretDamageEnable;
    public Button turretDamageDisable;

    // Planet sounds
    public TMP_Text planetSoundsText;
    public Button planetSoundsEnable;
    public Button planetSoundsDisable;

    // Alien sounds
    public TMP_Text alienSoundsText;
    public Button alienSoundsEnable;
    public Button alienSoundsDisable;

    // Weapon sounds
    public TMP_Text weaponSoundsText;
    public Button weaponSoundsEnable;
    public Button weaponSoundsDisable;

    // Building sounds
    public TMP_Text buildingSoundsText;
    public Button buildingSoundsEnable;
    public Button buildingSoundsDisable;

    // Asteroid sounds  
    public TMP_Text asteroidSoundsText;
    public Button asteroidSoundsEnable;
    public Button asteroidSoundsDisable;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Alien spawning
        alienSpawningEnable.onClick.AddListener(() => OnEnableOrDisablePressed(alienSpawningText, alienSpawningEnable, alienSpawningDisable, "Alien spawning", "DoAlienSpawning", "enabled"));
        alienSpawningDisable.onClick.AddListener(() => OnEnableOrDisablePressed(alienSpawningText, alienSpawningEnable, alienSpawningDisable, "Alien spawning", "DoAlienSpawning", "disabled"));

        // Alien damage
        alienDamageEnable.onClick.AddListener(() => OnEnableOrDisablePressed(alienDamageText, alienDamageEnable, alienDamageDisable, "Alien damage", "DoAlienDamage", "enabled"));
        alienDamageDisable.onClick.AddListener(() => OnEnableOrDisablePressed(alienDamageText, alienDamageEnable, alienDamageDisable, "Alien damage", "DoAlienDamage", "disabled"));

        // Asteroid spawning
        asteroidSpawningEnable.onClick.AddListener(() => OnEnableOrDisablePressed(asteroidSpawningText, asteroidSpawningEnable, asteroidSpawningDisable, "Asteroid spawning", "DoAsteroidSpawning", "enabled"));
        asteroidSpawningDisable.onClick.AddListener(() => OnEnableOrDisablePressed(asteroidSpawningText, asteroidSpawningEnable, asteroidSpawningDisable, "Asteroid spawning", "DoAsteroidSpawning", "disabled"));

        // Asteroid damage
        asteroidDamageEnable.onClick.AddListener(() => OnEnableOrDisablePressed(asteroidDamageText, asteroidDamageEnable, asteroidDamageDisable, "Asteroid damage", "DoAsteroidDamage", "enabled"));
        asteroidDamageDisable.onClick.AddListener(() => OnEnableOrDisablePressed(asteroidDamageText, asteroidDamageEnable, asteroidDamageDisable, "Asteroid damage", "DoAsteroidDamage", "disabled"));

        // Turret damage
        turretDamageEnable.onClick.AddListener(() => OnEnableOrDisablePressed(turretDamageText, turretDamageEnable, turretDamageDisable, "Turret damage", "DoTurretDamage", "enabled"));
        turretDamageDisable.onClick.AddListener(() => OnEnableOrDisablePressed(turretDamageText, turretDamageEnable, turretDamageDisable, "Turret damage", "DoTurretDamage", "disabled"));

        // Planet sounds
        planetSoundsEnable.onClick.AddListener(() => OnEnableOrDisablePressed(planetSoundsText, planetSoundsEnable, planetSoundsDisable, "Planet sounds", "DoPlanetSounds", "enabled"));
        planetSoundsDisable.onClick.AddListener(() => OnEnableOrDisablePressed(planetSoundsText, planetSoundsEnable, planetSoundsDisable, "Planet sounds", "DoPlanetSounds", "disabled"));

        // Alien sounds
        alienSoundsEnable.onClick.AddListener(() => OnEnableOrDisablePressed(alienSoundsText, alienSoundsEnable, alienSoundsDisable, "Alien sounds", "DoAlienSounds", "enabled"));
        alienSoundsDisable.onClick.AddListener(() => OnEnableOrDisablePressed(alienSoundsText, alienSoundsEnable, alienSoundsDisable, "Alien sounds", "DoAlienSounds", "disabled"));

        // Weapon sounds
        weaponSoundsEnable.onClick.AddListener(() => OnEnableOrDisablePressed(weaponSoundsText, weaponSoundsEnable, weaponSoundsDisable, "Weapon sounds", "DoWeaponSounds", "enabled"));
        weaponSoundsDisable.onClick.AddListener(() => OnEnableOrDisablePressed(weaponSoundsText, weaponSoundsEnable, weaponSoundsDisable, "Weapon sounds", "DoWeaponSounds", "disabled"));

        // Building sounds
        buildingSoundsEnable.onClick.AddListener(() => OnEnableOrDisablePressed(buildingSoundsText, buildingSoundsEnable, buildingSoundsDisable, "Building sounds", "DoBuildingSounds", "enabled"));
        buildingSoundsDisable.onClick.AddListener(() => OnEnableOrDisablePressed(buildingSoundsText, buildingSoundsEnable, buildingSoundsDisable, "Building sounds", "DoBuildingSounds", "disabled"));

        // Asteroid sounds
        asteroidSoundsEnable.onClick.AddListener(() => OnEnableOrDisablePressed(asteroidSoundsText, asteroidSoundsEnable, asteroidSoundsDisable, "Asteroid sounds", "DoAsteroidSounds", "enabled"));
        asteroidSoundsDisable.onClick.AddListener(() => OnEnableOrDisablePressed(asteroidSoundsText, asteroidSoundsEnable, asteroidSoundsDisable, "Asteroid sounds", "DoAsteroidSounds", "disabled"));
    }


    // Handles the setting update
    private void OnEnableOrDisablePressed(TMP_Text textObject, Button enableButton, Button disableButton, string settingDisplayName, string gameStatsSettingName, string enabledOrDisabled)
    {   
        textObject.text = $"{settingDisplayName} ({enabledOrDisabled})";
        bool enabled;

        // If the setting is being enabled
        if (enabledOrDisabled == "enabled")
        {
            enabled = true;
            // Hide the enable button and show the disable button
            enableButton.gameObject.SetActive(false);
            disableButton.gameObject.SetActive(true);
        }
        // If the setting is being disabled
        else
        {
            enabled = false;

            // Hide the disable button and show the enable button
            enableButton.gameObject.SetActive(true);
            disableButton.gameObject.SetActive(false);
        }

        // Use reflection to change the setting
        // Source: Chat GPT
        PropertyInfo property = typeof(GameStats).GetProperty(gameStatsSettingName);
        property.SetValue(JSONManager.gameData.GameStats, enabled);
    }
}
