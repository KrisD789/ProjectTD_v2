using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class SkillCommand
{
    public string skillName;
    public KeyCode[] sequence;
    public float cooldown = 5f;

    [HideInInspector] public int index = 0;
    [HideInInspector] public float cooldownEnd = 0f;
    [HideInInspector] public List<TextMeshProUGUI> uiElements = new List<TextMeshProUGUI>();
}

public class ability : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;
    public TextMeshProUGUI textSeq;
    public GameObject skillstatus;
    public TextMeshProUGUI skillNameTXT;
    public Slider skillDurationbar;

    public Transform skillUIParent;   // Panel ที่ใส่ LayoutGroup ไว้
    public GameObject keyUIPrefab;    // Prefab ของปุ่มที่เราสร้างไว้


    [Header("Skills")]
    public SkillCommand[] skills;
    private shoot shoot;

    private float skillStartTime;
    private float skillTotalDuration;

    [Header("sound")]

    public AudioSource skillAudioSource;
    public AudioClip changMode;
    public AudioClip keyInput;
    

    private void Start()
    {
        shoot = FindAnyObjectByType<shoot>();
        CreateUI();
    }

    void Update()
    {
        bool spaceHeld = Input.GetKey(KeyCode.Space);
        panel.SetActive(spaceHeld);
        SkillUI_NameAndCD();

        if (skillstatus.activeSelf) //UI SkillDuration
        {
            // เวลาใช้งานจริงไปแล้วกี่วินาที
            float timePassed = Time.time - skillStartTime;

            // คิดเป็นสัดส่วนของเวลาที่เหลือ (0 = หมดเวลา, 1 = ยังเต็มอยู่)
            float remainingFraction = (skillTotalDuration - timePassed) / skillTotalDuration;

            // กันค่าเกินขอบเขต 0–1
            remainingFraction = Mathf.Clamp01(remainingFraction);

            // อัพเดทค่าให้กับ slider
            skillDurationbar.value = remainingFraction;
        }


        if (spaceHeld) //เรียกใช้โหมการยิงต่างๆ
        {
            foreach (var skill in skills)
            {
                HandleSkill(skill);
            }
        }
    }

    void HandleSkill(SkillCommand skill)
    {
        // ถ้ายังอยู่ในคูลดาวน์ → กดไม่ได้
        if (Time.time < skill.cooldownEnd)
            return;

        if (skill.index < skill.sequence.Length)
        {
            if (Input.GetKeyDown(skill.sequence[skill.index]))
            {
                
                skill.uiElements[skill.index].color = Color.green;// กดถูกเปลี่ยนสี เป็นสีเขียว
                skill.index++;
                skillAudioSource.PlayOneShot(keyInput);//เล่นเสียงตอนกดถูก

                if (skill.index >= skill.sequence.Length)
                {
                    ActivateSkill(skill);
                    ResetUI(skill);
                    skill.index = 0;
                    skillAudioSource.PlayOneShot(changMode);
                }
            }
            else if (Input.anyKeyDown && !Input.GetKeyDown(skill.sequence[skill.index]))
            {
                // กดผิด → รีเซ็ต
                skill.index = 0;
                ResetUI(skill);
                
            }
        }
    }

    void ActivateSkill(SkillCommand skill)
    {
        Debug.Log($"🎉 ใช้สกิล {skill.skillName} สำเร็จ!");

        // เรียกใช้สกิลจาก shoot.cs
        if (shoot != null)
        {
            shoot.ActivateSkill(skill.skillName);
        }

        // เริ่มนับคูลดาวน์หลังจากสั่งใช้สกิล
        skill.cooldownEnd = Time.time + skill.cooldown;
        Debug.Log($"⏳ {skill.skillName} คูลดาวน์ {skill.cooldown} วิ");
    }

    public void StartCooldown(string skillName)
    {
        foreach (var skill in skills)
        {
            if (skill.skillName == skillName)
            {
                skill.cooldownEnd = Time.time + skill.cooldown;
                Debug.Log($"⏳ {skillName} เข้าสู่คูลดาวน์ {skill.cooldown} วิ");
                break;
            }
        }
    }

    private void SkillUI_NameAndCD()
    {
        string ALLseqText = "";
        //string Skname = "";
        foreach (var i in skills)
        {
            float cooldownRemaining = Mathf.Max(0f, i.cooldownEnd - Time.time);

            string cdText; //บอกระยะเวลาคูลดาว

            if (cooldownRemaining > 0)
            {
                cdText = "<color=red>" + cooldownRemaining.ToString("F1") + "s</color>";
            }
            else
            {
                cdText = "<color=green>Ready</color>";
            }

            
            ALLseqText += i.skillName +":"+ " (" + cdText + ")";
            ALLseqText += "\n";
            textSeq.text = ALLseqText;

        }
        //textSeq.text = ALLseqText;
    }

    public void UiUpdate(string skillname, bool active, float Duration = 0)
    {
        if (active)
        {
            skillstatus.SetActive(true);
            skillNameTXT.text = skillname;

            // เก็บข้อมูลตอนเริ่มใช้สกิล
            skillStartTime = Time.time;
            skillTotalDuration = Duration;

            // ตั้งค่าเริ่มต้นให้เต็มหลอด
            skillDurationbar.value = 1f;

            Debug.Log("UiUpdate ทำงาน+++");
        }
        else
        {
            skillstatus.SetActive(false);
            skillDurationbar.value = 1f;
        }
    }

    private void CreateUI()
    {
        foreach (var skill in skills)
        {
            // เคลียร์ uiElements เผื่อมีของเก่า
            skill.uiElements.Clear();

            foreach (var key in skill.sequence)
            {
                GameObject ui = Instantiate(keyUIPrefab, skillUIParent);
                var text = ui.GetComponentInChildren<TextMeshProUGUI>();
                text.text = key.ToString();

                skill.uiElements.Add(text);
            }
        }
    }

    void ResetUI(SkillCommand skill)
    {
        skill.index = 0;
        foreach (var ui in skill.uiElements)
        {
            ui.color = Color.white; // กลับเป็นสีปกติ
        }
    }
}

