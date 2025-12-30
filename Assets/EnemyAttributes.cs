
using UnityEngine;

public class EnemyAttributes : MonoBehaviour
{
    public float health = 100f;
    public float AttackDamage1 = 5f;
    public float AttackDamage2 = 12.5f;
    public float AttackRange = 1f; 

    public LayerMask PlayerLayer;

    public float hitcooldown = 0.2f;
    private float lastHitTime ;

     public bool IsenemyDead = false;

    public Animator anim;

    private PlayerMovement playerMovement;
    void Start()
    {
        anim = GetComponent<Animator>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        
        if(p != null)
        {
            playerMovement = p.GetComponent<PlayerMovement>();
        }

    }
public void TakeDamage(float damage)
{
    if (IsenemyDead) return;

    health -= damage;
    Debug.Log("Enemy Health: " + health);

    if (health > 0)
    {
        anim.ResetTrigger("Attack1");
        anim.ResetTrigger("Attack2");

        anim.SetTrigger("Hit");
    }
    else
    {
        Die();
    }
}
void Die()
{
    IsenemyDead = true;

    anim.ResetTrigger("Hit");
    anim.ResetTrigger("Attack1");
    anim.ResetTrigger("Attack2");

    anim.SetBool("Dead", true);

    GetComponent<Collider2D>().enabled = false;

    Rigidbody2D rb = GetComponent<Rigidbody2D>();
    rb.linearVelocity = Vector2.zero;
    rb.simulated = false;

   Destroy(gameObject,2.0f);
}


    public void Dealdamage()
    {

    if ( playerMovement != null && playerMovement.isDead)
        {
            return;
        }

                if(IsenemyDead)
            return;


                if (Time.time - lastHitTime < hitcooldown) return;
                  lastHitTime = Time.time;


        Collider2D hit = Physics2D.OverlapCircle(transform.position,AttackRange,PlayerLayer);
            if (hit != null)
            {  
             PlayerMovement player = hit.GetComponent<PlayerMovement>();
               if(player != null)
            {
                float dmg = health > 50f ? AttackDamage1 : AttackDamage2;
                player.TakeDamage(dmg);
            }
            }
    } 
}
