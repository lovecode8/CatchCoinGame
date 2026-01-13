using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public GameObject winPanel; // 胜利面板对象

    private static GameManager instance;

    public static GameManager Instance => instance;

    private int coinCount;

    public Text _coinText;

    private void Awake()
    {
        instance = this;
    }

    void Update()
    {
        
    }

    public void AddCoin()
    {
        coinCount++;
        _coinText.text = $"抓取数量：{coinCount}";

        if(coinCount >= 10)
        {
            winPanel.SetActive(true);
        }
    }

    // 退出游戏的方法
    public void QuitGame()
    {
        SceneManager.LoadScene("Login");
    }
}
