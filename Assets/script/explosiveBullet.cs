using UnityEngine;
using UnityEngine.UIElements;

public class explosiveBullet : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 5f;
    public float explosionRadius = 10f;
    public GameObject explosivePrefab;

    [Header("Sound")]
    private AudioSource explosiveAudioSource;
    public AudioClip explosiveAudioClip;

    private SphereCollider explosionCollider;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        explosiveAudioSource = GetComponent<AudioSource>();
        rb.linearVelocity = transform.forward * speed;

        explosionCollider = gameObject.AddComponent<SphereCollider>();
        explosionCollider.isTrigger = true;
        explosionCollider.radius = 0f; // ปิดไว้ก่อน

        Destroy(gameObject, lifeTime); // กันไม่ให้กระสุนอยู่ค้าง
    }

    void OnCollisionEnter(Collision collision)
    {
        AudioSource.PlayClipAtPoint(explosiveAudioClip, Camera.main.transform.position);
        Explode();
    }

    public void Explode()
    {
        
        explosionCollider.radius = explosionRadius; // เปิด collider ระเบิด
        Debug.Log("💥 BOOM!");

        Vector3 pos = transform.position;

        GameObject fx = Instantiate(explosivePrefab, pos, Quaternion.identity);
        Destroy(fx, 2f); // ลบเอฟเฟกต์ทิ้งหลัง 2 วิ

        // ปิดตัวเองหลัง 0.1 วิ
        Invoke(nameof(DestroySelf), 0.1f);
    }

    void DestroySelf()
    {
        Destroy(gameObject);
    }

}
