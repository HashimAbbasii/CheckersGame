using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class TurnHandler : MonoBehaviour
{
    public PawnColor StartingPawnColor;
    public TurnTextChanger TurnTextChanger;
    public GameplayCanvasHandler gameplayCanvasHandler;
    public AIPawnMover moveAi;
    private PawnColor turn;
    public int whitePawnCount;
    public int blackPawnCount;
    public bool isGameVsCPU;
    public CPUPlayer cpuPlayer;
    public GameObject boardPlayer;
    public GameObject starterTile;
    private AIPawnsGenerator pawnsGenerator;
    private AITilesGenerator tilesGenerate;
    public PawnMover moves;
    public TileGetter tileGetter;
    public MoveChecker moveChecker;
    private PawnMoveValidator moveValidator;

    public List<GameObject> blackPawns = new();
    public List<GameObject> whitePawns = new();

    [SerializeField] private Timer _timer;

    [field: SerializeField]
    public bool DoCountDown
    { get; private set; }
    [field: SerializeField]
    public float BlackTime { get; set; }
    [field: SerializeField]
    public float WhiteTime { get; set; }

    private void Awake()
    {

        if (DataManager.Instance.currentMode == GameMode.WhiteMode)
        {

          turn = PawnColor.White;

        }

        else if (DataManager.Instance.currentMode == GameMode.WhiteMode)
        {

            turn = PawnColor.Black;

        }

        isGameVsCPU = ManagerHandler.Instance.dataManager.vsAI;
        BlackTime = GameRuleManager.Instance.gameTime;
        WhiteTime = GameRuleManager.Instance.gameTime;

        moveChecker = GetComponent<MoveChecker>();
    }

    private void Start()
    {
        TurnTextChanger.TextAnimate();
       // FirstTextAnimate = true;

        int boardSize = GetComponent<ITilesGenerator>().BoardSize;
        int pawnRows = GetComponent<PawnsGenerator>().PawnRows;
        whitePawnCount = blackPawnCount = Mathf.CeilToInt(boardSize * pawnRows / 2f);
        cpuPlayer = GetComponent<CPUPlayer>();

        StartCoroutine(IsGameVsCpu());
    }

    //[ContextMenu("Test")]
    //public void Test()
    //{
    //    StartCoroutine(IsGameVsCpu());
    //}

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
        // if (WhiteTime < -1 || BlackTime < -1) return;

        switch (turn)
        {
            case PawnColor.Black:
                {
                    BlackTime -= Time.deltaTime;
                    if (BlackTime is <= 0 and > -1)
                    {
                        EndGame(PawnColor.White);
                    }

                    break;
                }
            case PawnColor.White:
                {
                    WhiteTime -= Time.deltaTime;
                    if (WhiteTime is <= 0 and > -1)
                    {
                        EndGame(PawnColor.Black);
                    }

                    break;
                }
        }
    }

    IEnumerator IsGameVsCpu()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        if (isGameVsCPU && turn == PawnColor.White)
        {
            //moveAi.MovePawn();
            cpuPlayer.DoCPUMove();
        }
    }
    IEnumerator RandomSelectPawns()
    {
        yield return new WaitForSeconds(1);
        pawnsGenerator = boardPlayer.GetComponent<AIPawnsGenerator>();
        tilesGenerate = boardPlayer.GetComponent<AITilesGenerator>();
        int randomIndex = Random.Range(0, pawnsGenerator.pawnSelected.Count);
        moveAi.lastSelectedPawn = pawnsGenerator.pawnSelected[randomIndex];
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
    public bool FirstTextAnimate = false;
    public void NextTurn()
    {
        turn = turn == PawnColor.Black ? PawnColor.White : PawnColor.Black;

       
        

         
        
       
       
            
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

        if (!ManagerHandler.Instance.dataManager.vsAI)
        {
            gameplayCanvasHandler.HumanVsHumanGameOverPanel.gameObject.SetActive(true);
            gameplayCanvasHandler.GameOverPanel.SetWinnerText(winnerPawnColor);

            //GameOverPanel.SetWinnerText(winnerPawnColor);
        }

        else if (winnerPawnColor == PawnColor.Black)
        {
            gameplayCanvasHandler.DisplayDifficultyLevel(ManagerHandler.Instance.dataManager.Difficulty);
            gameplayCanvasHandler.YouWinPanel.gameObject.SetActive(true);
        }

        else
        {
            gameplayCanvasHandler.DisplayDifficultyLevel(ManagerHandler.Instance.dataManager.Difficulty);
            gameplayCanvasHandler.GameOverPanel.gameObject.SetActive(true);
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



//........................Testing Purpose.........................//


