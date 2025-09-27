using UnityEngine;
using UnityEngine.UIElements;

public class HeathPack : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip pickupSound;
    public AudioClip spawnSound;

    float Heal = 30;
    bool HealthPackStartCooldown;
    public float healthPackCD = 60;
    player player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = FindAnyObjectByType<player>();
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.Rotate(Vector3.up * 180 * Time.deltaTime);

        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (player.hp < 100)
        {
            if (other.gameObject.CompareTag("Player"))
            {
                audioSource.PlayOneShot(pickupSound);
                player.hp += Heal;
                gameObject.SetActive(false);
                HealthPackStartCooldown = true;
                startcooldown();
            }
        }

    }

    void spawnHeathPack()
    {
        audioSource.PlayOneShot(spawnSound);
        gameObject.SetActive(true);
        HealthPackStartCooldown = false;    
    }

    void startcooldown()
    {
        if (HealthPackStartCooldown) 
            Invoke(nameof(spawnHeathPack), healthPackCD);

        Debug.Log("health pack cooldonw....");
    }
}
