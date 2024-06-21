using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;
using DG.Tweening;
using UnityEngine.UIElements;
using Photon.Pun;

public class TurnHandlerNetwork : MonoBehaviour
{
    public PhotonView photonView;
    public TextMeshProUGUI blackTimerText;
    public TextMeshProUGUI whiteTimerText;
    public PawnColor StartingPawnColor;
    public TurnTextChangerNetwork TurnTextChanger;
    public GameplayCanvasHandlerNetwork gameplayCanvasHandler;
    public AIPawnMover moveAi;
    public PawnColor turn;
    private int whitePawnCount;
    private int blackPawnCount;
    public bool isGameVsCPU;
    public CPUPlayerNetwork cpuPlayer;
    public GameObject boardPlayer;
    public GameObject starterTile;
    private AIPawnsGenerator pawnsGenerator;
    private AITilesGenerator tilesGenerate;
    public PawnMoverNetwork moves;
    public TileGetterNetwork tileGetter;
    public MoveCheckerNetwork moveChecker;
    private PawnMoveValidatorNetwork moveValidator;

    public List<GameObject> blackPawns = new();
    public List<GameObject> whitePawns = new();
    
    [SerializeField] private TimerNetwork _timer; 
    
    [field: SerializeField]
    public bool DoCountDown
    { get; private set; }
    [field: SerializeField]
    public float BlackTime { get; set; }
    [field: SerializeField]
    public float WhiteTime { get; set; }
    
    private void Awake()
    {
        //Debug.Log("black time"+blackTime)
        turn = StartingPawnColor;
        
        isGameVsCPU = ManagerHandler.Instance.dataManager.vsAI;
        BlackTime = GameRuleManagerNetwork.Instance.gameTime;
        WhiteTime = GameRuleManagerNetwork.Instance.gameTime;
        
        moveChecker = GetComponent<MoveCheckerNetwork>();
    }

    private void Start()
    {

        int boardSize = GetComponent<ITilesGenerator>().BoardSize;
        int pawnRows = GetComponent<PawnsGeneratorNetwork>().PawnRows;
        whitePawnCount = blackPawnCount = Mathf.CeilToInt(boardSize * pawnRows / 2f);
        cpuPlayer = GetComponent<CPUPlayerNetwork>();
    }

    public void SetTimerBool(bool toggle)
    {
        DoCountDown = toggle;
        _timer.TimerRunning = toggle;
    }
    
    private void Update()
    {
        if (DoCountDown) TimerDown();
    }

    private void TimerDown()
    {
        //if (turn == PawnColor.Black)
        //{
        //    blackTimerText.transform.DOScale(Vector3.zero, 0.5f);
        //    whiteTimerText.transform.DOScale(Vector3.one, 0.5f); 
        //}
        //else
        //{
        //    whiteTimerText.transform.DOScale(Vector3.zero, 0.5f);
        //    blackTimerText.transform.DOScale(Vector3.one, 0.5f);// Scale to 1
        //}
        // if (WhiteTime < -1 || BlackTime < -1) return;

        switch (turn)
        {
            case PawnColor.Black:
            {
                BlackTime -= Time.deltaTime;
                    UpdateTimerUI(blackTimerText, BlackTime);
                    if (BlackTime is <= 0 and > -1)
                {
                    EndGame(PawnColor.White);
                }

                break;
            }
            case PawnColor.White:
            {
                WhiteTime -= Time.deltaTime;
                UpdateTimerUI(whiteTimerText, WhiteTime);
                    if (WhiteTime is <= 0 and > -1)
                {
                    EndGame(PawnColor.Black);
                }

                break;
            }
        }
    }
    private void UpdateTimerUI(TextMeshProUGUI timerText, float timer)
    {
        if (timer < 0) timer = 0; // Clamp timer to zero\
        int minutes = Mathf.FloorToInt(timer / 60);
        int seconds = Mathf.FloorToInt(timer % 60);
        //Debug.Log(minutes);
        //Debug.Log(seconds);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    IEnumerator IsGameVsCpu()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        if (isGameVsCPU && turn == PawnColor.White)
        {
            moveAi.MovePawn();
            cpuPlayer.DoCPUMove();
        }
    }
    IEnumerator RandomSelectPawns()
    {
        yield return new WaitForSeconds(1);
        pawnsGenerator = boardPlayer.GetComponent<AIPawnsGenerator>();
        tilesGenerate=boardPlayer.GetComponent<AITilesGenerator>();
        int randomIndex = Random.Range(0, pawnsGenerator.pawnSelected.Count);
        moveAi.lastSelectedPawn= pawnsGenerator.pawnSelected[randomIndex];
        moveValidator.pawn = pawnsGenerator.pawnSelected[randomIndex];
        moveValidator.pawnToCapture = pawnsGenerator.pawnSelected[randomIndex];

        if (randomIndex == 0)
        {
            moveAi.lastSelectedTile = tilesGenerate.newList[3];
            moveValidator.targetTile = tilesGenerate.newList[3];
        }
        else if (randomIndex == 1)
        {

            moveAi.lastSelectedTile = tilesGenerate.newList[2];
            moveValidator.targetTile = tilesGenerate.newList[2];

        }
        else if (randomIndex == 2)
        {
            moveAi.lastSelectedTile = tilesGenerate.newList[1];
            moveValidator.targetTile = tilesGenerate.newList[1];
        }
        else
        {
            moveAi.lastSelectedTile = tilesGenerate.newList[0];
            moveValidator.targetTile = tilesGenerate.newList[0];
        }

    }

    public void NextTurn()
    {
        turn = turn == PawnColor.Black ? PawnColor.White : PawnColor.Black;
        //.............. Text changer..................//
       TurnTextChanger.ChangeTurnText(turn);
        if (isGameVsCPU && turn == PawnColor.White)
        {
            cpuPlayer.DoCPUMove();
        }
        else if (!isGameVsCPU || turn == PawnColor.Black)
        {
            CheckForfeit();
            // return;
        }
        //
        // if (!isGameVsCPU)
        // {
        //     CheckForfeit();
        // }
    }

    
    private void CheckForfeit()
    {
        bool hasAnyMoves = false;
        
        switch (turn)
        {
            case PawnColor.Black:
                hasAnyMoves = blackPawns.Any(t => moveChecker.PawnHasAnyMove(t));
                if (!hasAnyMoves) EndGame(PawnColor.White);
                break;
            
            case PawnColor.White:
                hasAnyMoves = whitePawns.Any(t => moveChecker.PawnHasAnyMove(t));
                if (!hasAnyMoves) EndGame(PawnColor.Black);
                break;
            
        }
    }
    
    public PawnColor GetTurn()
    {
        return turn;
    }

    public void DecrementPawnCount(GameObject pawn)
    {
        var pawnColor = pawn.GetComponent<IPawnProperties>().PawnColor;
        if (pawnColor == PawnColor.Black)
            --whitePawnCount;
        else
            --blackPawnCount;
        CheckVictory();
    }

    private void CheckVictory()
    {
        if (whitePawnCount == 0)
            EndGame(PawnColor.White);
        else if (blackPawnCount == 0)
            EndGame(PawnColor.Black);
    }

    private void EndGame(PawnColor winnerPawnColor)
    {
        SetTimerBool(false);  
        _timer.PauseTimer(true);
        _timer.DisplayTimeInPanel();
        gameplayCanvasHandler.DisplayDifficultyLevel(ManagerHandler.Instance.dataManager.Difficulty);
        if (!ManagerHandler.Instance.dataManager.vsAI)
        {
          //  gameplayCanvasHandler.HumanVsHumanGameOverPanel.gameObject.SetActive(true);
           // gameplayCanvasHandler.GameOverPanel.SetWinnerText(winnerPawnColor);

            //GameOverPanel.SetWinnerText(winnerPawnColor);
        }
        if (winnerPawnColor == PawnColor.Black)
        {
            // Show win panel for Black player and game over panel for White player
            photonView.RPC(nameof(ShowWinPanelBlack), RpcTarget.AllBuffered, (int)winnerPawnColor);
        }
        else
        {
            // Show game over panel for Black player and win panel for White player
            photonView.RPC(nameof(ShowWinPanelWhite), RpcTarget.AllBuffered, (int)winnerPawnColor);
        }

    }


    [PunRPC]
    public void ShowWinPanelBlack(int isWinner)
    {
        var _isWinner = (PawnColor)isWinner;
        // Check the local player color and show the appropriate panels
        if (_isWinner == PawnColor.Black)
        {
            Debug.Log("Black Turn");
            gameplayCanvasHandler.YouWin.gameObject.SetActive(true);
        }
        else
        {
            Debug.Log("Game Over");
            gameplayCanvasHandler.GameOver.gameObject.SetActive(true);
        }
    }

    [PunRPC]
    public void ShowWinPanelWhite(int isWinner)
    {
        // Check the local player color and show the appropriate panels
        var _isWinner = (PawnColor)isWinner;
        if (_isWinner == PawnColor.White)
        {
            Debug.Log("White Turn");
            gameplayCanvasHandler.YouWin.gameObject.SetActive(true);
        }
        else
        {
            Debug.Log("Game Over");
            gameplayCanvasHandler.GameOver.gameObject.SetActive(true);
        }
    }

    public void Forfeit()
    {
        if (turn == PawnColor.Black)
            EndGame(PawnColor.White);
        else if (turn == PawnColor.White)
            EndGame(PawnColor.Black);
    }
}