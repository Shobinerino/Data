using UnityEngine;
using UnityEngine.UI; // Required for UI elements
using TMPro;
using System.Runtime.CompilerServices;
using UnityEditor.AdaptivePerformance.Editor;

public class NameManager : MonoBehaviour
{
    [Header("The value we got from the input field")]
    [SerializeField] private string inputText;

    [Header("Showing the reaction to the player")]
    [SerializeField] private GameObject reactionGroup;
    [SerializeField] private TMP_Text reacionTextBox;

    public void GrabFromInputField(string input)
    {
        inputText = input;
        PlayerPrefs.SetString("PlayerName", inputText);
        PlayerPrefs.Save();
        DisplayReactionToInput();
    }

    private void DisplayReactionToInput()
    {
        reacionTextBox.text = "Welcome to the game, " + inputText + "!";
        reactionGroup.SetActive(true);

    }

}
