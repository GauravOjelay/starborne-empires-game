using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OptionsMenuManager : MonoBehaviour
{
    // Main screen
    public GameObject optionsScreen;

    // Upgrades screen
    public GameObject upgradesScreen;

    // Child screens
    public GameObject optionsScreenDisplay;
    public GameObject settingsScreen;

    // Options screen
    public Button backToGameButton;
    public Button settingsButton;
    public Button saveAndQuitButton;

    // Settings screen
    public Button backButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Options screen buttons
        backToGameButton.onClick.AddListener(OnBackToGameButtonPressed);
        settingsButton.onClick.AddListener(OnSettingsButtonPressed);
        saveAndQuitButton.onClick.AddListener(OnSaveAndQuitButtonPressed);

        // Settings screen back button
        backButton.onClick.AddListener(OnBackButtonPressed);
    }

    // Update is called once per frame
    void Update()
    {
        // If the player presses 'esc' while the options screen isn't open and the upgrades screen isn't open
        if (Input.GetKeyDown(KeyCode.Escape) && !optionsScreen.activeSelf && !upgradesScreen.activeSelf)
        {
            // Load the options screen
            optionsScreen.SetActive(true);

            // Freeze time
            Time.timeScale = 0f;
        }

        // If the player presses 'esc' while the settings screen is open
        else if (Input.GetKeyDown(KeyCode.Escape) && settingsScreen.activeSelf)
        {
            // Exit the settings screen
            OnBackButtonPressed();
        }

        // If the player presses 'esc' while the options screen is open
        else if (Input.GetKeyDown(KeyCode.Escape) && optionsScreen.activeSelf)
        {
            // Exit the options screen
            OnBackToGameButtonPressed();
        }


        // If the player presses 'esc' while the upgrades screen is open
        else if (Input.GetKeyDown(KeyCode.Escape) && upgradesScreen.activeSelf)
        {
            // Close the upgrades screen
            upgradesScreen.SetActive(false);
        }

        // If the player presses 'u'
        else if (Input.GetKeyDown(KeyCode.U))
        {
            // Close the options screen
            optionsScreen.SetActive(false);

            // Open the upgrades screen
            upgradesScreen.SetActive(true);
        }
        

    }

    private void OnBackToGameButtonPressed()
    {
        // Closes the settings screen
        settingsScreen.SetActive(false);

        // Closes the whole options screen
        optionsScreen.SetActive(false);

        // Un-freeze time
        Time.timeScale = 1f;
    }

    private void OnSettingsButtonPressed()
    {
        // Opens the settings screen
        settingsScreen.SetActive(true);

        // Hides the options menu buttons and text
        optionsScreenDisplay.SetActive(false);
    }

    private void OnSaveAndQuitButtonPressed()
    {
        JSONManager.SaveGameData();

        // Load the menu screen
        SceneManager.LoadScene("MenuScene");
    }

    // Settings menu buttons
    private void OnBackButtonPressed()
    {
        settingsScreen.SetActive(false);

        // Shows the options menu buttons and text
        optionsScreenDisplay.SetActive(true);
    }
}
