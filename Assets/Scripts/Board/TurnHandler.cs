using System.Collections;
using UnityEngine;

public class TurnHandler : MonoBehaviour
{
    public PawnColor StartingPawnColor;
    public TurnTextChanger TurnTextChanger;
    public GameOverPanel GameOverPanel;
    public  PawnMover moveAi;
    private PawnColor turn;
    private int whitePawnCount;
    private int blackPawnCount;
    public  bool isGameVsCPU;
    public CPUPlayer cpuPlayer;
    public GameObject boardPlayer;
    public GameObject starterTile;
    private PawnsGenerator pawnsGenerator;
    private TilesGenerator tilesGenerate;
    public PawnMover moves;
    private void Awake()
    {
        //turn = StartingPawnColor;
        turn = PawnColor.Black;
        //turn = StartingPawnColor;
        isGameVsCPU = ManagerHandler.Instance.dataManager.vsAI;
    }

    private void Start()
    {
       
        //moveAi = moveAi.GetComponent<PawnMover>();
        int boardSize = GetComponent<ITilesGenerator>().BoardSize;
        
        int pawnRows = GetComponent<PawnsGenerator>().PawnRows;
        whitePawnCount = blackPawnCount = Mathf.CeilToInt(boardSize * pawnRows / 2f);
        cpuPlayer = GetComponent<CPUPlayer>();
        boardPlayer = GameObject.Find("Board");
        moveAi=boardPlayer.GetComponent<PawnMover>();
        TurnTextChanger.ChangeTurnText(turn); // Update turn text to reflect the initial turn
        StartCoroutine(RandomSelectPawns());
         StartCoroutine(IsGameVsCpu());
        //// If the game is vs CPU and black starts, trigger the CPU's first move
        //if (isGameVsCPU && turn == PawnColor.Black)
        //{
        //    moveAi.MovePawn();   
        //    cpuPlayer.DoCPUMove();
        //}

    }

    IEnumerator IsGameVsCpu()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        if (isGameVsCPU && turn == PawnColor.Black)
        {
            moveAi.MovePawn();
            cpuPlayer.DoCPUMove();
        }
    }
    IEnumerator RandomSelectPawns()
    {
        yield return new WaitForSeconds(1);
        pawnsGenerator = boardPlayer.GetComponent<PawnsGenerator>();
        tilesGenerate=boardPlayer.GetComponent<TilesGenerator>();
        int randomIndex = Random.Range(0, pawnsGenerator.pawnSelected.Count);
        moveAi.lastClickedPawn= pawnsGenerator.pawnSelected[randomIndex];

        if (randomIndex == 0)
        {
            moveAi.lastClickedTile = tilesGenerate.newList[3];
        }
        else if (randomIndex == 1)
        {

            moveAi.lastClickedTile = tilesGenerate.newList[2];

        }
        else if (randomIndex == 2)
        {
            moveAi.lastClickedTile = tilesGenerate.newList[1];
        }
        else
        {
            moveAi.lastClickedTile = tilesGenerate.newList[0];
        }

       // int getPawn=
    }

    public void NextTurn()
    {
        turn = turn == PawnColor.White ? PawnColor.Black : PawnColor.White;
        TurnTextChanger.ChangeTurnText(turn);
        if (isGameVsCPU && turn == PawnColor.Black)
            cpuPlayer.DoCPUMove();
    }

    public PawnColor GetTurn()
    {
        return turn;
    }

    public void DecrementPawnCount(GameObject pawn)
    {
        var pawnColor = pawn.GetComponent<IPawnProperties>().PawnColor;
        if (pawnColor == PawnColor.White)
            --whitePawnCount;
        else
            --blackPawnCount;
        CheckVictory();
    }

    private void CheckVictory()
    {
        if (whitePawnCount == 0)
            EndGame(PawnColor.Black);
        else if (blackPawnCount == 0)
            EndGame(PawnColor.White);
    }

    private void EndGame(PawnColor winnerPawnColor)
    {
        GameOverPanel.gameObject.SetActive(true);
        GameOverPanel.SetWinnerText(winnerPawnColor);
    }

    public void Forfeit()
    {
        if (turn == PawnColor.White)
            EndGame(PawnColor.Black);
        else if (turn == PawnColor.Black)
            EndGame(PawnColor.White);
    }
}