using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Assets.SimpleLocalization.Scripts;

public class GameplayCanvasHandler : MonoBehaviour
{
    [Header("ScoreTexts")]
    public LocalizedTextTMP scoreTextPausePanel;
    public LocalizedTextTMP scoreTextGameOverPanel;
    public LocalizedTextTMP scoreTextYouWinPanel;

    public LocalizedTextTMP scoreTextPlayer1PlayerVsPlayerPausePanel;
    public LocalizedTextTMP scoreTextPlayer1VsPlayerGameOverPausePanel;
    public LocalizedTextTMP scoreTextPlayer1VsPlayerYouWinPausePanel;

    public LocalizedTextTMP scoreTextPlayer2PlayerVsPlayerPausePanel;
    public LocalizedTextTMP scoreTextPlayer2VsPlayerGameOverPausePanel;
    public LocalizedTextTMP scoreTextPlayer2VsPlayerYouWinPausePanel;


    [Header("Points")]
    public LocalizedTextTMP player0Points;
    public LocalizedTextTMP player1Points;




    [Header("Panels")]
    public GameOverPanel GameOverPanel;
    public GameOverPanel HumanVsHumanGameOverPanel;
    public GameOverPanel YouWinPanel;
    public GameObject pausePanel;
    public Timer timer;

    [Header("DifficultyLEvelText")]
    public LocalizedTextTMP difficultyLevelYouWinPanel;
    public LocalizedTextTMP difficultyLevelPausePanelPanel;
    public LocalizedTextTMP difficultyLevelHvhPanel;
    public LocalizedTextTMP difficultyLevelGameOverPanel;

    [Header("DifficultyGameObjects")]
    public GameObject pausePanelDifficulty;
    public GameObject youWinPnaelDifficulty;
    public GameObject gameOverPnaelDifficulty;
    public GameObject gameOverHvsHDifficulty;


    public static GameplayCanvasHandler Instance;

    private void Awake()
    {
        Instance = this;
    }

    public void pauseGame()
    {
        if(ManagerHandler.Instance.dataManager.vsAI)
        {
            Debug.Log("pause panel");
            pausePanelDifficulty.gameObject.SetActive(true);
            DisplayDifficultyLevel(ManagerHandler.Instance.dataManager.Difficulty);

        }
        else
        {
            pausePanelDifficulty.gameObject.SetActive(false);
        }
        
        
        pausePanel.SetActive(true);
        timer.DisplayTimeInPanel();
        timer.PauseTimer(true);
        //Time.timeScale = 0;
    }
    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        timer.PauseTimer(false);
        //Time.timeScale = 1;
    }
    public void ReloadGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
    }

    public void DisplayDifficultyLevel(int diff)
    {
        // diff = ManagerHandler.Instance.dataManager.Difficulty;
        Debug.Log($"DisplayDifficultyLevel called with diff: {diff}");
        Debug.Log($"difficultyLevelYouWinPanel: {difficultyLevelYouWinPanel}");
        Debug.Log($"difficultyLevelPausePanelPanel: {difficultyLevelPausePanelPanel}");
        Debug.Log($"difficultyLevelHvhPanel: {difficultyLevelHvhPanel}");
        Debug.Log($"difficultyLevelGameOverPanel: {difficultyLevelGameOverPanel}");
        switch (diff)
        {
            case 1:
                difficultyLevelYouWinPanel.LocalizationKey = "MainMenu.Beginner";
                LanguageManager.OnVariableChanged();
                
                difficultyLevelGameOverPanel.LocalizationKey = "MainMenu.Beginner";
                LanguageManager.OnVariableChanged();

                difficultyLevelPausePanelPanel.LocalizationKey = "MainMenu.Beginner";
                LanguageManager.OnVariableChanged();

                difficultyLevelHvhPanel.LocalizationKey = "MainMenu.Beginner";
                LanguageManager.OnVariableChanged();
                break;
            case 2:
                difficultyLevelYouWinPanel.LocalizationKey = "MainMenu.Intermediate";
                LanguageManager.OnVariableChanged();

                difficultyLevelGameOverPanel.LocalizationKey = "MainMenu.Intermediate";
                LanguageManager.OnVariableChanged();

                difficultyLevelPausePanelPanel.LocalizationKey = "MainMenu.Intermediate";
                LanguageManager.OnVariableChanged();

                difficultyLevelHvhPanel.LocalizationKey = "MainMenu.Intermediate";
                LanguageManager.OnVariableChanged();
                break;
            case 3:
                difficultyLevelYouWinPanel.LocalizationKey = "MainMenu.Grandmaster";
                LanguageManager.OnVariableChanged();

                difficultyLevelGameOverPanel.LocalizationKey = "MainMenu.Grandmaster";
                LanguageManager.OnVariableChanged();

                difficultyLevelPausePanelPanel.LocalizationKey = "MainMenu.Grandmaster";
                LanguageManager.OnVariableChanged();

                difficultyLevelHvhPanel.LocalizationKey = "MainMenu.Grandmaster";
                LanguageManager.OnVariableChanged();
                break;
        }
        //difficultyLevelYouWinPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();
        //difficultyLevelGameOverPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();
        //difficultyLevelPausePanelPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();
        //difficultyLevelHvhPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();

    }
}
