using UnityEngine;
using TMPro;

public class TutorialTrigger : MonoBehaviour
{
    public TextMeshProUGUI instructionText; // Drag your UI Text here
    public string message ;

    void Start()
    {
        // Hide the text when the game first starts
        if (instructionText != null)
            instructionText.gameObject.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Show text when the Player enters the box
        if (other.CompareTag("Player"))
        {
            instructionText.gameObject.SetActive(true);
            instructionText.text = message;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        // Hide text when the Player leaves the area
        if (other.CompareTag("Player"))
        {   
            if(instructionText!=null)
            instructionText.gameObject.SetActive(false);
        }
    }
}

