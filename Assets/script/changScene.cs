using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class changScene : MonoBehaviour
{

    public Animator fadeAnimator; // ใส่ Animator ของ Image Fade
    public float fadeTime = 1f;
    public GameObject panel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Time.timeScale = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        pauseMenu();
    }

    

    public void ChangeScene(string sceneName)
    {
        StartCoroutine(LoadScene(sceneName));
    }

    private IEnumerator LoadScene(string sceneName)
    {
        // เล่นอนิเมชัน FadeOut
        fadeAnimator.SetTrigger("FadeOut");

        // รอจนจบ (ตามเวลาที่กำหนด)
        yield return new WaitForSeconds(fadeTime);

        // โหลดฉากใหม่
        SceneManager.LoadScene(sceneName);
    }

    public void startButton()
    {
        SceneManager.LoadScene(1);
    }

    public void mainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void exitButton()
    {
        Application.Quit();
    }

    void pauseMenu()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (panel.activeSelf) // ถ้า panel เปิดอยู่
            {
                resumeButton();   // ปิด panel + เล่นต่อ
            }
            else
            {
                panel.SetActive(true);
                Time.timeScale = 0f; // หยุดเกม
            }
        }

    }

    public void resumeButton()
    {
        panel.SetActive(false);
        Time.timeScale = 1f;
    }
}
