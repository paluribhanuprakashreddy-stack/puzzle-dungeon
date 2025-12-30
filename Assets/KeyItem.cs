using UnityEngine;
using UnityEngine.EventSystems;

public class KeyItem : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        // Look for PuzzleManager instead of Manager
    Manager pm = Object.FindFirstObjectByType<Manager>();
    
    if (pm != null && pm.UseKey()) {
        GetComponentInParent<Slot>().currentItem = null;
        Destroy(gameObject);
    }
    }
}
