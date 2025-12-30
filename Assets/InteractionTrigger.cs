using UnityEngine;

public class InteractionTrigger : MonoBehaviour
{
    public GameObject hintText;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {

            Debug.Log("Something hit the trigger: " + other.name);
            
            Debug.Log("Player entered the zone!"); // Check Console for this
            if(hintText != null) hintText.SetActive(true);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("E key pressed while inside zone!"); // Check Console for this
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player left the zone!"); // Check Console for this
            if(hintText != null) hintText.SetActive(false);
        }
    }
}
