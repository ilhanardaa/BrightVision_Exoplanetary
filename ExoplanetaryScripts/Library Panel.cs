using UnityEngine;
using UnityEngine.UI;

public class ExoplanetButton : MonoBehaviour
{
    public string exoplanetName; // Name of the exoplanet
    public string exoplanetDescription; // Description to display
    public GameObject descriptionPanel; // Reference to the panel for the description
    public Text descriptionText; // Reference to the text UI element for description

    // Call this method when the button is clicked
    public void OnButtonClick()
    {
        // Show the description panel
        descriptionPanel.SetActive(true);

        // Set the description text
        descriptionText.text = $"{exoplanetName}: {exoplanetDescription}";
    }
}