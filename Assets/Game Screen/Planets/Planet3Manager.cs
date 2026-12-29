using UnityEngine;
public class Planet3Manager : MonoBehaviour
{
    // Planet surface (Collider2D)
    public CircleCollider2D planetSurface;

    // PlanetManager
    public PlanetManager planetManager;

    public AudioSource audioSource;

    private void Start()
    {   
        // Loads the sound at the start to avoid lag when accessing it mid-game
        audioSource.Play();
        audioSource.Pause();
    }

    // Clouds
    public GameObject clouds;
    Quaternion cloudRotation = Quaternion.Euler(0, 0, 0);

    // Update is called once per frame
    void Update()
    {
        // Make clouds go round the sky
        planetManager.RotateClouds(ref cloudRotation, clouds, JSONManager.gameData.PlanetStats.Planet3Stats.PlanetNamePositionSize.CloudVelocity);
    }

    // Called when an object is within the gravitational radius
    void OnTriggerStay2D(Collider2D collision)
    {
        // Accelerates the object towards the planet
        planetManager.AccelerateToPlanet(collision, planetSurface, JSONManager.gameData.PlanetStats.Planet3Stats.PlanetNamePositionSize.Radius);

        if (collision.CompareTag("player"))
        {
            // Loads the planet's information
            planetManager.LoadPlanetInformationDisplayer(
            3,
            JSONManager.gameData.PlanetStats.Planet3Stats.PlanetNamePositionSize.GameName,
            JSONManager.gameData.PlanetStats.Planet3Stats.PlanetNamePositionSize.DisplayRadius,
            JSONManager.gameData.PlanetStats.Planet3Stats.PlanetPopulationStats.PopulationCount,
            JSONManager.gameData.PlanetStats.Planet3Stats.PlanetPopulationStats.PopulationDemand
            );
        }
    }

    // Called when the player enters the planet
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("player") && JSONManager.gameData.GameStats.DoPlanetSounds)
        {
            // Play the planet's sound
            audioSource.Play();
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
