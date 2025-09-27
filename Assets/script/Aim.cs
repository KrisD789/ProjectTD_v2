using UnityEngine;

public class Aim : MonoBehaviour
{
    public Camera cam; // กล้องหลัก
    public LayerMask groundMask; // เลเยอร์ของพื้น
    control player;

    public void Awake()
    {
        player = FindAnyObjectByType<control>();
    }

    void Update()
    {
            playerAim();
    }

    void playerAim()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition); // ยิง ray จากเมาส์
        RaycastHit hit;


        if (Input.GetMouseButton(1))
        {
            player.moveSpeed = 3;
            if (Physics.Raycast(ray, out hit, 100f, groundMask))
            {
                // เอาตำแหน่งบนพื้น
                Vector3 targetPos = hit.point;
                targetPos.y = transform.position.y; // ล็อคแกน Y ไม่ให้เงย/ก้ม

                // หมุนตัวละครไปหาเมาส์
                transform.LookAt(targetPos);
            }
        }

        else player.moveSpeed = 5;
    }
}
