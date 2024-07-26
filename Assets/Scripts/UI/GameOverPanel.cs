using Assets.SimpleLocalization.Scripts;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverPanel : MonoBehaviour
{
    public GameObject Board;
    public LocalizedTextTMP WinnerText;
    public GameAudio GameAudio;

    private Animator gameOverPanelAnimator;

    private void Awake()
    {
        gameOverPanelAnimator = GetComponent<Animator>();
    }

    private void Start()
    {
        if (ManagerHandler.Instance.dataManager.vsAI)
        {
            GameplayCanvasHandler.Instance.gameOverPnaelDifficulty.gameObject.SetActive(true);
            GameplayCanvasHandler.Instance.youWinPnaelDifficulty.gameObject.SetActive(true);
            GameplayCanvasHandler.Instance.gameOverHvsHDifficulty.gameObject.SetActive(true);
        }
        else
        {
            GameplayCanvasHandler.Instance.gameOverPnaelDifficulty.gameObject.SetActive(false);
            GameplayCanvasHandler.Instance.youWinPnaelDifficulty.gameObject.SetActive(false);
            GameplayCanvasHandler.Instance.gameOverHvsHDifficulty.gameObject.SetActive(false);
        }
    }

    public void SetWinnerText(PawnColor winnerPawnColor)
    {
        //Debug.Log("Winner pawn color: " + winnerPawnColor);

        string winner;

        if (winnerPawnColor == PawnColor.Black)
        {
            // winner = winnerPawnColor.ToString().ToUpper() + " WINS";
            winner = "BLACK WINS";
        }
        else
        {
            winner = "WHITE WINS";
        }

        WinnerText.LocalizationKey = winner;
        LanguageManager.OnVariableChanged();
    }

    public void DisableBoard()
    {
        Board.SetActive(false);
    }

    public void ReturnToMenu()
    {
        gameOverPanelAnimator.SetTrigger("ReturnToMenu");

    }

    public void LoadMenuScene()
    {
        AlwaysOnCanvas.Instance.AiMode = false;
        AlwaysOnCanvas.Instance.CheckPauseStatus = false;
        AlwaysOnCanvas.Instance.menuToggle = false;
        AlwaysOnCanvas.Instance.StartAnimateCoroutine(false);
        AlwaysOnCanvas.Instance.gameStarted = false;
        AudioManager.Instance.StopMusic();

        SceneManager.LoadScene("Menu", LoadSceneMode.Single);
    }

    public void FadeGameMusic()
    {
        //GameAudio.FadeGameMusic();
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}