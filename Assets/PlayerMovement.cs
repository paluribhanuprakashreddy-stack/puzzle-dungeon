using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Timeline;

public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 8f;

    private float currentSpeed;
    private Vector2 movement;
    private Vector2 lastMoveDir = Vector2.down;

    private Rigidbody2D rb;
    public Animator animator;

    public float AttackRange = 1f;
    public float AttackDamage = 10f;

    public float attackcooldown = 0.5f;
    private float lastAttackTime;

    public float health = 100f;
    private float lasthealth;

    public LayerMask Zombielayer;
    public Healthbar healthbar;

    public float damage;
    public bool isDead = false;

    void Start()
    {
        if (healthbar != null)
            healthbar.Setmaxhealth(health);
        else
            Debug.Log("Health bar is not assigned");

        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        rb.gravityScale = 0;
        rb.freezeRotation = true;

        lasthealth = health;

        if (rb == null)
            Debug.LogError("RigidBody2D is not found in player");

        if (animator == null)
            Debug.LogError("Animator is not found in player");

        Debug.Log("isPlayerDead = " + isDead);
    }

    void Update()
    {
        if (isDead || (rb != null && rb.bodyType == RigidbodyType2D.Static))
    {
        // REMOVE the line setting linearVelocity to zero here
        animator.SetBool("IsWalking", false);
        return;
    }

        // Input
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        if (movement.magnitude > 1)
            movement.Normalize();

        currentSpeed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

        if (movement.sqrMagnitude > 0.01f)
            lastMoveDir = movement;

        // Animator
        animator.SetFloat("MoveX", lastMoveDir.x);
        animator.SetFloat("MoveY", lastMoveDir.y);
        animator.SetBool("IsWalking", movement.sqrMagnitude > 0);
        animator.SetFloat("runSpeed", currentSpeed);

        // Attack
        if (Input.GetKeyDown(KeyCode.J) && Time.time - lastAttackTime >= attackcooldown)
        {
            lastAttackTime = Time.time;
            animator.SetTrigger("Attack");

            Collider2D hit = Physics2D.OverlapCircle(transform.position, AttackRange, Zombielayer);
            if (hit != null)
            {
                EnemyAttributes enemy = hit.GetComponent<EnemyAttributes>();
                if (enemy != null && !enemy.IsenemyDead)
                {
                    enemy.TakeDamage(AttackDamage);
                }
            }
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health -= damage;
        Debug.Log("Player health : " + health);

        if (health > 0)
        {
            animator.SetTrigger("Hit");
            if (healthbar != null)
                healthbar.Sethealth(health);
        }
        else
        {
            Die();
        }
    }

void Die()
{
    isDead = true;

    rb.linearVelocity = Vector2.zero;
    rb.simulated = false;

    animator.ResetTrigger("Hit");
    animator.ResetTrigger("Attack");
    animator.SetBool("Dead", true);

    GetComponent<Collider2D>().enabled = false;
    animator.Play("dead left 1");

    // ADD THIS LINE TO TRIGGER THE MENU
    GetComponent<PlayerDeathManual>().OnPlayerDeath(); 
}

    void FixedUpdate()
    {
        if (isDead) return;

        Vector2 newPos = rb.position + movement * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPos);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }

    // Add this inside PlayerMovement.cs
public void RestoreFullHealth()
{
    health = 100f; // Reset to your max health value
    if (healthbar != null)
    {
        healthbar.Sethealth(health); // Update the visual UI bar
    }
    Debug.Log("Health fully restored!");
}
}


