using UnityEngine;
using UnityEngine.Tilemaps;
using TMPro;

public class PuzzleManager : MonoBehaviour {
    [Header("Puzzle Settings")]
    public int[] correctSequence;
    private int currentStep = 0;
    public PressurePlate[] allPlates;

    [Header("Door & Tilemap")]
    public Tilemap wall; 
    public Vector3Int[] doorTilePositions; 
    public TileBase doorTileAsset; // DRAG YOUR DOOR TILE HERE

    [Header("Rewards & UI")]
    public GameObject rewardChest;
    public TextMeshProUGUI instructionText;
    public AudioSource sfx;
    public AudioClip correctStepSound;

    // Called by Pressure Plates
    public void PlateSteppedOn(int id) {
        if (id == correctSequence[currentStep]) {
            currentStep++;
            if(sfx != null) sfx.PlayOneShot(correctStepSound);

            if (currentStep >= correctSequence.Length) {
                OpenDoor();
                if(rewardChest != null) rewardChest.SetActive(true); // Chest appears after puzzle
            }
        } else {
            ResetPuzzle();
        }
    }

    void ResetPuzzle() {
        currentStep = 0;
        foreach (PressurePlate p in allPlates) p.ResetPlate();
    }

    // Opens door (deletes tiles)
    public void OpenDoor() {
        foreach (Vector3Int pos in doorTilePositions) {
            wall.SetTile(pos, null);
        }
    }

    // Re-paints the door (Called by the Room Trigger)

    // Called by the KeyItem script
    public bool UseKey() {
        OpenDoor();
        return true;
    }
}