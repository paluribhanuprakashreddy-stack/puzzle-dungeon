using UnityEngine;

public class BoxGoal : MonoBehaviour
{
    public int goalID; 
    public string targetBoxName ; 
    private bool isOccupied = false;

    private void OnTriggerStay2D(Collider2D other)
    {
        // Check if the object entering is a block
        if (!isOccupied && other.name.Contains(targetBoxName))
        {
            isOccupied = true;
            
            // Tell the InventoryController this specific goal is filled
            InventoryController ic = Object.FindFirstObjectByType<InventoryController>();
            if (ic != null) ic.SetGoalReached(goalID);
            
            Debug.Log("Goal " + goalID + " is now occupied by " + other.name);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // If the player pushes the block OUT of the goal, it's no longer occupied
        if (other.name.Contains(targetBoxName))
        {
            isOccupied = false;
            
            InventoryController ic = Object.FindFirstObjectByType<InventoryController>();
            if (ic != null) ic.SetGoalUnreached(goalID);
            
            Debug.Log("Goal " + goalID + " is empty again!");
        }
    }
}