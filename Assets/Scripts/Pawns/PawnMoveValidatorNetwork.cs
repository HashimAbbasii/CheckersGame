//using System.Diagnostics;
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

    private void SetValues(GameObject pawnToCheck, GameObject targetTileToCheck, bool isMyCheck = false)
    {
        pawn = pawnToCheck;
        
        targetTile = targetTileToCheck;
        
        targetTileIndex = targetTile.GetComponent<TilePropertiesNetwork>().GetTileIndex();
        currentTileIndex = pawn.GetComponent<IPawnProperties>().GetTileIndex();
        
        
        if (isMyCheck)
        {
            var PVI = pawn.GetComponent<PawnPropertiesNetwork>().photonView.ViewID;
            //Debug.Log("pawn ID " + PVI);
            //Debug.Log(PVI + " pawnToCheck ID " + pawnToCheck.GetComponent<PawnPropertiesNetwork>().photonView.ViewID);
            //Debug.Log(PVI + " Target Tile ID " + targetTile.GetComponent<TilePropertiesNetwork>().photonView.ViewID);
            //Debug.Log(PVI + " TargetTileToCheck ID " + targetTileToCheck.GetComponent<TilePropertiesNetwork>().photonView.ViewID);
            //Debug.Log(PVI + " targetTileIndex Row " + targetTileIndex.Row);
            //Debug.Log(PVI + " targetTileIndex Col " + targetTileIndex.Column);
            //Debug.Log(PVI + " currentTileIndex Row " + currentTileIndex.Row);
            //Debug.Log(PVI + " currentTileIndex Col " + currentTileIndex.Column);
            //Debug.Log(PVI + " positionDifferenceInIndex Row " + (targetTileIndex - currentTileIndex).Row);
            //Debug.Log(PVI + " positionDifferenceInIndex Col " + (targetTileIndex - currentTileIndex).Column);
        }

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
        return tileGetter.GetTile(tileIndex).GetComponent<TilePropertiesNetwork>().IsOccupied();
    }

    public bool IsCapturingMove(GameObject pawnToCheck, GameObject targetTileToCheck, bool isMyCheck = false)
    {        
        //Hashim Over Here


        SetValues(pawnToCheck, targetTileToCheck, isMyCheck);

        if (isMyCheck)
        {
            //Debug.Log("Pawn = " + pawnToCheck.GetComponent<PawnPropertiesNetwork>().photonView);
            //Debug.Log("Is not diagonal move = " + !IsMoveDiagonal() + " (F)");
            //Debug.Log("IsTileOccupied = " + IsTileOccupied(targetTileIndex) + " (F)");
            
        }
        

        if (!IsMoveDiagonal() || IsTileOccupied(targetTileIndex))
        {
             return false;
        }

        if (isMyCheck)
        {
            //Debug.Log("IsCapturePositionChangeValid = " + IsCapturePositionChangeValid() + " (T)");
            //Debug.Log("IsOpponentsPawnOnOneBeforeTargetTile = " + IsOpponentsPawnOnOneBeforeTargetTile(IsCapturePositionChangeValid(), true) + " (T)");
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

    private bool IsOpponentsPawnOnOneBeforeTargetTile(bool a = false, bool b = false)
    {
        if (!IsPawnOnOneBeforeTargetTile())
        {
            if (a == b)
            {
                //Debug.Log("Exits Here");
            }
            return false;
        }
        var potentialPawnToCapture = GetPotentialPawnToCapture();
        if (!IsPawnDifferentColorThanLastClickedPawn(potentialPawnToCapture))
        {
            if (a == b)
            {
                //Debug.Log("Exits There");
            }
            return false;
        }
         print("Potential pawn to capture " + potentialPawnToCapture);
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

        ////.....................Debug Purpose.......................//

        //Debug.Log("positionDifferenceInIndex.Column: " + positionDifferenceInIndex.Column);
        //Debug.Log("positionDifferenceInIndex.Row: " + positionDifferenceInIndex.Row);

        //// Step 2: Calculate the values
        //int columnDirection = positionDifferenceInIndex.Column / Mathf.Abs(positionDifferenceInIndex.Column);
        //int rowDirection = positionDifferenceInIndex.Row / Mathf.Abs(positionDifferenceInIndex.Row);

        //// Log the calculated values
        //Debug.Log("columnDirection: " + columnDirection);
        //Debug.Log("rowDirection: " + rowDirection);

        //// Step 3: Assign and log the final value
        //diagonalMoveDirectionInIndex = new TileIndex(columnDirection, rowDirection);
        //Debug.Log("diagonalMoveDirectionInIndex: (" + diagonalMoveDirectionInIndex.Column + ", " + diagonalMoveDirectionInIndex.Row + ")");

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