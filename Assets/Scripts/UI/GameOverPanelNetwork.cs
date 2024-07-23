using Assets.SimpleLocalization.Scripts;
using Photon.Pun;
using Photon.Pun.Demo.PunBasics;
using Photon.Realtime;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverPanelNetwork : MonoBehaviourPunCallbacks
{
    public GameObject Board;
    public TextMeshProUGUI WinnerText;
    public GameAudio GameAudio;

    private Animator gameOverPanelAnimator;

    private void Awake()
    {
        gameOverPanelAnimator = GetComponent<Animator>();
    }

    public void GoToMainMenu()     // delete the Backgammon scene and show the Lobby scene main menu
    {
        StartCoroutine(DelayedGoToMainMenu());
    }

    private IEnumerator DelayedGoToMainMenu()
    {

        PhotonNetwork.Disconnect();

        while (PhotonNetwork.IsConnected)
        {
            yield return null;
        }
        GameRuleManagerNetwork.Instance.SetBool(false, false, false, false);
        Debug.Log("Disconnected from Photon. Proceeding to load main scene.");
        // MyGameManager.AiMode = false;
        //GameController.GameOver = false;
        //GameController.dragEnable = false;
        //Pawn.InitializePawn();
        //if (MyGameManager.Instance)
        //{
        //   // MyGameManager.Instance.botDifficulty = Difficulty.None;
        //}

        //  SoundManager.GetSoundEffect(4, 0.25f);

        yield return new WaitForSeconds(1.2f);

        //LobbyManager.Instance.RemoveNetworkParts();
       // SceneShiftPanel();
        SceneManager.LoadScene(0);
    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.Log("Disconnected from Photon: " + cause);
        // Optionally handle disconnection logic here
    }
    public void SceneShiftPanel()
    {
        StartCoroutine(MenuMangerPanel());
    }

    IEnumerator MenuMangerPanel()
    {
        yield return null;
        SceneManager.LoadScene(0);
      //  LobbyManager.Instance.SwitchMenuView(true, false, false, false, false);
    }



    public void SceneShift()
    {
        PhotonNetwork.LoadLevel(0);
    }

    public void SetWinnerText(PawnColor winnerPawnColor)
    {
        //Debug.Log("Winner pawn color: " + winnerPawnColor);
        WinnerText.text = winnerPawnColor.ToString().ToUpper() + " WINS";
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
        AlwaysOnCanvas.Instance.menuToggle = false;
        AlwaysOnCanvas.Instance.StartAnimateCoroutine(false);
        AlwaysOnCanvas.Instance.gameStarted = false; 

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