using NUnit.Framework.Constraints;
using UnityEngine;

public class Planet1Manager : MonoBehaviour
{
    // Planet surface (Collider2D)
    public CircleCollider2D planetSurface;

    // PlanetManager
    public PlanetManager planetManager;

    // Planet ambient sound
    public AudioSource audioSource;

    // Clouds
    public GameObject clouds;
    Quaternion cloudRotation = Quaternion.Euler(0, 0, 0);

    private void Start()
    {
        // Loads the sound at the start to avoid lag when accessing it mid-game
        audioSource.Play();
        audioSource.Pause();
    }

    // Update is called once per frame
    void Update()
    {
        // Make clouds go round the sky
        planetManager.RotateClouds(ref cloudRotation, clouds, JSONManager.gameData.PlanetStats.Planet1Stats.PlanetNamePositionSize.CloudVelocity);
    }

    // Called when an object is within the gravitational radius
    void OnTriggerStay2D(Collider2D collision)
    {
        // Accelerates the object towards the planet
        planetManager.AccelerateToPlanet(collision, planetSurface, JSONManager.gameData.PlanetStats.Planet1Stats.PlanetNamePositionSize.Radius);

        if (collision.CompareTag("player"))
        {
            // Loads the planet's information
            planetManager.LoadPlanetInformationDisplayer(
            1,
            JSONManager.gameData.PlanetStats.Planet1Stats.PlanetNamePositionSize.GameName,
            JSONManager.gameData.PlanetStats.Planet1Stats.PlanetNamePositionSize.DisplayRadius,
            JSONManager.gameData.PlanetStats.Planet1Stats.PlanetPopulationStats.PopulationCount,
            JSONManager.gameData.PlanetStats.Planet1Stats.PlanetPopulationStats.PopulationDemand
            );
        }
    }

    // Called when the player enters the planet
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("player") && JSONManager.gameData.GameStats.DoPlanetSounds)
        {
            if (audioSource != null)
            {
                // Play the planet's sound
                audioSource.Play();
            }
            else
            {
                Debug.LogError("AudioSource is null. Cannot play the planet sound.");
            }
        }
    }

    // Called when the player leaves the planet
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("player"))
        {
            planetManager.ClosePlanetInformationDisplayer();
            audioSource.Pause();
        }

    }
}
