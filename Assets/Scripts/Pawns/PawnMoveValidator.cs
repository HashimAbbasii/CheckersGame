using UnityEngine;

public class PawnMoveValidator : MonoBehaviour
{
    public TileGetter tileGetter;
    public GameObject pawn;
    public GameObject targetTile;
    public GameObject pawnToCapture;
    public TileIndex targetTileIndex;
    public TileIndex currentTileIndex;
    public TileIndex positionDifferenceInIndex;

    private void Awake()
    {
        tileGetter = GetComponent<TileGetter>();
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
        
        if (!GameRuleManager.Instance.flyingKingMovement && IsPawnKing())
            return Mathf.Abs(positionDifferenceInIndex.Row) ==  Mathf.Abs(validModeDirection);
        
        if (!IsPawnKing())
            return positionDifferenceInIndex.Row == validModeDirection;
        
        return IsPathCollidingWithOtherPawns();

    }

    private void SetValues(GameObject pawnToCheck, GameObject targetTileToCheck)
    {
        pawn = pawnToCheck;
        targetTile = targetTileToCheck;
        targetTileIndex = targetTile.GetComponent<TileProperties>().GetTileIndex();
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

        //.....................Debug Purpose.......................//

        Debug.Log("positionDifferenceInIndex.Column: " + positionDifferenceInIndex.Column);
        Debug.Log("positionDifferenceInIndex.Row: " + positionDifferenceInIndex.Row);

        // Step 2: Calculate the values
        int columnDirection = positionDifferenceInIndex.Column / Mathf.Abs(positionDifferenceInIndex.Column);
        int rowDirection = positionDifferenceInIndex.Row / Mathf.Abs(positionDifferenceInIndex.Row);

        // Log the calculated values
        Debug.Log("columnDirection: " + columnDirection);
        Debug.Log("rowDirection: " + rowDirection);

        // Step 3: Assign and log the final value
        diagonalMoveDirectionInIndex = new TileIndex(columnDirection, rowDirection);
        Debug.Log("diagonalMoveDirectionInIndex: (" + diagonalMoveDirectionInIndex.Column + ", " + diagonalMoveDirectionInIndex.Row + ")");




        return diagonalMoveDirectionInIndex;
    }

    private bool IsTileOccupied(TileIndex tileIndex)
    {
        return tileGetter.GetTile(tileIndex).GetComponent<TileProperties>().IsOccupied();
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
        if (GameRuleManager.Instance.captureBackwards)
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
        Debug.Log("Potential pawn to capture " + potentialPawnToCapture);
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
        return tileGetter.GetTile(targetTileIndex - moveDirectionInIndex).GetComponent<TileProperties>().GetPawn();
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