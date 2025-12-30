using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public int maxEnemy = 5;
    public float spawninterval = 5f;
    float nextspwantime = 0f;
    public GameObject Enemyperfab;
    int Enemyspawn = 0;

    void Start()
    {
        
    }
    void Update()
    {
        if(Time.time>=nextspwantime && Enemyspawn < maxEnemy)
        {
            Instantiate(Enemyperfab,transform.position,Quaternion.identity);
            nextspwantime = Time.time + spawninterval;
            Enemyspawn++;
        }
    }

}