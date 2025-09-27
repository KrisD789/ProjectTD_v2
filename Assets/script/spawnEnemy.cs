using System.Collections;
using TMPro;
using UnityEngine;

public class spawnEnemy : MonoBehaviour
{
    [Header("spawpoint")]
    public GameObject EnemyPrefab;
    public Transform[] EnemyspawnPoint;

    [Header("Wave Setting")]
    public float timeBetweenWave = 5; //ระยะเวลาระหว่างรอบ
    public int startEnemycount = 3; //จำนวนศัตรูเริ่มต้น

    private int waveNumber = 0; //ตัวเลขไว้บอกรอบในปัจจุบัน
    private int AliveEnemy = 0; //ศัตรูที่เหลืออยู่ในแมพ
    private int enemyToSpawn; //จำนวนของศัตรูที่จะเกิดในรอบนั้นๆ

    [Header("Sound")]
    public AudioSource audioSource;
    public AudioSource BGM;
    public AudioClip startWaveSound;
    public AudioClip endWaveSound;
    public AudioClip duringWaveMusic;


    public GameObject Textpanel;
    public TextMeshProUGUI roundTitleText;
    public TextMeshProUGUI EnemycountText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(StartNextWave());
    }
    private void Update()
    {
        EnemycountText.text = "Enemy" +"\n" + AliveEnemy.ToString();
    }

    IEnumerator StartNextWave()
    {
        yield return new WaitForSeconds(timeBetweenWave);

        waveNumber++;
        enemyToSpawn = startEnemycount + (waveNumber * 2);
        AliveEnemy = enemyToSpawn;

        audioSource.Stop();
        
        audioSource.PlayOneShot(startWaveSound);

        Textpanel.SetActive(true);
        roundTitleText.text = "Wave" + waveNumber;
        Invoke(nameof(DisableTextRound), 5f); //ปิดpanel บอกจำนวนรอบ

        yield return new WaitForSeconds(timeBetweenWave);
        
        BGM.clip = duringWaveMusic;// เล่น BGM ระหว่าง Wave แบบลูป
        BGM.loop = true;
        BGM.Play();

        Debug.Log("Wave " + waveNumber + " เริ่ม! จะมีศัตรู " + enemyToSpawn + " ตัว");

        for (int i = 0; i < enemyToSpawn; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(0.5f); // ดีเลย์เล็กน้อยในการ spawn แต่ละตัว
        }

    }

    void SpawnEnemy()
    {
        int random = Random.Range(0 , EnemyspawnPoint.Length);
        Transform spawnPoint = EnemyspawnPoint[random];

        GameObject enemy = Instantiate(EnemyPrefab, spawnPoint.position, Quaternion.identity);

        // บอกให้ enemy รู้ว่า spawner ตัวนี้คือจุดเกิดของมัน
        enemy.GetComponent<Enemy>().SetSpawner(this);
    }

    public void OnEnemyKilled()
    {
        AliveEnemy--;
        Debug.Log("Enemy Count" + AliveEnemy);

        if (AliveEnemy <= 0)
        {
            Debug.Log("Wave " + waveNumber + " จบแล้ว!");
            audioSource.Stop();
            BGM.Stop();
            audioSource.PlayOneShot(endWaveSound);
            StartCoroutine(StartNextWave());
        }
    }

    void DisableTextRound()
    {
        Textpanel.SetActive(false);
    }
    
}
