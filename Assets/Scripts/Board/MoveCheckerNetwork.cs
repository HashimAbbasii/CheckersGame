using System.Collections.Generic;
using UnityEngine;

public class MoveCheckerNetwork : MonoBehaviour
{
    private LinkedList<GameObject> whitePawns = new LinkedList<GameObject>();
    private LinkedList<GameObject> blackPawns = new LinkedList<GameObject>();
    private int boardSize;
    private PawnMoveValidatorNetwork pawnMoveValidator;
    private TileGetterNetwork tileGetter;
    private GameObject pawnToCheck;

    private void Awake()
    {
        boardSize = GetComponent<ITilesGenerator>().BoardSize;
        pawnMoveValidator = GetComponent<PawnMoveValidatorNetwork>();
        tileGetter = GetComponent<TileGetterNetwork>();
    }

    private void Start()
    {
        var pawnsProperties = GetComponentsInChildren<IPawnProperties>();
        foreach (var element in pawnsProperties)
        {
            if (element.PawnColor == PawnColor.Black)
                whitePawns.AddLast(element.gameObject);
            else
                blackPawns.AddLast(element.gameObject);
        }
    }

    public bool PawnsHaveCapturingMove(PawnColor pawnsColor)
    {
        var pawnsToCheck = pawnsColor == PawnColor.Black ? GameRuleManagerNetwork.Instance.networkScriptHandler.turnHandlerNetwork.whitePawns : GameRuleManagerNetwork.Instance.networkScriptHandler.turnHandlerNetwork.blackPawns;

        foreach (var pawn in pawnsToCheck)
        {
            if (pawn == null || !pawn.activeInHierarchy)
                continue;
            if (PawnHasCapturingMove(pawn, true))
                return true;
        }

        return false;
    }

    public bool PawnHasCapturingMove(GameObject pawn, bool fromLoop = false)
    {
       
        pawnToCheck = pawn;
        TileIndex checkingDirectionInIndex = new TileIndex(1, 1);

        if (HasCapturingMoveOnDiagonal(checkingDirectionInIndex, fromLoop))
        {
            //Debug.Log("has captured on diagonal 0");
            return true;

        }

        checkingDirectionInIndex = new TileIndex(-1, 1);
        if (HasCapturingMoveOnDiagonal(checkingDirectionInIndex, fromLoop))
        {
            //Debug.Log("has captured on diagonal 1");
            return true;

        }

        return false;
    }

    private bool HasCapturingMoveOnDiagonal(TileIndex checkingDirectionInIndex, bool fromLoop = false)
    {
        var tileIndex = GetFirstTileIndexToCheck(checkingDirectionInIndex);

        for (var tileIndexToCheck = GetFirstTileIndexToCheck(checkingDirectionInIndex);
            IsIndexValid(tileIndexToCheck);
            tileIndexToCheck += checkingDirectionInIndex)
        {
            var tileToCheck = tileGetter.GetTile(tileIndexToCheck);

            if (pawnMoveValidator.IsCapturingMove(pawnToCheck, tileToCheck, true))
            {
                return true;
            }
        }

        return false;
    }

    private TileIndex GetFirstTileIndexToCheck(TileIndex checkingDirectionInIndex)
    {
        var firstTileIndexToCheck = pawnToCheck.GetComponent<IPawnProperties>().GetTileIndex();

        while (IsIndexValid(firstTileIndexToCheck - checkingDirectionInIndex))
        {
            firstTileIndexToCheck -= checkingDirectionInIndex;
        }

        return firstTileIndexToCheck;
    }

    private bool IsIndexValid(TileIndex tileIndex)
    {
        //Debug.Log(tileIndex.Column);
        //Debug.Log(tileIndex.Row);
        //Debug.Log(boardSize);

        return tileIndex.Column >= 0 && tileIndex.Column < boardSize && tileIndex.Row >= 0 && tileIndex.Row < boardSize;
    }

    
    public bool PawnHasAnyMove(GameObject pawn)
    {
        pawnToCheck = pawn;
        return PawnHasCapturingMove(pawn) || PawnHasNoncapturingMove();
    }

    private bool PawnHasNoncapturingMove()
    {
        TileIndex checkingDirectionInIndex = new TileIndex(1, 1);
        if (HasNoncapturingMoveOnDiagonal(checkingDirectionInIndex))
        {
            return true;
        }
        checkingDirectionInIndex = new TileIndex(-1, 1);
        if (HasNoncapturingMoveOnDiagonal(checkingDirectionInIndex))
        {
            return true;
        }

        return false;
    }

    private bool HasNoncapturingMoveOnDiagonal(TileIndex checkingDirectionInIndex)
    {
     
        var pawnTileIndex = pawnToCheck.GetComponent<IPawnProperties>().GetTileIndex();
        var firstTileIndexToCheck = pawnTileIndex - checkingDirectionInIndex;
        if (IsIndexValid(firstTileIndexToCheck) && IsMoveValid(firstTileIndexToCheck))
        {
            return true;
        }
        var secondTileIndexToCheck = pawnTileIndex + checkingDirectionInIndex;
        if (IsIndexValid(secondTileIndexToCheck) && IsMoveValid(secondTileIndexToCheck))
        {
            return true;
        }
        
        return false;
    }

    private bool IsMoveValid(TileIndex targetTileIndex)
    {
        var tileToCheck = tileGetter.GetTile(targetTileIndex);
        return pawnMoveValidator.IsValidMove(pawnToCheck, tileToCheck);
    }

    public LinkedList<TileIndex> GetPawnNoncapturingMoves(GameObject pawn)
    {
        pawnToCheck = pawn;
        LinkedList<TileIndex> result = new LinkedList<TileIndex>();
        TileIndex checkingDirectionInIndex = new TileIndex(1, 1);
        result.AppendRange(GetNoncapturingMovesOnDiagonal(checkingDirectionInIndex));
        checkingDirectionInIndex = new TileIndex(-1, 1);
        result.AppendRange(GetNoncapturingMovesOnDiagonal(checkingDirectionInIndex));
        return result;
    }

    private LinkedList<TileIndex> GetNoncapturingMovesOnDiagonal(TileIndex checkingDirectionInIndex)
    {
        LinkedList<TileIndex> result = new LinkedList<TileIndex>();
        for (var tileIndexToCheck = GetFirstTileIndexToCheck(checkingDirectionInIndex);
            IsIndexValid(tileIndexToCheck);
            tileIndexToCheck += checkingDirectionInIndex)
        {
            var tileToCheck = tileGetter.GetTile(tileIndexToCheck);
            if (IsMoveValid(tileIndexToCheck))
                result.AddLast(tileIndexToCheck);
        }

        return result;
    }

    public LinkedList<TileIndex> GetPawnCapturingMoves(GameObject pawn)
    {
        pawnToCheck = pawn;
        LinkedList<TileIndex> result = new LinkedList<TileIndex>();
        TileIndex checkingDirectionInIndex = new TileIndex(1, 1);
        result.AppendRange(GetCapturingMovesOnDiagonal(checkingDirectionInIndex));
        checkingDirectionInIndex = new TileIndex(-1, 1);
        result.AppendRange(GetCapturingMovesOnDiagonal(checkingDirectionInIndex));
        return result;
    }

    private LinkedList<TileIndex> GetCapturingMovesOnDiagonal(TileIndex checkingDirectionInIndex)
    {
        LinkedList<TileIndex> result = new LinkedList<TileIndex>();
        for (var tileIndexToCheck = GetFirstTileIndexToCheck(checkingDirectionInIndex);
            IsIndexValid(tileIndexToCheck);
            tileIndexToCheck += checkingDirectionInIndex)
        {
            var tileToCheck = tileGetter.GetTile(tileIndexToCheck);
            if (pawnMoveValidator.IsCapturingMove(pawnToCheck, tileToCheck))
                result.AddLast(tileIndexToCheck);
        }

        return result;
    }
}