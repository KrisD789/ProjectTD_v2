using UnityEngine;

public class control : MonoBehaviour
{
    public float moveSpeed = 5f;          // ความเร็วการเดิน
    public float rotationSpeed = 720f;    // ความเร็วการหมุน

    private Rigidbody rb;
    private Camera mainCamera;
    

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        mainCamera = Camera.main;
       
    }

    void FixedUpdate()
    {
        // รับค่า Input
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h, 0, v).normalized;

        if (move.magnitude >= 0.1f)
        {
            // หมุนตัวละครไปในทิศที่เดิน
            float targetAngle = Mathf.Atan2(move.x, move.z) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0f, targetAngle, 0f);

            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));

            // ขยับตัวละคร
            Vector3 targetPosition = rb.position + move * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(targetPosition);
        }

        // 🔒 ล็อก Y ติดพื้น (กันไม่ให้ลอยขึ้น)
        Vector3 pos = rb.position;
        pos.y = 0f;
        rb.position = pos;
    }

    

    
}
