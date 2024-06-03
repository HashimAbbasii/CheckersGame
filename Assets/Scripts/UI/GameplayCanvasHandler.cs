using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameplayCanvasHandler : MonoBehaviour
{
    public GameOverPanel GameOverPanel;
    public GameOverPanel HumanVsHumanGameOverPanel;
    public GameOverPanel YouWinPanel;
    public GameObject pausePanel;

    void Start()
    {
        
    }

    public void pauseGame()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0;
    }
    public void resumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1;
    }
}
