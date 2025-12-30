using UnityEngine;

public class PressurePlate : MonoBehaviour {
    public int plateID;
    public Sprite pressedSprite;
    private Sprite idleSprite;
    private SpriteRenderer sr;
    private bool isPressed = false;

    void Start() {
        sr = GetComponent<SpriteRenderer>();
        idleSprite = sr.sprite;
    }

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("Player") && !isPressed) {
            isPressed = true;
            sr.sprite = pressedSprite;
            // This line notifies the manager script you already have
            Object.FindFirstObjectByType<PuzzleManager>().PlateSteppedOn(plateID);
        }
    }

    // THIS IS THE MISSING PIECE CAUSING YOUR ERROR
    public void ResetPlate() {
        isPressed = false;
        if(sr != null)
        sr.sprite = idleSprite;
    }
}