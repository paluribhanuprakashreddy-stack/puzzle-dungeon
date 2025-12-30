using UnityEngine;
using UnityEngine.EventSystems;

public class KeyClickTrigger : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        // Search for the InventoryController in the scene
        InventoryController ic = Object.FindFirstObjectByType<InventoryController>();
        
        if (ic != null)
        {
            Debug.Log("Inventory Key Clicked!");
            ic.UseKey(this.gameObject); 
        }
    }
}