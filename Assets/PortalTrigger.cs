using UnityEngine;
using UnityEngine.SceneManagement; // Required for restarting the level

public class PortalTrigger : MonoBehaviour
{
    [Header("UI Reference")]
    public GameObject winPanel; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player reached the portal!");
            ShowWinScreen();
        }
    }

    void ShowWinScreen()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true); 
            Time.timeScale = 0f; // Pauses the game
            
            // Ensure the mouse cursor is visible and unlocked
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    // --- New Button Functions ---

    public void RestartGame()
    {
        Time.timeScale = 1f; // IMPORTANT: Reset time before reloading
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Debug.Log("Game Quit!"); // Only visible in the editor
        Application.Quit();
    }
}