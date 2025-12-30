using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class PlayerDeathManual : MonoBehaviour
{
[Header("UI Elements")]
    public GameObject mainDeathPanel;    // The whole Panel
    public GameObject diedText;          // The "Player Died" text
    public GameObject buttonContainer;   // The Restart/Quit buttons parent

    [Header("Spawn Settings")]
    public Transform spawnPoint;         // Where the player resets

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Ensure UI is hidden at start
        if(mainDeathPanel != null) mainDeathPanel.SetActive(false);
    }

    public void OnPlayerDeath()
    {
        StartCoroutine(PlayDeathSequence());
    }

    System.Collections.IEnumerator PlayDeathSequence()
    {
        // 1. Freeze the player
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.bodyType = RigidbodyType2D.Static;
        }

        // 2. Show only the "Player Died" text
        mainDeathPanel.SetActive(true);
        diedText.SetActive(true);
        buttonContainer.SetActive(false);

        // 3. Wait for 2 seconds
        yield return new WaitForSeconds(2f);

        // 4. Hide the text and show the buttons (The Death Menu)
        diedText.SetActive(false);
        buttonContainer.SetActive(true);
    }

public void RestartButton()
{
    // 1. Hide the panel so it doesn't stay on screen during loading
    mainDeathPanel.SetActive(false);

    // 2. Reset time (just in case you paused it)
    Time.timeScale = 1f;

    // 3. Reload the current level
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}

    public void QuitButton()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
