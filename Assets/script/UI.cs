using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI : MonoBehaviour
{
    [Header("player HPbar")]
    public TextMeshProUGUI modeName;
    public TextMeshProUGUI AmmoCount;

    [Header("GameLog")] 
    public TextMeshProUGUI Gamelog;
    private List<string> GameLogList = new List<string>();
    private int maxLogCount = 4;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
   
    }

    public void UIupdate(string name, float ammo, float maxAmmo)
    {
        modeName.text = name;
        AmmoCount.text = ammo.ToString() + " / " + maxAmmo.ToString();
    }

    public void gameLogUpdateData(string name, float amount)
    {
        string message = name + " " + amount.ToString();
        GameLogList.Add(message);

        if (GameLogList.Count > maxLogCount)
        {
            GameLogList.RemoveAt(0);
        }

        gameLogUpdateUI();

    }

    public void gameLogUpdateUI()
    {
        Gamelog.text = string.Join("\n", GameLogList);
    }
}
