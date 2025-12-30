using UnityEngine;

public class Portal : MonoBehaviour
{
    [Header("Settings")]
    public Transform destination; // Drag the other portal or a GameObject here
    public string playerTag = "Player"; // Make sure your player has this tag

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object entering the portal is the player
        if (collision.CompareTag(playerTag))
        {
            Teleport(collision.transform);
        }
    }

    private void Teleport(Transform player)
    {

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
if (rb != null) rb.linearVelocity = Vector2.zero;
        if (destination != null)
        {
            // Move the player to the destination's position
            player.position = destination.position;
            
            Debug.Log("Player teleported to: " + destination.name);
        }
        else
        {
            Debug.LogWarning("Portal has no destination set!");
        }
    }
}