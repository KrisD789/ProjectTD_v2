using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class player : MonoBehaviour
{
    public float hp = 100;
    private float lastDamageTime = -999f;
    public float damageCooldown = 1f;
    private bool isDead = false;

    public Slider HPbar;
    private Animator animator;
    //private control control;
    private Rigidbody rb;
    private Enemy enemy;

    public AudioSource PaudioSource;
    public AudioClip deadsfx;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //control = GetComponent<control>();
        animator = GetComponent<Animator>();
        //enemy = GetComponent<Enemy>();
        HPbar.maxValue = hp;   // ให้ maxValue เท่ากับเลือดเริ่มต้น
        HPbar.value = hp;

        animator.SetBool("dying", false);
        hp = 100;
        rb.constraints &= ~RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ ;
        rb.constraints &= ~RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezePositionY;

        //control.moveSpeed = 5;

    }

    // Update is called once per frame
    void Update()
    {
        playerAnim();
        HPbar.value = hp;

        if (hp < 0) hp = 0;
        if (hp > 100) hp = 100;
        //Debug.Log("HP เหลือ: " + hp);

        if (hp <= 0 && !isDead)
        {
            isDead = true;
            StartCoroutine(Dead());
        }

    }

    private void OnCollisionStay(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            enemy = collision.gameObject.GetComponent<Enemy>(); // ✅ หาจาก object ที่ชน
            if (enemy != null) // กัน error ถ้าไม่มีสคริปต์ Enemy
            {
                if (Time.time - lastDamageTime >= damageCooldown)
                {
                    hp -= enemy.EDamage;
                    lastDamageTime = Time.time;
                    Debug.Log("HP เหลือ: " + hp);
                }
            }
        }
    }

    void playerAnim()
    {
        bool isAiming = Input.GetMouseButton(1);
        bool isMoving = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) ||
                        Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);

        // Aim
        animator.SetBool("Aim", isAiming);

        // ถ้าเล็งอยู่ → ใช้ AWforward
        if (isAiming)
        {
            animator.SetBool("AWforward", isMoving);
            animator.SetBool("run", false); // กันไม่ให้ walk ตีกับ AWforward
        }
        else if (hp <= 0)
        {
            animator.SetBool("dying", true);
           
        }

        else
        {
            animator.SetBool("AWforward", false);
            animator.SetBool("run", isMoving);
        }
    }

    IEnumerator Dead()
    {
        PaudioSource.PlayOneShot(deadsfx);
        rb.constraints |= RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ; //lock x,z position
        rb.constraints |= RigidbodyConstraints.FreezeRotationY | RigidbodyConstraints.FreezePositionY;//lock position y , rotation y
        yield return new WaitForSeconds(5);

        SceneManager.LoadScene(2);
  
        Debug.Log("player is Dead!!!!!");
    }
}
