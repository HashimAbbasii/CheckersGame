using UnityEngine;

public class CPUPlayer : MonoBehaviour
{
    public MoveTreeBuilder MoveTreeBuilder;

    public AIPawnMover AipawnMover;
    private TileGetter tileGetter;
    private TurnHandler turnHandler;

    private void Start()
    {
        AipawnMover=AipawnMover.GetComponent<AIPawnMover>();
        tileGetter = GetComponent<TileGetter>();
        turnHandler = GetComponent<TurnHandler>();
    }

    public void DoPlayerMove(Move move)
    {
        MoveTreeBuilder.DoPlayerMove(move);
    }

    private bool _firstTurnAI = true;

    public void DoCPUMove()
    {
        if (_firstTurnAI)
        {
            FirstAiMove();
            _firstTurnAI = false;
        }
        else
        {
            if (MoveTreeBuilder.HasNextMove())
            {
                ChooseAndDoMove();
            }
            else
            {
                turnHandler.Forfeit();
            }
        }
    }
    private void FirstAiMove()
    {
        var fromTileIndex = new TileIndex(5, 5);
        var toTileIndex = new TileIndex(4, 4);

        var fromTileClickDetector = tileGetter.GetTile(fromTileIndex).GetComponent<TileClickDetector>();
        var toTileClickDetector = tileGetter.GetTile(toTileIndex).GetComponent<TileClickDetector>();
      //  var aiPawn = fromAITile.GetComponentInChildren<AIPawnProperties>();
        //aiPawn.gameObject.transform.SetParent(toAITile.transform);
        
        AipawnMover.SetparentForBegginer();

        fromTileClickDetector.ClickTile();
        toTileClickDetector.ClickTile();


    }

    private void ChooseAndDoMove()
    {
        Move move = MoveTreeBuilder.ChooseNextCPUMove();
        var fromTileClickDetector = tileGetter.GetTile(move.From).GetComponent<TileClickDetector>();
        var toTileClickDetector = tileGetter.GetTile(move.To).GetComponent<TileClickDetector>();
        fromTileClickDetector.ClickTile();
        toTileClickDetector.ClickTile();
    }
}