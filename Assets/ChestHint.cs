using UnityEngine;

public class ChestHint : MonoBehaviour
{
    public GameObject pressEText; // Drag your Text object here

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Show text when player walks into the chest's area
        if (other.CompareTag("Player"))
        {
            pressEText.SetActive(true); 
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Hide text when player walks away
        if (other.CompareTag("Player"))
        {
            pressEText.SetActive(false);
        }
    }
}