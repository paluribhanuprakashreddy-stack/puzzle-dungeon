using UnityEngine;
using TMPro;

public class ChestReward : MonoBehaviour
{
    [Header("Settings")]
    public string enemyTag = "Enemy"; 
    public float interactionDistance = 2.0f; // <--- SET YOUR DISTANCE HERE
    public TextMeshProUGUI feedbackText; 
    public GameObject keyItemPrefab;

    [Header("Sprite Swap Settings")]
    public Sprite openChestSprite;   
    public Sprite closedChestSprite; 

    private SpriteRenderer spriteRenderer;
    private Transform playerTransform;
    private bool allEnemiesDefeated = false;
    private bool isOpened = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Find the player automatically
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) playerTransform = player.transform;

        if (spriteRenderer != null)
        {
            spriteRenderer.sprite = closedChestSprite;
            spriteRenderer.enabled = false;
        }
    }

    void Update()
    {
        // 1. Enemy Check
        if (!allEnemiesDefeated)
        {
            GameObject[] enemies = GameObject.FindGameObjectsWithTag(enemyTag);
            if (enemies.Length == 0)
            {
                allEnemiesDefeated = true;
                if (spriteRenderer != null) spriteRenderer.enabled = true;
            }
        }

        // 2. Distance Check (New Logic)
        if (allEnemiesDefeated && !isOpened && playerTransform != null)
        {
            float dist = Vector3.Distance(playerTransform.position, transform.position);

            if (dist <= interactionDistance)
            {
                // Optional: Tell the player they are close enough
                if (feedbackText != null && feedbackText.text != "Key Collected!") 
                    feedbackText.text = "Press E to open!";

                if (Input.GetKeyDown(KeyCode.E))
                {
                    OpenChest();
                }
            }
        }
    }

void OpenChest()
{
    isOpened = true;
    if (spriteRenderer != null) spriteRenderer.sprite = openChestSprite;

    if (keyItemPrefab != null)
    {
        // 1. Spawn the key at the chest position
        GameObject spawnedKey = Instantiate(keyItemPrefab, transform.position, Quaternion.identity);
        
        // 2. Make it fly out (requires a Rigidbody2D on the Key Prefab)
        Rigidbody2D rb = spawnedKey.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 flyDirection = new Vector2(Random.Range(-1f, 1f), 1.5f); // Flies slightly up and random left/right
            rb.AddForce(flyDirection * 5f, ForceMode2D.Impulse);
        }
    }

    if (feedbackText != null) feedbackText.text = "The chest is open! Click the key.";
}
    void OnDrawGizmosSelected()
{
    Gizmos.color = Color.yellow;
    Gizmos.DrawWireSphere(transform.position, interactionDistance);
}
}