using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangerOnCollision : MonoBehaviour
{
    public string sceneName="Library"; // Name of the scene to load

    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the trigger has the tag "Player"
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player entered the trigger!"); // Check if this message appears in the Console

            // Load the specified scene
            SceneManager.LoadScene(sceneName);

            // Set cursor visibility and lock state for point-and-click
            Cursor.visible = true; // Show the cursor
            Cursor.lockState = CursorLockMode.None; // Unlock the cursor
        }
    }
}
