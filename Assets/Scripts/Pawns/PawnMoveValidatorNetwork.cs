using UnityEngine;

public class PawnMoveValidatorNetwork : MonoBehaviour
{
    public TileGetterNetwork tileGetter;
    public GameObject pawn;
    public GameObject targetTile;
    public GameObject pawnToCapture;
    public TileIndex targetTileIndex;
    public TileIndex currentTileIndex;
    public TileIndex positionDifferenceInIndex;

    private void Awake()
    {
        tileGetter = GetComponent<TileGetterNetwork>();
    }

    public int validModeDirection;
    
    public bool IsValidMove(GameObject pawnToCheck, GameObject targetTileToCheck)
    {
        SetValues(pawnToCheck, targetTileToCheck);
        if (!IsMoveDiagonal() || IsTileOccupied(targetTileIndex))
            return false;

        // if (GameRuleManager.Instance.flyingKingMovement)
        // {
        //     if (!IsPawnKing())
        //         return positionDifferenceInIndex.Row == GetPawnRowMoveDirection();
        //     else
        //     {
        //         return IsPathCollidingWithOtherPawns();
        //     }
        // }
        // else
        // {
        //     return positionDifferenceInIndex.Row == GetPawnRowMoveDirection();
        // }


        validModeDirection = GetPawnRowMoveDirection();
        
        if (!GameRuleManagerNetwork.Instance.flyingKingMovement && IsPawnKing())
            return Mathf.Abs(positionDifferenceInIndex.Row) ==  Mathf.Abs(validModeDirection);
        
        if (!IsPawnKing())
            return positionDifferenceInIndex.Row == validModeDirection;
        
        return IsPathCollidingWithOtherPawns();

    }

    private void SetValues(GameObject pawnToCheck, GameObject targetTileToCheck)
    {
        pawn = pawnToCheck;
        targetTile = targetTileToCheck;
        targetTileIndex = targetTile.GetComponent<TilePropertiesNetwork>().GetTileIndex();
        currentTileIndex = pawn.GetComponent<IPawnProperties>().GetTileIndex();
        positionDifferenceInIndex = targetTileIndex - currentTileIndex;
    }

    private bool IsMoveDiagonal()
    {
        return Mathf.Abs(positionDifferenceInIndex.Column) == Mathf.Abs(positionDifferenceInIndex.Row);
    }

    private bool IsPawnKing()
    {
        return pawn.GetComponent<IPawnProperties>().IsKing;
    }

    private int GetPawnRowMoveDirection()
    {
        var pawnProperties = pawn.GetComponent<IPawnProperties>();
        return pawnProperties.PawnColor == PawnColor.Black ? 1 : -1;
    }

    private bool IsPathCollidingWithOtherPawns()
    {
        var moveDirectionInIndex = GetDiagonalMoveDirectionInIndex();
        var cti = currentTileIndex + moveDirectionInIndex;
        for (var checkedTileIndex = cti; checkedTileIndex != targetTileIndex; checkedTileIndex += moveDirectionInIndex)
        {
            if (IsTileOccupied(checkedTileIndex))
            {
                return false;
            }
        }
        return true;
    }

    public TileIndex diagonalMoveDirectionInIndex;
    
    private TileIndex GetDiagonalMoveDirectionInIndex()
    {
        diagonalMoveDirectionInIndex = new TileIndex(positionDifferenceInIndex.Column / Mathf.Abs(positionDifferenceInIndex.Column), positionDifferenceInIndex.Row / Mathf.Abs(positionDifferenceInIndex.Row));
        
        return diagonalMoveDirectionInIndex;
    }

    private bool IsTileOccupied(TileIndex tileIndex)
    {
        return tileGetter.GetTile(tileIndex).GetComponent<TilePropertiesNetwork>().IsOccupied();
    }

    public bool IsCapturingMove(GameObject pawnToCheck, GameObject targetTileToCheck)
    {
        SetValues(pawnToCheck, targetTileToCheck);
        if (!IsMoveDiagonal() || IsTileOccupied(targetTileIndex))
        {
            // YEAH TAAB CHALY GHA JAAB DIAGONAL MOVE NAHI KAR SAKTA AND TILE OCCUPIED HOON.........//
            // Debug.Log("YEAH TAAB CHALY GHA JAAB DIAGONAL MOVE NAHI KAR SAKTA AND TILE OCCUPIED HOON");
            return false;
        }
        return IsCapturePositionChangeValid() && IsOpponentsPawnOnOneBeforeTargetTile();
    }

    private bool IsCapturePositionChangeValid()
    {
        if (GameRuleManagerNetwork.Instance.captureBackwards)
            return (!IsPawnKing() && Mathf.Abs(positionDifferenceInIndex.Row) == 2) || (IsPawnKing() && Mathf.Abs(positionDifferenceInIndex.Row) >= 2);
        
        if (IsPawnKing())
            return Mathf.Abs(positionDifferenceInIndex.Row) == 2;

        if (pawn.GetComponent<IPawnProperties>().PawnColor == PawnColor.Black)
            return positionDifferenceInIndex.Row == 2;
        
        return positionDifferenceInIndex.Row == -2;

    }

    private bool IsOpponentsPawnOnOneBeforeTargetTile()
    {
        if (!IsPawnOnOneBeforeTargetTile())
            return false;
        var potentialPawnToCapture = GetPotentialPawnToCapture();
        if (!IsPawnDifferentColorThanLastClickedPawn(potentialPawnToCapture))
            return false;
        pawnToCapture = potentialPawnToCapture;
        return true;
    }

    private bool IsPawnOnOneBeforeTargetTile()
    {
        var moveDirectionInIndex = GetDiagonalMoveDirectionInIndex();
        for (var checkedTileIndex = currentTileIndex + moveDirectionInIndex;
            checkedTileIndex != targetTileIndex;
            checkedTileIndex += moveDirectionInIndex)
            if (IsTileOccupied(checkedTileIndex) && checkedTileIndex != targetTileIndex - moveDirectionInIndex)
                return false;
        return IsTileOccupied(targetTileIndex - moveDirectionInIndex);
    }

    private GameObject GetPotentialPawnToCapture()
    {
        var moveDirectionInIndex = GetDiagonalMoveDirectionInIndex();
        return tileGetter.GetTile(targetTileIndex - moveDirectionInIndex).GetComponent<TilePropertiesNetwork>().GetPawn();
    }

    private bool IsPawnDifferentColorThanLastClickedPawn(GameObject pawnToCheck)
    {
        return pawnToCheck.GetComponent<IPawnProperties>().PawnColor !=
               pawn.GetComponent<IPawnProperties>().PawnColor;
    }

    public GameObject GetPawnToCapture()
    {
        return pawnToCapture;
    }
}