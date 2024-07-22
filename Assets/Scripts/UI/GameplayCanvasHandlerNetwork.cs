using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Assets.SimpleLocalization.Scripts;
using Photon.Pun;

public class GameplayCanvasHandlerNetwork : MonoBehaviour
{

    private PhotonView photonView;
   
    [Header("ScoreTexts")]
    public LocalizedTextTMP scoreTextPausePanel;
    public LocalizedTextTMP scoreTextGameOverPanel;
    public LocalizedTextTMP scoreTextYouWinPanel;
    public LocalizedTextTMP scoreTextConnectionTimeoOutPanel;

    public LocalizedTextTMP scoreTextPlayer1PlayerVsPlayerPausePanel;
    public LocalizedTextTMP scoreTextPlayer1VsPlayerGameOverPausePanel;
    public LocalizedTextTMP scoreTextPlayer1VsPlayerYouWinPausePanel;

    public LocalizedTextTMP scoreTextPlayer2PlayerVsPlayerPausePanel;
    public LocalizedTextTMP scoreTextPlayer2VsPlayerGameOverPausePanel;
    public LocalizedTextTMP scoreTextPlayer2VsPlayerYouWinPausePanel;

    [Header("Points")]
    public LocalizedTextTMP player0Points;
    public LocalizedTextTMP player1Points;


    public GameOverPanelNetwork GameOverPanel;
    public GameOverPanelNetwork HumanVsHumanGameOverPanel;
    public GameOverPanelNetwork YouWinPanel;
    public GameObject GameOver;
    public GameObject YouWin;
    public GameObject pausePanel;
    public GameObject pausePanelForClient;
    public TimerNetwork timer;

    [Header("DifficultyLEvelText")]
    public TextMeshProUGUI difficultyLevelYouWinPanel;
    public TextMeshProUGUI difficultyLevelPausePanelPanel;
    public TextMeshProUGUI difficultyLevelHvhPanel;
    public TextMeshProUGUI difficultyLevelGameOverPanel;

    [Header("DifficultyGameObjects")]
    public GameObject pausePanelDifficulty;
    public GameObject youWinPnaelDifficulty;
    public GameObject gameOverPnaelDifficulty;
    public GameObject gameOverHvsHDifficulty;


    public static GameplayCanvasHandlerNetwork Instance;

    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        photonView=GetComponent<PhotonView>();
    }

    public void pauseGame()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            // Call the RPC to show the master pause panel on all clients

            ShowMasterPausePanel();
        }
        else
        {
            ShowClientPausePanel();
        }

        //DisplayDifficultyLevel(ManagerHandler.Instance.dataManager.Difficulty);
        //pausePanel.SetActive(true);
        //timer.DisplayTimeInPanel();
        //timer.PauseTimer(true);
        //Time.timeScale = 0;
    }
    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        //Time.timeScale = 1;
    }

   
    void ShowMasterPausePanel()
    {
        // Show the pause panel for the master client
        // e.g., masterPausePanel.SetActive(true);
        Debug.Log("Showing pause panel for master client");
        pausePanel.gameObject.SetActive(true);

        //.......................
        DisplayDifficultyLevel(ManagerHandler.Instance.dataManager.Difficulty);
        //pausePanel.SetActive(true);
        timer.DisplayTimeInPanel();
        timer.PauseTimer(true);
        Time.timeScale = 0;


    }

   
    void ShowClientPausePanel()
    {
        // Show the pause panel for other clients
        // e.g., clientPausePanel.SetActive(true);
        Debug.Log("Showing pause panel for client");
        pausePanelForClient.gameObject.SetActive(true);
        Debug.Log("Showing pause panel for master client");
        pausePanel.gameObject.SetActive(true);

        //.......................
        DisplayDifficultyLevel(ManagerHandler.Instance.dataManager.Difficulty);
        //pausePanel.SetActive(true);
        timer.DisplayTimeInPanel();
        timer.PauseTimer(true);
        Time.timeScale = 0;

    }

    public void ReloadGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1;
    }

    public void DisplayDifficultyLevel(int diff)
    {
       // diff = ManagerHandler.Instance.dataManager.Difficulty;
        switch (diff)
        {
            case 1:
                difficultyLevelYouWinPanel.text = "Beginner";
                difficultyLevelGameOverPanel.text = "Beginner";
                difficultyLevelPausePanelPanel.text = "Beginner";
                difficultyLevelHvhPanel.text = "Beginner";
                break;
            case 2:
                difficultyLevelYouWinPanel.text = "Intermediate";
                difficultyLevelGameOverPanel.text = "Intermediate";
                difficultyLevelPausePanelPanel.text = "Intermediate";
                difficultyLevelHvhPanel.text = "Intermediate";
                break;
            case 3:
                difficultyLevelYouWinPanel.text = "Grandmaster";
                difficultyLevelGameOverPanel.text = "Grandmaster";
                difficultyLevelPausePanelPanel.text = "Grandmaster";
                difficultyLevelHvhPanel.text = "Grandmaster";
                break;
        }
        //difficultyLevelYouWinPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();
        //difficultyLevelGameOverPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();
        //difficultyLevelPausePanelPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();
        //difficultyLevelHvhPanel.text = ManagerHandler.Instance.dataManager.Difficulty.ToString();

    }
}
