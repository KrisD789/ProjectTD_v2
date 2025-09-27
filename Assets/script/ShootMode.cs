using UnityEngine;


[System.Serializable]
public class GunMode
{
    public string name;              
    public GameObject bulletPrefab;  
    public float Damage;
    public float fireRate;
    public float Ammo;
    public float MaxAmmo;
}

public class ShootMode : MonoBehaviour
{
    public GunMode normal;
    public GunMode armorpiecing;
    public GunMode rapid;
    public GunMode ex;

    GunMode currentMode;
    public Transform firePoint;
    private float fireCoolDown;

    [Header("sound setting")]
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
    public AudioClip ChangMode;
    public AudioClip OutOfAmmo;
    public AudioClip ammo_pickup;

    private UI ui;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentMode = normal;
        ui = GetComponent<UI>();
    }

    // Update is called once per frame
    void Update()
    {
        // --- เปลี่ยนโหมด ---
        if (Input.GetKeyDown(KeyCode.Alpha1)) 
        { 
            currentMode = normal;
            Ai.PlayOneShot(ChangMode);
            Ai.PlayOneShot(ChangMode);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2)) 
        {
            currentMode = rapid;
            Ai.PlayOneShot(ChangMode);
            Ai.PlayOneShot(AiRapid);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3)) 
        { 
            currentMode = armorpiecing;
            Ai.PlayOneShot(ChangMode);
            Ai.PlayOneShot(AiArmor);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4)) 
        { 
            currentMode = ex;
            Ai.PlayOneShot(ChangMode);
            Ai.PlayOneShot(AiEx);
        }

        if (currentMode.Ammo > currentMode.MaxAmmo) currentMode.Ammo = currentMode.MaxAmmo;
        if (currentMode.Ammo < 0) currentMode.Ammo = 0;

        HandleFireMode();
        ui.UIupdate(currentMode.name, currentMode.Ammo, currentMode.MaxAmmo);
    }

    void HandleFireMode()
    {
        if (currentMode == normal) normalMode();
        if (currentMode == rapid && rapid.Ammo > 0) rapidFiremode();
        if (currentMode == armorpiecing && armorpiecing.Ammo > 0) armorPiecingMode();
        if (currentMode == ex && ex.Ammo > 0) ExplosiveMode();

        if (Input.GetKeyDown(KeyCode.Mouse0) && currentMode.Ammo == 0)
        {
            GunSound.PlayOneShot(OutOfAmmo);
        }
    }

    void normalMode()
    {
            if (Input.GetKeyDown(KeyCode.Mouse0) && Time.time >= fireCoolDown)
            {
                createBullet(currentMode.bulletPrefab);
                fireCoolDown = Time.time + currentMode.fireRate;
                GunSound.PlayOneShot(Gnormal); //เล่นเสียงปืน********
            }
    }

    void rapidFiremode()
    {
            if (Input.GetMouseButton(0) && Time.time >= fireCoolDown)
            {
                createBullet(currentMode.bulletPrefab);
                fireCoolDown = Time.time + currentMode.fireRate;
                currentMode.Ammo -= 1;
                AudioRapidfire.pitch = Random.Range(1.9f, 2.1f); //ปรับ pitch นิดหน่อยให้แต่เสียงแต่ละนัดไม่เหมือนกัน
                AudioRapidfire.PlayOneShot(Grapid);
            }
    }

    void ExplosiveMode()
    {
            if (Input.GetKeyDown(KeyCode.Mouse0) && Time.time >= fireCoolDown)
            {
                createBullet(currentMode.bulletPrefab);
                fireCoolDown = Time.time + currentMode.fireRate;
                currentMode.Ammo -= 1;
                GunSound.PlayOneShot(Gexplosive);  
            }

            
    }

    void armorPiecingMode()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && Time.time >= fireCoolDown)
        {
            createBullet(currentMode.bulletPrefab);
            fireCoolDown = Time.time + currentMode.fireRate;
            currentMode.Ammo -= 1;
            GunSound.PlayOneShot(Garmor);
        }
    }

    void createBullet(GameObject prefab)
    {
         Instantiate(prefab, firePoint.position, firePoint.rotation); 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("rapidBox"))
        {
            rapid.Ammo += 100;
            ui.gameLogUpdateData(rapid.name, 100);
            Ai.PlayOneShot(ammo_pickup);
        }

        if (other.gameObject.CompareTag("armoroPiercingBox"))
        {
            armorpiecing.Ammo += 10;
            ui.gameLogUpdateData(armorpiecing.name, 10);
            Ai.PlayOneShot(ammo_pickup);
        }

        if (other.gameObject.CompareTag("explosiveBox"))
        {
            ex.Ammo += 5;
            ui.gameLogUpdateData(ex.name, 5);
            Ai.PlayOneShot(ammo_pickup);
        }

    }
}
