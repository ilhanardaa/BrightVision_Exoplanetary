using UnityEngine;

public class TelescopeInteraction : MonoBehaviour
{
    public GameObject menuPanel;  // Reference to the menu panel
    private bool isMenuOpen = false;  // Track if the menu is currently open

    // Trigger when the player enters the telescope's collider
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the collider is the player and if the menu is not open
        if (other.CompareTag("Player") && !isMenuOpen)
        {
            // Open the menu by activating the panel
            menuPanel.SetActive(true);
            isMenuOpen = true;

            // Unlock and show the cursor
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // Reset when the player leaves the telescope's collider
    private void OnTriggerExit(Collider other)
    {
        // Check if the object exiting the collider is the player
        if (other.CompareTag("Player"))
        {
            isMenuOpen = false;  // Reset the menu state so it can open again next time
        }
    }

    // Call this method to close the menu
    public void CloseMenu()
    {
        menuPanel.SetActive(false);  // Hide the menu
        isMenuOpen = false;  // Reset the state so the menu can open again

        // Lock and hide the cursor (for FPS mode)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}
