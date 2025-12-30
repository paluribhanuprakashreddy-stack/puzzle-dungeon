using UnityEngine;
using UnityEngine.EventSystems;

public class ItemDragHandler : MonoBehaviour,IBeginDragHandler,IDragHandler,IEndDragHandler
{
   Transform originalParent;
   CanvasGroup canvasGroup;
void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        transform.SetParent(transform.root);
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
      transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
     canvasGroup.blocksRaycasts = true;
     canvasGroup.alpha=1f;

     Slot dropSlot = eventData.pointerEnter?.GetComponent<Slot>();

        if(dropSlot == null)
        {
            GameObject item = eventData.pointerEnter;
            if(item != null)
            {
                dropSlot = item.GetComponentInParent<Slot>();
            }
        }
     Slot originalSlot = originalParent.GetComponent<Slot>();

        if (dropSlot != null)
        {
            if(dropSlot.currentItem != null)
            {
                dropSlot.currentItem.transform.SetParent(originalSlot.transform);
                originalSlot.currentItem = dropSlot.currentItem;
                dropSlot.currentItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            }
            else
            {
                originalSlot.currentItem = null;
            }

            transform.SetParent(dropSlot.transform);
            dropSlot.currentItem = gameObject;
        }
        else
        {
            transform.SetParent(originalParent);
        }
        GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
    }

public void OnPointerClick(PointerEventData eventData)
{
    Debug.Log("Item Clicked: " + gameObject.name);

    // 1. Logic for the Key (Opens door)
    if (gameObject.name.Contains("Key"))
    {
        InventoryController inventory = Object.FindFirstObjectByType<InventoryController>();
        if (inventory != null)
        {
            inventory.UseKey(this.gameObject);
            Debug.Log("Door cleared by Key.");
        }
    }
    // 2. Logic for the Potion (Heals player)
    else if (gameObject.name.Contains("Health") || gameObject.name.Contains("Heart"))
    {
        PlayerMovement player = Object.FindFirstObjectByType<PlayerMovement>();
        if (player != null)
        {
            player.RestoreFullHealth();
            Destroy(this.gameObject);
            Debug.Log("Player healed by Potion.");
        }
        else
        {
            Debug.LogError("PlayerMovement script not found in scene!");
        }
    }
}

    // Start is called once before the first execution of Update after the MonoBehaviour is created

}
