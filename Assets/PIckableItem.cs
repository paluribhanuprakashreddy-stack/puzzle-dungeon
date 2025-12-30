using UnityEngine;

public class PickableItem : MonoBehaviour
{
    public string itemName; 
    public GameObject hintText; 
    // This is the important new part:
    public GameObject uiItemPrefab; 

    private bool isPlayerInRange = false;

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            PickUp();
        }
    }

    private void PickUp()
    {
        // 1. Find the inventory script in your scene
        InventoryController inventory = Object.FindFirstObjectByType<InventoryController>();
        
        // 2. If we found it and we have a prefab assigned, add it to the slot
        if (inventory != null && uiItemPrefab != null)
        {
            inventory.AddItemToFirstSlot(uiItemPrefab);
            Debug.Log("Added " + itemName + " to inventory.");
        }
        else
        {
            Debug.LogError("Missing InventoryController or uiItemPrefab!");
        }

        if (hintText != null) hintText.SetActive(false);
        Destroy(gameObject); 
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;
            if (hintText != null) hintText.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (hintText != null) hintText.SetActive(false);
        }
    }
}