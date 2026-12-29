using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    // Data
    public PlayerInfo playerInfo;

    // Movement
    public Rigidbody2D playerBody;
    public SpriteRenderer exhaustFire;
    private float previousFrameVelocity;
    private float currentVelocity;

    // Audio
    public AudioSource bulletAudio;
    public AudioSource missileAudio;

    // Health
    public float health;
    private EntityManager entityManager;
    public UnityEngine.UI.Slider healthBar;

    // Weapons
    private WeaponsManager weaponsManager;
    private float bulletTimer = 0f;
    private float missileTimer = 0f;
    public GameObject bulletPrefab;
    public GameObject missilePrefab;

    // Death screen
    public GameObject deathScreen;
    public Button respawnButton;
    public Button saveAndQuitButton;

 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Allow the game to run in the background
        Application.runInBackground = JSONManager.gameData.GameStats.RunInBackground;

        // References entity manager
        entityManager = FindAnyObjectByType<EntityManager>();

        // References weapons manager
        weaponsManager = FindAnyObjectByType<WeaponsManager>();

        // Load the health
        health = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerHealth.Health;

        // Button listeners
        saveAndQuitButton.onClick.AddListener(OnSaveAndQuitPressed);
        respawnButton.onClick.AddListener(OnRespawnPressed);
    }



    // Update is called once per frame
    void Update()
    {
        // Moved to the Update() method to constantly update instead of only once at the start
        playerInfo = JSONManager.gameData.PlayerInfo;

        MovePlayer();        

        // Prevents the player from rotating when they're on a planet
        if (!playerInfo.PlayerStats.PlayerPosition.OnGround) RotatePlayer();

        // Keep the player in the border
        entityManager.KeepInBorder(gameObject);

        // Update the health bar
        entityManager.UpdateHealthBar(ref healthBar, health, playerInfo.PlayerStats.PlayerHealth.MaxHealth);



        bulletTimer += Time.deltaTime;
        missileTimer += Time.deltaTime;

        // Sets audio to null if player sounds are disabled
        if (!JSONManager.gameData.GameStats.DoWeaponSounds)
        {
            bulletAudio = null;
            missileAudio = null;
        }

        // Weapons
        if (Input.GetMouseButton(0))
        {
            weaponsManager.ManageWeaponFiring(ref bulletTimer, playerInfo.PlayerStats.PlayerWeapons.BulletReloadRate, "bullet", "player", bulletPrefab, transform.position, transform.rotation, gameObject.GetComponent<Collider2D>(), bulletAudio);
        }
        if (Input.GetMouseButton(1))
        {
            weaponsManager.ManageWeaponFiring(ref missileTimer, playerInfo.PlayerStats.PlayerWeapons.MissileReloadRate, "missile", "player", missilePrefab, transform.position, transform.rotation, gameObject.GetComponent<Collider2D>(), missileAudio);
        }

        // Regenerate health
        entityManager.RegenerateHealth(ref health, playerInfo.PlayerStats.PlayerHealth.MaxHealth, playerInfo.PlayerStats.PlayerHealth.HealthRegenRate);

        DecelerationDamage();

        // Store the player's position
        JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.XPosition = transform.position.x;
        JSONManager.gameData.PlayerInfo.PlayerStats.PlayerPosition.YPosition = transform.position.y;
    }


    public void MovePlayer()
    {
        Vector2 inputDirection;
        Vector2 targetVelocity;
        float exhaustTransparency;


        // If the spacebar is pressed to move
        if (Input.GetKey(KeyCode.Space))
        {
            // Get the direction the player is facing (forward)
            Vector3 forwardDirection = transform.up;

            // Normalize the forward direction to make max speed limited regarldess of direction
            forwardDirection.Normalize();

            // Move in the direction the player is facing
            targetVelocity = (Vector2)forwardDirection * playerInfo.PlayerStats.PlayerPosition.MaxVelocity;

        }
        else
        {
            // Get input for both x and y axes
            float horizontalInput = Input.GetAxis("Horizontal");
            float verticalInput = Input.GetAxis("Vertical");

            // Calculate the direction of the velocity
            inputDirection = new Vector2(horizontalInput, verticalInput);

            // If the speed is faster than maxSpeed (due to diagonal movement)
            if (inputDirection.magnitude > 1)
            {
                inputDirection.Normalize(); // Keeps the same movement speed in all the directions
            }

            targetVelocity = inputDirection * playerInfo.PlayerStats.PlayerPosition.MaxVelocity;
        }

        // If the player holds down shift, move them faster
        if (Input.GetKey(KeyCode.LeftShift))
        {
            targetVelocity *= playerInfo.PlayerConstants.ShiftSpeedMultiplier;
        }
        else // If shift isn't pressed
        {
            //  Target velocity goes back when shift is released
            targetVelocity = targetVelocity.normalized * playerInfo.PlayerStats.PlayerPosition.MaxVelocity;            
        }

        // if the player is moving faster than possible without pressing shift
        if (playerBody.linearVelocity.magnitude > playerInfo.PlayerStats.PlayerPosition.MaxVelocity)
        {
            // Increase the size of the fire
            Vector3 currentScale = exhaustFire.transform.localScale;

            // (1 + (input - min))/(max - min) * 1.45 for normalisation between 1 and 2.9
            currentScale.y = currentScale.x = 
                1 + ((playerBody.linearVelocity.magnitude - playerInfo.PlayerStats.PlayerPosition.MaxVelocity) / 
                ((playerInfo.PlayerStats.PlayerPosition.MaxVelocity * playerInfo.PlayerConstants.ShiftSpeedMultiplier) - playerInfo.PlayerStats.PlayerPosition.MaxVelocity))
                * 1.45f;

            exhaustFire.transform.localScale = currentScale;
        }

        // Calculates transparency with current speed and changes it
        exhaustTransparency = playerBody.linearVelocity.magnitude / playerInfo.PlayerStats.PlayerPosition.MaxVelocity + 0.1f;
        ChangeTransparency(exhaustFire, exhaustTransparency);

        // Interpolate the velocity for smooth acceleration
        playerBody.linearVelocity = Vector2.Lerp(playerBody.linearVelocity, targetVelocity, Time.deltaTime * playerInfo.PlayerConstants.AccelerationRate);
    }

    public void ChangeTransparency(SpriteRenderer spriteRenderer, float percentage)
    {
        // Change the value of the sprite renderer's colour if not null
        if (spriteRenderer != null)
        {
            Color currentColor = spriteRenderer.color;
            currentColor.a = percentage;
            spriteRenderer.color = currentColor;
        }
    }

    public void RotatePlayer() // Source: ChatGPT
    {
        // Get the screen position of the mouse cursor
        Vector3 cursorPosition = Input.mousePosition;

        // Convert the screen position to world space
        cursorPosition = Camera.main.ScreenToWorldPoint(cursorPosition);

        // Set the z position of the cursor to the player's current z position
        cursorPosition.z = transform.position.z;

        // Calculate the direction from the player to the cursor
        Vector3 direction = cursorPosition - transform.position;

        // Check if the direction vector is large enough to justify rotation
        if (direction.magnitude > 0.6f) // Threshold to stop erratic movement
        {
            // Calculate the target angle based on the direction
            float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

            // Smoothly interpolate the current rotation to the target angle
            float smoothAngle = Mathf.LerpAngle(transform.eulerAngles.z, targetAngle, Time.deltaTime * 30f);

            // Apply the smoothed rotation
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, smoothAngle));
        }
    }


    private void DecelerationDamage()
    {
        // If asteroid damage is enabled
        if (JSONManager.gameData.GameStats.DoAsteroidDamage)
        {
            // Work out the player's velocity
            currentVelocity = playerBody.linearVelocity.magnitude;

            // Calculate deceleration (change in velocity per second)
            float deceleration = (previousFrameVelocity - currentVelocity) / Time.deltaTime;

            // If the decleration is above the threshold
            // And the player isn't on a planet or hits the border
            if (Mathf.Abs(deceleration) >= playerInfo.PlayerConstants.DecelerationThreshold
                && !playerInfo.PlayerStats.PlayerPosition.OnPlanet
                && !playerInfo.PlayerStats.PlayerPosition.OnBorder)
            {
                float amount = (Mathf.Abs(deceleration) - playerInfo.PlayerConstants.DecelerationThreshold) * playerInfo.PlayerConstants.DecelerationDamage;
                entityManager.DamageEntity(amount, gameObject);
            }

            // Store current velocity for next frame
            previousFrameVelocity = currentVelocity;
        }
    }

    public void KillPlayer()
    {
        // Load the 'You Died' screen:
        deathScreen.SetActive(true);

        // Decrease all resources by 20%
        JSONManager.gameData.TotalResourceStats.TotalCounts.OilCount *= 0.5f;
        JSONManager.gameData.TotalResourceStats.TotalCounts.IronCount *= 0.5f;
        JSONManager.gameData.TotalResourceStats.TotalCounts.TitaniumCount *= 0.5f;
        JSONManager.gameData.TotalResourceStats.TotalCounts.UraniumCount *= 0.5f;
        JSONManager.gameData.TotalResourceStats.TotalCounts.CrystalsCount *= 0.5f;

        // Freeze time
        Time.timeScale = 0f; 
    }

    private void OnRespawnPressed()
    {
        // Un-freeze time
        Time.timeScale = 1f;

        // Set the player's health to full
        JSONManager.gameData.PlayerInfo.PlayerStats.PlayerHealth.Health = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerHealth.MaxHealth;
        health = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerHealth.Health;

        // Moves the player to the centre
        playerBody.transform.position = new Vector3(0, -30, -16.57f);

        JSONManager.SaveGameData();

        // Close the death screen
        deathScreen.SetActive(false);
    }

    private void OnSaveAndQuitPressed()
    {
        // Set the player's health to full
        JSONManager.gameData.PlayerInfo.PlayerStats.PlayerHealth.Health = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerHealth.MaxHealth;
        health = JSONManager.gameData.PlayerInfo.PlayerStats.PlayerHealth.Health;

        JSONManager.SaveGameData();

        // Load the menu screen
        SceneManager.LoadScene("MenuScene");

        // Un-freeze time
        Time.timeScale = 1f;
    }
}