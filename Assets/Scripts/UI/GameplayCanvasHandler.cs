using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameplayCanvasHandler : MonoBehaviour
{
    public GameOverPanel GameOverPanel;
    public GameOverPanel HumanVsHumanGameOverPanel;
    public GameOverPanel YouWinPanel;
    public GameObject pausePanel;

<<<<<<< Updated upstream
    
    public void PauseGame()
=======
    public static GameplayCanvasHandler Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void pauseGame()
>>>>>>> Stashed changes
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0;
    }
    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1;
    }
    public void ReloadGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
    }

    public void DisplayTime()
    {

    }
}
