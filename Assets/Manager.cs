using UnityEngine;
using UnityEngine.Tilemaps;
using TMPro;

public class Manager : MonoBehaviour {
    [Header("Puzzle Settings")]
    public int[] correctSequence; // Define this in the Inspector (e.g., 0, 1, 2)
    private int currentStep = 0;
    public PressurePlate[] allPlates;

    [Header("Media References")]
    public AudioSource sfx;
    public AudioClip correctStepSound;
    public AudioClip failSound;
    public TextMeshProUGUI instructionText;

    public TileBase doorTileAsset; 

    [Header("Tilemap Door")]
    public Tilemap wall; // Drag your Wall Tilemap here
    public Vector3Int[] doorTilePositions; // The coordinates of the door tiles

    public void PlateSteppedOn(int id) {
        // Check if the stepped-on plate matches the next step in the sequence
        if (id == correctSequence[currentStep]) {
            currentStep++;
            if (sfx != null) sfx.PlayOneShot(correctStepSound);

            if (instructionText != null) 
                instructionText.text = "Correct! " + currentStep + "/" + correctSequence.Length;

            // If the full sequence is complete, open the door
            if (currentStep >= correctSequence.Length) {
                OpenDoor();
            }
        } else {
            // Wrong plate: reset the puzzle
            if (sfx != null) sfx.PlayOneShot(failSound);
            if (instructionText != null) instructionText.text = "Wrong Order! Try Again.";
            ResetPuzzle();
        }
    }

    void ResetPuzzle() {
        currentStep = 0;
        foreach (PressurePlate p in allPlates) {
            p.ResetPlate(); // Uses the ResetPlate method in your PressurePlate script
        }
    }

    public void OpenDoor() {
        // Loop through all door tile coordinates and set them to null to "destroy" them
        foreach (Vector3Int pos in doorTilePositions) {
            wall.SetTile(pos, null);
        }
        
        if (instructionText != null) {
            instructionText.text = "Puzzle Solved!";
            // Disable the trigger so the puzzle text doesn't pop up again
            GameObject trigger = GameObject.Find("PuzzleTrigger");
            if (trigger != null) trigger.SetActive(false);
        }
    }
    // Add this inside the PuzzleManager class
public bool UseKey()
{
    // You can add a distance check here if needed
    OpenDoor(); // Call your existing method to delete tiles
    
    if (instructionText != null) 
    {
        instructionText.text = "Door unlocked with Key!";
    }
    return true; 
}

    public void CloseDoor() {
        if (wall != null && doorTileAsset != null) {
            foreach (Vector3Int pos in doorTilePositions) {
                wall.SetTile(pos, doorTileAsset);
            }
        }
    }
}