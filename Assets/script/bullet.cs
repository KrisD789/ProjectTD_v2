using UnityEngine;

public class bullet : MonoBehaviour
{
    public float Bspeed = 20f;
    public float lifeTime = 2f;

    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        //rb.useGravity = false; // ปิดแรงโน้มถ่วง ถ้าอยากให้กระสุนไม่ตก
        rb.linearVelocity = transform.forward * Bspeed; // ยิงไปตามแกน Z ของกระสุน

        Destroy(gameObject, lifeTime); // ทำลายทิ้งหลังจาก X วินาที
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))Destroy(gameObject);

        else Destroy(gameObject);
    }

   
}
