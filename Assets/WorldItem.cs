using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    // Drag your UI 'Item' prefab (with the gold key sprite) here
    public GameObject uiItemPrefab; 

    private void OnMouseDown()
    {
        InventoryController inventory = Object.FindFirstObjectByType<InventoryController>();
        if (inventory != null && uiItemPrefab != null)
        {
            inventory.AddItemToFirstSlot(uiItemPrefab);
            Destroy(gameObject); // Remove the world key
        }
    }
}