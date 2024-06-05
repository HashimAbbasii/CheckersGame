using UnityEngine;

public class CPUPlayerNetwork : MonoBehaviour
{
    public MoveTreeBuilder MoveTreeBuilder;

    private TileGetterNetwork tileGetter;
    private TurnHandlerNetwork turnHandler;

    private void Start()
    {
        tileGetter = GetComponent<TileGetterNetwork>();
        turnHandler = GetComponent<TurnHandlerNetwork>();
    }

    public void DoPlayerMove(Move move)
    {
        MoveTreeBuilder.DoPlayerMove(move);
    }

    public void DoCPUMove()
    {
        if (MoveTreeBuilder.HasNextMove())
            ChooseAndDoMove();
        else
            turnHandler.Forfeit();
    }

    private void ChooseAndDoMove()
    {
        Move move = MoveTreeBuilder.ChooseNextCPUMove();
        var fromTileClickDetector = tileGetter.GetTile(move.From).GetComponent<TileClickDetectorNetwork>();
        var toTileClickDetector = tileGetter.GetTile(move.To).GetComponent<TileClickDetectorNetwork>();
        fromTileClickDetector.ClickTile();
        toTileClickDetector.ClickTile();
    }
}