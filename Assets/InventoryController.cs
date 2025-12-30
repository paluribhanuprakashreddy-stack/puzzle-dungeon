using UnityEngine;
using UnityEngine.Tilemaps;

public class InventoryController : MonoBehaviour
{

    public GameObject inventoryPanel;
    public GameObject slotPrefab;
    public int slotCount;
    public GameObject[] itemPrefabs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [Header("Door Settings")]
    public Tilemap doorTilemap;

    [Header("Puzzle Settings")]
    public GameObject puzzleBlocksGroup; // Drag the 'PuzzleBlocks' object here

    [Header("Portal Settings")]
public GameObject portalObject; // Drag your hidden Portal here

[Header("Puzzle Settings")]

public bool[] goalsOccupied = new bool[3];
public void SetGoalReached(int id)
{
    if (id >= 0 && id < goalsOccupied.Length)
    {
        goalsOccupied[id] = true;
        CheckForVictory();
    }
}

public void SetGoalUnreached(int id)
{
    if (id >= 0 && id < goalsOccupied.Length)
    {
        goalsOccupied[id] = false;
        // Hide portal if they move a block out
        if(portalObject != null) portalObject.SetActive(false);
    }
}

void CheckForVictory()
{
    foreach (bool status in goalsOccupied)
    {
        if (!status) return; // If any goal is false, stop here
    }

    // All are true!
    if (portalObject != null)
    {
        portalObject.SetActive(true);
        Debug.Log("PORTAL ACTIVATED!");
    }
}
    void Start()
    {
       for(int i = 0; i < slotCount; i++)
        {
            Slot slot = Instantiate(slotPrefab,inventoryPanel.transform).GetComponent<Slot>();
            if(i < itemPrefabs.Length)
            {
                GameObject item = Instantiate(itemPrefabs[i],slot.transform);
                item.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
                slot.currentItem = item;
            }
        } 
    }
public void UseKey(GameObject keyInSlot)
    {
        if (doorTilemap != null)
        {
            // 1. Remove the door
            doorTilemap.ClearAllTiles();
            Debug.Log("Door cleared!");

            // 2. Make the blocks appear
            if (puzzleBlocksGroup != null)
            {
                puzzleBlocksGroup.SetActive(true);
                Debug.Log("Blocks spawned for the next puzzle!");
            }

            // 3. Remove key
            Destroy(keyInSlot);
        }
    }

// Inside InventoryController.cs
public void AddItem(GameObject prefab)
{
    // Look for the first empty slot
    Slot[] slots = GetComponentsInChildren<Slot>();
    foreach (Slot slot in slots)
    {
        if (slot.currentItem == null)
        {
            GameObject newItem = Instantiate(prefab, slot.transform);
            newItem.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
            slot.currentItem = newItem;
            break;
        }
    }
}

public void AddItemToFirstSlot(GameObject itemPrefab)
{
    Slot[] slots = GetComponentsInChildren<Slot>();
    foreach (Slot slot in slots)
    {
        if (slot.currentItem == null)
        {
            // Create the item as a child of the slot
            GameObject newItem = Instantiate(itemPrefab, slot.transform);
            
            // --- CRITICAL VISIBILITY FIXES ---
            RectTransform rect = newItem.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.anchoredPosition = Vector2.zero; // Center it
                rect.localScale = Vector3.one;       // Force scale to 1,1,1 (not 0)
                rect.sizeDelta = new Vector2(50, 50); // Give it a visible width/height
            }

            CanvasGroup group = newItem.GetComponent<CanvasGroup>();
            if (group != null)
            {
                group.alpha = 1f; // Ensure it isn't transparent
            }
            // ---------------------------------

            slot.currentItem = newItem;
            Debug.Log("Item added and visibility forced.");
            return; 
        }
    }
}

}
