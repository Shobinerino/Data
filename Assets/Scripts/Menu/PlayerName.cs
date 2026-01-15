using UnityEngine;
using UnityEngine.UI; // Required for UI elements

public class NameManager : MonoBehaviour
{
    public InputField nameInputField; // Link this in the Unity Editor

    public void SavePlayerName()
    {
        // Get the name from the input field
        string playerName = nameInputField.text;

        // Store the name (e.g., using PlayerPrefs to save across sessions)
        PlayerPrefs.SetString("PlayerName", playerName);
        PlayerPrefs.Save(); // Ensure the data is saved to disk

        Debug.Log("Player name saved as: " + playerName);
    }

    // Example method to load the name later
    public void LoadPlayerName()
    {
        string playerName = PlayerPrefs.GetString("PlayerName", "DefaultName");
        Debug.Log("Loaded player name is: " + playerName);
    }
}