using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System;
using System.Security.Cryptography;
using TMPro;
using System.Text;

public class MenuManager : MonoBehaviour
{
    // Play button
    public Button playButton;

    // Starting the game - player authentication
    public GameObject usernameScreen;
    public GameObject passwordScreen;
    public TMP_InputField usernameInputField;
    public TMP_InputField passwordInputField;
    private KeyValuePair<string, string> usernamePasswordPair;
    public GameObject incorrectPasswordNotice;
    public GameObject usernameNotFoundNotice;
    public GameObject usernameMaxCharNotice;
    private bool sendUsernameMaxCharNotice;

    // Reset buttons
    public Button resetButton;
    public Button confirmResetButton;
    public Button cancelResetButton;
    public GameObject resetScreen;

    // "How to Play" screen
    public Button howToPlayButton;
    public Button backButton;
    public GameObject howToPlayScreen;

    // Exiting the game
    public Button exitButton;

    // Loading text
    public GameObject loadingText;














    // Start & update methods

    void Start()
    {
        // Initialising buttons
        playButton.onClick.AddListener(OnPlayButtonPressed);
        resetButton.onClick.AddListener(OnResetButtonPressed);
        confirmResetButton.onClick.AddListener(OnConfirmResetButtonPressed);
        cancelResetButton.onClick.AddListener(OnCancelResetButtonPressed);
        howToPlayButton.onClick.AddListener(OnHowToPlayButtonPressed);
        backButton.onClick.AddListener(OnBackButtonPressed);
        exitButton.onClick.AddListener(OnExitButtonPressed);

        // Hide the loading text
        loadingText.SetActive(false);
    }


    private void Update()
    {
        // If the player clicks 'esc' while the usernameInputField input screen is open
        if (Input.GetKeyDown(KeyCode.Escape) && usernameScreen.activeSelf)
        {
            OpenOrCloseScreen(usernameScreen, false);
        }

        // If the player clicks 'esc' while the passwordInputField input screen is open
        if (Input.GetKeyDown(KeyCode.Escape) && passwordScreen.activeSelf)
        {
            OpenOrCloseScreen(passwordScreen, false);
        }

        // If the player clicks 'esc' while the reset screen is open
        if (Input.GetKeyDown(KeyCode.Escape) && resetScreen.activeSelf)
        {
            OpenOrCloseScreen(resetScreen, false);
        }

        // If the player clicks 'esc' while the How to Play screen is open
        if (Input.GetKeyDown(KeyCode.Escape) && howToPlayScreen.activeSelf)
        {
            OpenOrCloseScreen(howToPlayScreen, false);
        }

        // If the username screen is open
        if (usernameScreen.activeSelf)
        {
            UsernameCharLimit();

            // If the text isn't over 20 characters and the player presses enter
            if (sendUsernameMaxCharNotice == false && Input.GetKeyDown(KeyCode.Return))
            {
                usernamePasswordPair = AuthenticateUsername(usernameInputField.text);
            }
            
        }

        // If the player clicks 'enter' while the passwordInputField screen is open
        else if (Input.GetKeyDown(KeyCode.Return) && passwordScreen.activeSelf)
        {
            AuthenticatePassword(passwordInputField.text, usernamePasswordPair);
        }
    }

























    // Screen and button methods
    private void OpenOrCloseScreen(GameObject screen, bool open)
    {
        screen.SetActive(open);

        // Re-enable other buttons
        EnableMenuScreenButtons(!open);

        if (screen.CompareTag("usernameScreen") && open)
        {
            ActivateInputBox(usernameInputField);
        }

        // Repeat for passwordInputField screen
        if (screen.CompareTag("passwordScreen") && open)
        {
            ActivateInputBox(passwordInputField);
        }
    }

    private void EnableMenuScreenButtons(bool enable)
    {
        playButton.interactable = enable;
        resetButton.interactable = enable;
        howToPlayButton.interactable = enable;
        exitButton.interactable = enable;
    }

    private void ClosePasswordIncorrectNotice()
    {
        OpenOrCloseScreen(incorrectPasswordNotice, false);
    }

    private void CloseUsernameNotFoundNotice()
    {
        OpenOrCloseScreen(usernameNotFoundNotice, false);
    }

    private void CloseUsernameMaxCharNotice()
    {
        OpenOrCloseScreen(usernameMaxCharNotice, false);
    }

    private void ActivateInputBox(TMP_InputField inputField)
    {
        inputField.Select();                // Select the TMP Input Field
        inputField.ActivateInputField();    // Focus and activate typing

        // Caret settings
        inputField.caretBlinkRate = 1;
        inputField.caretWidth = 1;
        inputField.caretColor = Color.white;

    }

    private void OnPlayButtonPressed()
    {
        // Open the username screen
        OpenOrCloseScreen(usernameScreen, true);
    }


    private void OnResetButtonPressed()
    {
        // Open the reset confirmation screen
        OpenOrCloseScreen(resetScreen, true);
    }

    private void OnConfirmResetButtonPressed()
    {
        // Close the reset confirmation screen
        OpenOrCloseScreen(resetScreen, false);

        // Reset the player's progress
        JSONManager.DeleteGameData();
    }

    private void OnCancelResetButtonPressed()
    {
        // Close the reset confirmation screen
        OpenOrCloseScreen(resetScreen, false);
    }

    private void OnHowToPlayButtonPressed()
    {
        // Open the 'How to Play' screen
        OpenOrCloseScreen(howToPlayScreen, true);
    }

    private void OnBackButtonPressed()
    {
        // Exit the 'How to Play' screen
        OpenOrCloseScreen(howToPlayScreen, false);
    }
    private void OnExitButtonPressed()
    {
        // Exit the game
        Application.Quit();
    }
























    // Authentication & validation methods
    private KeyValuePair<string, string> AuthenticateUsername(string usernameInput)
    {
        // The file path of the credentials file
        string filePath = "Assets\\StreamingAssets\\Credentials.txt";

        // Read the file, storing each person's credential as a dictionary (usernameInputField, passwordInputField)
        Dictionary<string, string> loadedDictionary = ReadDictionaryFromFile(filePath);

        KeyValuePair<string, string> usernamePasswordPair = new();

        foreach (var kvp in loadedDictionary)
        {
            // If the usernameInputField matches
            if (usernameInput == kvp.Key) 
            {
                // Stores the kvp
                usernamePasswordPair = kvp; 
            }
        }

        // Close the screen
        OpenOrCloseScreen(usernameScreen, false);

        // If the usernameInputField is correct (not blank), open the passwordInputField screen
        if (usernamePasswordPair.Key != default)
        {
            OpenOrCloseScreen(passwordScreen, true);
        }
        else
        {
            // Tells the user that the username inputted is not found
            OpenOrCloseScreen(usernameNotFoundNotice, true);

            // Closes the "Username not found" notice after 2 sec
            Invoke(nameof(CloseUsernameNotFoundNotice), 2f);
        }

        // Returns the kvp
        return usernamePasswordPair;
    }

    // Source for this method: ChatGPT
    private Dictionary<string, string> ReadDictionaryFromFile(string filePath) 
    {
        Dictionary<string, string> dictionary = new();

        using (StreamReader reader = new(filePath))
        {
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                // Split each line into key and value
                string[] parts = line.Split('=');
                if (parts.Length == 2) // Ensure the line is valid
                {
                    dictionary[parts[0]] = parts[1];
                }
            }
        }

        return dictionary;
    }

    private void AuthenticatePassword(string passwordInput, KeyValuePair<string, string> usernamePasswordPair)
    {
        passwordInput = SHA256Hash(passwordInput);

        if (passwordInput == usernamePasswordPair.Value) // If the password is correct
        {
            StartGame();
        }
        else
        {
            // Tells the user that the inputted password is incorrect
            OpenOrCloseScreen(incorrectPasswordNotice, true);

            // Closes the "Incorrect password" notice after 2 sec
            Invoke(nameof(ClosePasswordIncorrectNotice), 2f); 
        }

        // Close the screen
        OpenOrCloseScreen(passwordScreen, false);
    }

    // Source: https://stackoverflow.com/questions/16999361/obtain-sha-256-string-of-a-string
    public static String SHA256Hash(String value) 
    {
        StringBuilder Sb = new();

        using (SHA256 hash = SHA256Managed.Create())
        {
            Encoding enc = Encoding.UTF8;
            Byte[] result = hash.ComputeHash(enc.GetBytes(value));

            foreach (Byte b in result)
                Sb.Append(b.ToString("x2"));
        }

        return Sb.ToString();
    }

    private void UsernameCharLimit()
    {
        int characterLimit = 20;
        int textLength = usernameInputField.text.Length;

        if (usernameInputField.isActiveAndEnabled)
        {
            if (textLength <= characterLimit)
            {
                sendUsernameMaxCharNotice = false;
            }

            // If the user enters more than the limit
            else if (textLength == characterLimit + 1)
            {
                // Send a notice
                sendUsernameMaxCharNotice = true;
            }

            // To prevent copying and pasting text
            else if (textLength > characterLimit)
            {
                // Send a notice
                sendUsernameMaxCharNotice = true;
            }           
        }

        if (sendUsernameMaxCharNotice)
        {
            // Tells the user that the username is too long
            usernameMaxCharNotice.SetActive(true);
        }

        // Close the message if the user deletes some characters
        else
        {
            usernameMaxCharNotice.SetActive(false);
        }
    }


    





    // Starting the game
    public void StartGame()
    {
        JSONManager jSONManager = FindAnyObjectByType<JSONManager>();

        // Only access jSONManager if not null
        if (jSONManager != null)
        {
            // Show the loading text
            loadingText.SetActive(true);

            jSONManager.LoadGameData();
        }

    }
}