using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    public GameObject winPanel; // 胜利面板对象

    void Update()
    {
        // 如果已收集的金币数量达到 10，显示胜利面板
        if (Coin.coinCount == 10)
        {
            winPanel.SetActive(true); // 显示胜利面板
        }
    }

    // 退出游戏的方法
    public void QuitGame()
    {
        Application.Quit(); // 退出游戏
    }
}
