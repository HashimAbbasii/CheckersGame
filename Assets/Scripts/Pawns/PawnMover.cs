using System.Collections;
using UnityEngine;

public class PawnMover : MonoBehaviour
{
    public GameAudio GameAudio;
    public float HorizontalMovementSmoothing;
    public float VerticalMovementSmoothing;
    public float PositionDifferenceTolerance;

    public GameObject lastClickedTile;
    public GameObject lastClickedPawn;
    public PawnMoveValidator pawnMoveValidator;
    public MoveChecker moveChecker;
    public PromotionChecker promotionChecker;
    public TurnHandler turnHandler;
    public CPUPlayer cpuPlayer;
    public bool isPawnMoving;
    private bool isMoveMulticapturing;

    private void Awake()
    {
        pawnMoveValidator = GetComponent<PawnMoveValidator>();
        moveChecker = GetComponent<MoveChecker>();
        promotionChecker = GetComponent<PromotionChecker>();
        turnHandler = GetComponent<TurnHandler>();
        cpuPlayer = GetComponent<CPUPlayer>();
    }

    public void PawnClicked(GameObject pawn)
    {
        if (!CanPawnBeSelected(pawn))
        {
            //..............When u select  a pawn which have not turn............................//
            Debug.Log("When u select  a pawn which have not turn");
            return;

        }
        if (pawn != lastClickedPawn)
        {
            Debug.Log("Select pawn");
            SelectPawn(pawn);

        }
        else
        {
            Debug.Log("UnSelect pawn");
            UnselectPawn();

        }
    }

    
    private bool CanPawnBeSelected(GameObject pawn)
    {
        PawnColor turn = turnHandler.GetTurn();
        if (isPawnMoving || turn != GetPawnColor(pawn) || isMoveMulticapturing || !moveChecker.PawnHasAnyMove(pawn))
        {
            Debug.Log("Can be Select");
            return false;
        }
        if (moveChecker.PawnsHaveCapturingMove(turn) &&!moveChecker.PawnHasCapturingMove(pawn))
        {
            Debug.Log("Can be Selected 1");
            return false;
        }
        return true;
    }

    private void SelectPawn(GameObject pawn)
    {
        if (lastClickedPawn != null)
        {
            Debug.Log("UnSelect pawn");
            UnselectPawn();

        }
        lastClickedPawn = pawn;
        AddPawnSelection();
        GameAudio.PlayButtonClickSound();
    }

    private void AddPawnSelection()
    {
        lastClickedPawn.GetComponent<IPawnProperties>().AddPawnSelection();
    }

    private void UnselectPawn()
    {
        RemoveLastClickedPawnSelection();
        lastClickedPawn = null;
        GameAudio.PlayButtonClickSound();
    }

    private void RemoveLastClickedPawnSelection()
    {
        lastClickedPawn.GetComponent<IPawnProperties>().RemovePawnSelection();
    }

    private PawnColor GetPawnColor(GameObject pawn)
    {
        return pawn.GetComponent<IPawnProperties>().PawnColor;
    }

    public void TileClicked(GameObject tile)
    {
        // Debug.Log("Tile Clicked");
        
        //TODO: Add available moves highlight.
        if (!CanTileBeClicked())
        {
            ///////...........ITS Work only when u click on wrong Block.................//
            // Debug.Log("Tile Cant be clicked");
            return;

        }
        lastClickedTile = tile;

        //switch (ManagerHandler.Instance.dataManager.gameRules)
        //{
        //    case GameRules.Brazilian:

        //        break;
        //    case GameRules.Russian:

        //        break;
        //    case GameRules.English:

        //        break;
        //}


        if (IsMoveNoncapturingAndValid())
        {
            // Debug.Log("Move is a Non-Capturing And Valid");
            MovePawn();

        }
        else if (IsMoveCapturingAndValid())
        {
            // Debug.Log("Move is Capturing And Valid");
            CapturePawn();

        }
    }

    private bool CanTileBeClicked()
    {
        return !isPawnMoving && lastClickedPawn != null;
    }

    private bool IsMoveNoncapturingAndValid()
    {
        if (moveChecker.PawnHasCapturingMove(lastClickedPawn))
        {
            return false;
        }
        return pawnMoveValidator.IsValidMove(lastClickedPawn, lastClickedTile);
    }

    public void MovePawn()
    {
        SendMoveToCPU();
        ChangeMovedPawnParent();
        StartCoroutine(AnimatePawnMove());
        RemoveLastClickedPawnSelection();
    }

    private void SendMoveToCPU()
    {
        if (!ShouldMoveBeSentToCPU())
        {
            return;
        }
        //....................KHA PAR JANA HAIN AUR KHA SY JANA HAIN.........................//
        TileIndex fromIndex = lastClickedPawn.GetComponent<IPawnProperties>().GetTileIndex();
        TileIndex toIndex = lastClickedTile.GetComponent<TileProperties>().GetTileIndex();
        cpuPlayer.DoPlayerMove(new Move(fromIndex, toIndex));
    }

    private bool ShouldMoveBeSentToCPU()
    {
        return cpuPlayer != null && cpuPlayer.enabled && GetPawnColor(lastClickedPawn) == PawnColor.White;
    }

    private void ChangeMovedPawnParent()
    {
        lastClickedPawn.transform.SetParent(lastClickedTile.transform);
    }

    private IEnumerator AnimatePawnMove()
    {
        isPawnMoving = true;
        var targetPosition = lastClickedPawn.transform.parent.position;
        yield return MoveHorizontal(targetPosition);
        // promotionChecker.CheckPromotion(lastClickedPawn);
        isPawnMoving = false;
        PawnMoved(false);
        // EndTurn();
        GameAudio.PlayPawnSound();
    }

    private void EndTurn()
    {
        lastClickedPawn = null;
        isMoveMulticapturing = false;
        turnHandler.NextTurn();
    }

    private IEnumerator MoveHorizontal(Vector3 targetPosition)
    {
        var pawnTransform = lastClickedPawn.transform;
        while (Vector3.Distance(pawnTransform.position, targetPosition) > PositionDifferenceTolerance)
        {
            pawnTransform.position = Vector3.Lerp(pawnTransform.position, targetPosition,
                HorizontalMovementSmoothing * Time.deltaTime);
            yield return null;
        }
    }

    private bool IsMoveCapturingAndValid()
    {
        return pawnMoveValidator.IsCapturingMove(lastClickedPawn, lastClickedTile);
    }

    private void CapturePawn()
    {
        SendMoveToCPU();
        ChangeMovedPawnParent();
        StartCoroutine(AnimatePawnCapture());
        RemoveLastClickedPawnSelection();
    }

    private IEnumerator AnimatePawnCapture()
    {
        isPawnMoving = true;
        yield return DoCaptureMovement();
        RemoveCapturedPawn();
        yield return null; //Waiting additional frame for captured pawn destruction.
        // promotionChecker.CheckPromotion(lastClickedPawn);
        isPawnMoving = false;
        PawnMoved(true);
        // MulticaptureOrEndTurn();
        GameAudio.PlayPawnSound();
    }

    private IEnumerator DoCaptureMovement()
    {
        var targetPosition = lastClickedPawn.transform.position + Vector3.up;
        yield return MoveVertical(targetPosition);
        targetPosition = lastClickedPawn.transform.parent.position + Vector3.up;
        yield return MoveHorizontal(targetPosition);
        targetPosition = lastClickedPawn.transform.position - Vector3.up;
        yield return MoveVertical(targetPosition);
    }

    private IEnumerator MoveVertical(Vector3 targetPosition)
    {
        var pawnTransform = lastClickedPawn.transform;
        while (Vector3.Distance(pawnTransform.position, targetPosition) > PositionDifferenceTolerance)
        {
            pawnTransform.position = Vector3.Lerp(pawnTransform.position, targetPosition,
                VerticalMovementSmoothing * Time.deltaTime);
            yield return null;
        }
    }

    private void RemoveCapturedPawn()
    {
        GameObject pawnToCapture = pawnMoveValidator.GetPawnToCapture();
        turnHandler.DecrementPawnCount(pawnToCapture);
        Destroy(pawnToCapture);
    }

    bool _hasPromoted = false;
    
    private void PawnMoved(bool isCapturing)
    {
        _hasPromoted = false;
        
        if (isCapturing)
        {
            // if (GameRuleManager.Instance.doKingPromotionBetweenFlow)
            // {
            //     isPromoted = promotionChecker.CheckPromotion(lastClickedPawn);
            // }
            //
            // if (GameRuleManager.Instance.breakFlowWhenPromoted)
            // {
            //     if (isPromoted) return;
            //     isPromoted = promotionChecker.CheckPromotion(lastClickedPawn);
            //     if (isPromoted) return;
            //     EndTurn();
            // }
            // else
            // {
            //     MulticaptureOrEndTurn();
            // }
            
            //...............omer and HASHIM Check this its not work on English and Russian and Brazlian on King State...........//

            if (GameRuleManager.Instance.doKingPromotionBetweenFlow)
            {
                _hasPromoted = promotionChecker.CheckPromotion(lastClickedPawn);
            }

            if (GameRuleManager.Instance.breakFlowWhenPromoted)
            {
                if (_hasPromoted)
                {
                    EndTurn();
                }
                else
                {
                    var isPromoted = promotionChecker.CheckPromotion(lastClickedPawn);
                    if (isPromoted)
                    {
                        EndTurn();
                    }
                    else
                    {
                        MulticaptureOrEndTurn();
                    }
                }
                
            }
            else
            {
                // if (!hasPromoted)
                // {
                //     promotionChecker.CheckPromotion(lastClickedPawn);
                // }
                MyCheckMultiCaptureOrEndTurn();
            }
            
        }
        else
        {
            promotionChecker.CheckPromotion(lastClickedPawn);
            EndTurn();
        }
    }
    
    private void MulticaptureOrEndTurn()
    {
        if (moveChecker.PawnHasCapturingMove(lastClickedPawn))
        {
            Multicapture();
        }
        else
        {
            EndTurn();
        }
    }

    private void MyCheckMultiCaptureOrEndTurn()
    {
        if (moveChecker.PawnHasCapturingMove(lastClickedPawn))
        {
            Multicapture();
        }
        else
        {
            if (!_hasPromoted)
                promotionChecker.CheckPromotion(lastClickedPawn);
            EndTurn();
        }
    }
    
    private void Multicapture()
    {
        isMoveMulticapturing = true;
        AddPawnSelection();
        if (IsMoveByCPUAndMulticapturing())
        {
            cpuPlayer.DoCPUMove();

        }
    }

    private bool IsMoveByCPUAndMulticapturing()
    {
        return cpuPlayer != null && cpuPlayer.enabled && GetPawnColor(lastClickedPawn) == PawnColor.Black;
    }
}