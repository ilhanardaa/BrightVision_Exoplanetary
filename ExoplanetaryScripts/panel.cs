using UnityEngine;
using UnityEngine.UI;

public class InfoPopup : MonoBehaviour
{
    public GameObject infoPanel; // Reference to the pop-up panel
    public int exampleVar = 0;   // Example variable that controls whether to hide the cursor

    // Call this method to show the information pop-up
    public void ShowPopup()
    {
        infoPanel.SetActive(true); // Show the panel

        // Unlock and show the cursor when the popup is open
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Call this method to hide the information pop-up
    public void ClosePopup()
    {
        infoPanel.SetActive(false); // Hide the panel

        // Check if exampleVar equals 1 before hiding the cursor
        if (exampleVar == 1)
        {
            Cursor.lockState = CursorLockMode.Locked; // Lock the cursor to the center
            Cursor.visible = false; // Hide the cursor
        }
    }
}
