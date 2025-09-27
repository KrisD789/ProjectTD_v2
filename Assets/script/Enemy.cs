//using System.Diagnostics;
using UnityEngine;
using UnityEngine.AI;


[System.Serializable]
public class DropItem
{
    public string name;
    public GameObject prefab;   // ของที่จะดรอป
    [Range(0f, 1f)]
    public float dropChance;    // โอกาสดรอป (0-1)
}

public class Enemy : MonoBehaviour
{
    [Header("Drop Settings")]
    public DropItem rapidBox;
    public DropItem armorPiercingBox;
    public DropItem explosiveBox;

    public float EnemySpeed = 3f;
    public float EnemyHp = 50;
    public float EDamage = 10;
    private bool isAlive = true;
    private Transform player;
    private NavMeshAgent agent;

    [Header("sound setting")]
    private AudioSource AudioSource;
    public AudioClip exlosive;
    public AudioClip scream;
    public AudioClip hit;

    Animator animator;
    
    ShootMode GunDamage;
    spawnEnemy spawnEnemy;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        else
        {
            Debug.LogWarning("Player not found! Make sure it has the tag 'Player'.");
        }

        AudioSource = GetComponent<AudioSource>();
        GunDamage = FindAnyObjectByType<ShootMode>();
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        agent.speed = EnemySpeed;
        isAlive = true;
        EDamage = 10;
        animator.SetBool("isDead", false);

    }

    // Update is called once per frame
    void Update()
    {
        if (!isAlive) return;

        if (player != null)
        {

            agent.SetDestination(player.position);

            // คำนวณทิศทาง
            Vector3 direction = player.position - transform.position;
            direction.y = 0f; // กันหมุนเงย/ก้ม

            if (direction.sqrMagnitude > 0.001f) // ✅ เช็กว่าไม่ใช่ Vector3.zero
            {
                transform.forward = direction.normalized;
            }
        }  

        if (isAlive)
        {
            if (EnemyHp <= 0)
            {
                Debug.Log("Die activate");
                Die();
                Invoke(nameof(DestroyObj), 3f);
                animator.SetBool("isDead", true);
                TryDropItems();

            }
        }

    }

    private void OnCollisionEnter(Collision collision) //ตรวจสอบการชนของกระสุนปกติ

    {

        if (collision.gameObject.CompareTag("Bullet"))
        {
            EnemyHp -= GunDamage.normal.Damage;
            //Debug.Log("Enemy HP = " + EnemyHp);
            AudioSource.PlayOneShot(hit);

        }

        else if (collision.gameObject.CompareTag("Player"))
        {
            agent.speed = 0;
            animator.SetBool("attack", true);
            AudioSource.PlayOneShot(scream);
        }

    }

    private void OnCollisionExit(Collision collision)
    {
        agent.speed = EnemySpeed;
        animator.SetBool("attack", false);
    }

    private void OnTriggerEnter(Collider other) //ตรวจสอบการชนของกระสุนระเบิด
    {

        if (other.gameObject.CompareTag("explosive"))
        {
            EnemyHp -= GunDamage.ex.Damage;
            //Debug.Log("Enemy HP = " + EnemyHp);
            //Debug.Log("Explosive Hit!!!");
            //AudioSource.PlayOneShot(exlosive);
        }

         if (other.gameObject.CompareTag("armorPiecing"))
        {
            EnemyHp -= GunDamage.armorpiecing.Damage;
            //Debug.Log("Enemy HP = " + EnemyHp);
            AudioSource.PlayOneShot(hit);
        }

        //if (EnemyHp == 0 || EnemyHp <= 0)
        //{
          //  Die();
            //Destroy(gameObject);
        //}


    }

    public void SetSpawner(spawnEnemy spawner)
    {
        this.spawnEnemy = spawner;
    }

    // เมื่อศัตรูตาย
    public void Die()
    {
        if (spawnEnemy != null)
        {
            spawnEnemy.OnEnemyKilled();
            Debug.Log("Enemy is Dead!!!!");
        }

        isAlive = false;
        agent.isStopped = true;   // หยุดการเคลื่อนที่ทันที
        agent.ResetPath();
        EDamage = 0;
    }

    private void DestroyObj()
    {
        Destroy(gameObject);
    }

    private void TryDropItems()
    {
        float randomValue = Random.value;  //สุ่มการดรอปกระสุน
        Debug.Log(randomValue + "!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");

        if (randomValue < explosiveBox.dropChance)
        {
            Instantiate(explosiveBox.prefab, transform.position, Quaternion.identity);
        }
        else if (randomValue < armorPiercingBox.dropChance)
        {
            Instantiate(armorPiercingBox.prefab, transform.position, Quaternion.identity);
        }
        else if (randomValue < rapidBox.dropChance)
        {
            Instantiate(rapidBox.prefab, transform.position, Quaternion.identity);
        }

        else return;
    }
}
