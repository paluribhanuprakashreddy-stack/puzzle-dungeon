using UnityEngine;

public class ZombieFollower : MonoBehaviour
{
    public Transform player;
    public float movespeed = 3f;

    private Rigidbody2D rb; 

    public float AttackRange = 1f;
public EnemyAttributes enemyAttributes;

    float lastAttackTime;
    Vector2 moveDir;
public float attackCooldown = 1.5f;

public float followrange = 5f;


   public Animator anim;

   private PlayerMovement playerMovement;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        enemyAttributes = GetComponent<EnemyAttributes>();

            GameObject p = GameObject.FindGameObjectWithTag("Player");


            if(p == null)
            {
                  Debug.LogError("Enemy cannot find  Player(Tag missing?)");
            }

            player = p.transform;
            playerMovement =p.GetComponent<PlayerMovement>();

            if(playerMovement == null)
        {
             Debug.LogError(" PlayerMovement script NOT found on Player object");
        }
        else
    {
        Debug.Log("✅ Enemy successfully linked to PlayerMovement");
    }
        

    }


    void Update()
    {  


    if(enemyAttributes.IsenemyDead)
    {
        rb.linearVelocity=Vector2.zero;
        anim.SetBool("IsWalking",false);
        return;
    }

    if(playerMovement != null && playerMovement.isDead){
            rb.linearVelocity=Vector2.zero;
            anim.SetBool("IsWalking",false);
            return;
        }
        
        if(player == null){
            rb.linearVelocity=Vector2.zero;
            anim.SetBool("IsWalking", false);
            return;
        }
        float distance = Vector2.Distance(player.position,transform.position);

        if(distance > AttackRange && distance <followrange)
        {
            MoveTowardsPlayer();
            rb.linearVelocity= moveDir * movespeed;
        }
        else if(distance > followrange)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("IsWalking", false);
        }
        else
     {
    rb.linearVelocity = Vector2.zero;
    anim.SetBool("IsWalking", false);

    if (Time.time - lastAttackTime >= attackCooldown)
    {
        if (enemyAttributes.health > 50f){
            anim.SetTrigger("Attack1");
        }
        else{
            anim.SetTrigger("Attack2");
        }
        lastAttackTime = Time.time;
    }
    }


    }
    void MoveTowardsPlayer()
    {
         moveDir = (player.position - transform.position).normalized;
        

        anim.SetFloat("MoveX", moveDir.x);
        anim.SetFloat("MoveY", moveDir.y);  
        anim.SetBool("IsWalking", moveDir.sqrMagnitude > 0.01f);

    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, followrange);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }

}
