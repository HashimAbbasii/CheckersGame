using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameplayCanvasHandler : MonoBehaviour
{
    public GameOverPanel GameOverPanel;
    public GameOverPanel HumanVsHumanGameOverPanel;
    public GameOverPanel YouWinPanel;
    public GameObject pausePanel;
    public Timer timer;

    [Header("DifficultyLEvelText")]
    public TextMeshProUGUI difficultyLevelYouWinPanel;
    public TextMeshProUGUI difficultyLevelPausePanelPanel;
    public TextMeshProUGUI difficultyLevelHvhPanel;
    public TextMeshProUGUI difficultyLevelGameOverPanel;

    public static GameplayCanvasHandler Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void pauseGame()
    {
        pausePanel.SetActive(true);
        timer.DisplayTimeInPanel();
        timer.PauseTimer(true);
        //Time.timeScale = 0;
    }
    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        //Time.timeScale = 1;
    }
    public void ReloadGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
    }

    public void DisplayDifficultyLevel()
    {
        difficultyLevelYouWinPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();
        difficultyLevelGameOverPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();
        difficultyLevelPausePanelPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();
        difficultyLevelHvhPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();


    }
}
