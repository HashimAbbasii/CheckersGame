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

        // If the game is vs CPU and black starts, trigger the CPU's first move
        if (isGameVsCPU && turn == PawnColor.Black)
        {
            moveAi.MovePawn();   
            cpuPlayer.DoCPUMove();
        }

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