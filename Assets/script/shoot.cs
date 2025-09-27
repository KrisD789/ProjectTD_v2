using UnityEngine;

public class shoot : MonoBehaviour
{
    [Header("sound Settings")]
    public AudioSource GunSound;
    public AudioSource AudioRapidfire;
    public AudioSource Ai;
    public AudioClip Gnormal;
    public AudioClip Garmor;
    public AudioClip Gexplosive;
    public AudioClip Grapid;
    public AudioClip AiRapid;
    public AudioClip AiArmor;
    public AudioClip AiEx;

    [Header("Gun Settings")]
    public GameObject bulletPrefab;
    public GameObject ArmorPiecingbulletPrefab;
    public GameObject explosiveBulletPrefab;
    public Transform firePoint;
    public float Gdamage = 5;
    public float armorPiecingdamage = 7;
    public float explosiveDamage = 25;
    public float normalfireRate = 0.3f;
    private float normalCooldown;

    [SerializeField]
    public float fireRate = 0.05f;
    public bool rapidFireActive = false;   //rapid fire
    public float rapidFireDuration = 7f;
    private float rapidFireEndTime = 0f;
    private float fireCooldown;

    public bool armorPiecingActive = false;   //rapid fire
    public float armorPiecingDuration = 7f;
    private float armorPiecingEndTime = 0f;
    private float armorPiecingCooldown;


    public bool explosiveActive = false;
    public float explosiveDuration = 7f;   // อยากให้โหมดนี้ทำงานนานแค่ไหน
    private float explosiveEndTime = 0;
    private bool hasFiredExplosive = false; // กันไม่ให้ยิงเกิน 1 นัด

    

    ability ability;

    private void Start()
    {
        ability = FindAnyObjectByType<ability>();
        //audioSource = GetComponent<AudioSource>();
        
    }

    void Update()
    {
        if (explosiveActive)
        {
            ExplosiveMode();
            return; // ถ้าโหมดนี้ยิงแล้ว ไม่ต้องเช็คโหมดอื่น
        }

        if (rapidFireActive)
        {
            rapidFiremode();
            return;
        }

        if (armorPiecingActive)
        {
            armorPiecingMode();
            return;
        }

        // ถ้าไม่อยู่ในโหมดพิเศษเลย → ยิงปกติ
        normalMode();

    }

    public void ActivateSkill(string skillName)
    {
        if (skillName == "rapidFire")
        {
            armorPiecingActive = false;
            rapidFireActive = true;
            rapidFireEndTime = Time.time + rapidFireDuration;
            ability.UiUpdate(skillName,rapidFireActive,rapidFireDuration);
            Ai.PlayOneShot(AiRapid);
            Debug.Log("RapidFire เริ่มทำงาน");
        }
        else if (skillName == "armorPiecing")
        {
            rapidFireActive = false;
            armorPiecingActive = true;
            armorPiecingEndTime = Time.time + armorPiecingDuration;
            ability.UiUpdate(skillName, armorPiecingActive, armorPiecingDuration);
            Ai.PlayOneShot(AiArmor);
            Debug.Log("armorPiecing ทำงาน!!!!");
        }
        else if (skillName == "explosive")
        {
            rapidFireActive = false;
            armorPiecingActive = false;
            explosiveActive = true;
            hasFiredExplosive = false;
            explosiveEndTime = Time.time + explosiveDuration;
            ability.UiUpdate(skillName, explosiveActive, explosiveDuration);
            Ai.PlayOneShot(AiEx);
            Debug.Log("explosive ทำงาน!!!!");
        }
    }

    void rapidFiremode()
    {

        // ตรวจสอบว่า RapidFire หมดเวลาแล้ว
        if (rapidFireActive && Time.time >= rapidFireEndTime)
        {
            rapidFireActive = false;
            Debug.Log("RapidFire หมดเวลาแล้ว");

            // แจ้ง ability ให้เริ่มนับคูลดาวน์ตอนนี้
            if (ability != null)
            {
                ability.StartCooldown("rapidFire");
                ability.UiUpdate("rapidFire", rapidFireActive, rapidFireDuration);
            }
        }

        if (rapidFireActive && Time.time < rapidFireEndTime)
        {
            if (Input.GetMouseButton(0) && Time.time >= fireCooldown)
            {
                //Shoot();
                CreaeteBullet();
                fireCooldown = Time.time + fireRate;
                AudioRapidfire.pitch = Random.Range(1.9f, 2.1f); //ปรับ pitch นิดหน่อยให้แต่เสียงแต่ละนัดไม่เหมือนกัน
                AudioRapidfire.PlayOneShot(Grapid);
            }
        }
        else
        {
            rapidFireActive = false;

        }
    }

    void armorPiecingMode()
    {
        if (armorPiecingActive && Time.time >= armorPiecingEndTime)
        {
            armorPiecingActive = false;
            Debug.Log("armorPiecing หมดเวลาแล้ว");

            // แจ้ง ability ให้เริ่มนับคูลดาวน์ตอนนี้
            if (ability != null)
            {
                ability.StartCooldown("armorPiecing");
                ability.UiUpdate("armorPiecing", armorPiecingActive, armorPiecingDuration);
            }
        }

        if (armorPiecingActive && Time.time <= armorPiecingEndTime)
        {
            //Debug.Log("armorPiecing ทำงานแล้วว!!!!");
            if (Input.GetKeyDown(KeyCode.Mouse0) && Time.time >= armorPiecingCooldown)
            {
                //Shoot();
                CreaeteBullet();
                armorPiecingCooldown = Time.time + normalfireRate;
                GunSound.PlayOneShot(Garmor);
            }

        }


        else
            armorPiecingActive = false;
    }

    void ExplosiveMode()
    {
        if (explosiveActive && Time.time < explosiveEndTime)
        {
            if (hasFiredExplosive == false && Input.GetKeyDown(KeyCode.Mouse0))
            {
                CreaeteBullet(); 
                hasFiredExplosive = true;
                explosiveActive = false;
                GunSound.PlayOneShot(Gexplosive);

                // เริ่มคูลดาวทันทีหลังยิง
                if (ability != null)
                {
                    ability.StartCooldown("explosive");
                    ability.UiUpdate("explosive", explosiveActive, explosiveDuration);
                }
            }
        }
        else if (explosiveActive && Time.time >= explosiveEndTime)
        {
            explosiveActive = false;
            if (ability != null)
                ability.StartCooldown("explosive");
            Debug.Log("Explosive Bullet หมดเวลาแล้ว");
        }
    }


    void normalMode()
    {
        // ยิงธรรมดา ถ้าไม่ได้อยู่ในโหมด rapid , armorpiecing และ explosive
        if (rapidFireActive == false && armorPiecingActive == false && explosiveActive == false)
        {
            if (Input.GetKeyDown(KeyCode.Mouse0) && Time.time >= normalCooldown)
            {
                //Shoot();
                
                CreaeteBullet();
                normalCooldown = Time.time + normalfireRate;
                GunSound.PlayOneShot(Gnormal); //เล่นเสียงปืน********


            }
        }
    }

    void CreaeteBullet()
    {
        if (rapidFireActive)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Debug.Log("ยิงปกติ");

        }

        else if (armorPiecingActive)
        {
            Instantiate(ArmorPiecingbulletPrefab, firePoint.position, firePoint.rotation);
            Debug.Log("Armor ยิง");
        }

        else if (explosiveActive)
        {
            Instantiate(explosiveBulletPrefab, firePoint.position, firePoint.rotation);
            Debug.Log("explosive ยิง");
        }

        else
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            Debug.Log("Rapid ยิง");
        }
    }

}
