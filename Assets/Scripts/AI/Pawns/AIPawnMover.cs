using UnityEngine;

public class AIPawnMover : MonoBehaviour
{
    private Move lastMove;
    public GameObject lastSelectedTile;
    public GameObject lastSelectedPawn;
    public PawnMoveValidator pawnMoveValidator;
    public MoveChecker moveChecker;
    public PromotionChecker promotionChecker;
    public TileGetter tileGetter;
    public bool isMoveMulticapturing;
    public CPUPlayer cpuPlayer;

    private void Awake()
    {
        pawnMoveValidator = GetComponent<PawnMoveValidator>();
        moveChecker = GetComponent<MoveChecker>();
        promotionChecker = GetComponent<PromotionChecker>();
        tileGetter = GetComponent<TileGetter>();
    }

    public void DoMove(Move move)
    {
        lastMove = move;
        SetPawnAndTile();
        ChooseAndDoMove();
        ResetLastValues();
    }

    private void SetPawnAndTile()
    {
        lastSelectedPawn = GetLastMovePawn();
        lastSelectedTile = GetLastMoveTile();
    }

    private GameObject GetLastMovePawn()
    {
        GameObject pawnTile = tileGetter.GetTile(lastMove.From);
        return GetPawnFromTile(pawnTile);
    }

    private GameObject GetPawnFromTile(GameObject pawnTile)
    {
        return pawnTile.GetComponent<TileProperties>().GetPawn();
    }

    private GameObject GetLastMoveTile()
    {
        return tileGetter.GetTile(lastMove.To);
    }

    private void ChooseAndDoMove()
    {
        if (IsMoveCapturing())
            CapturePawn();
        else
            MovePawn();
    }

    private bool IsMoveCapturing()
    {
        return pawnMoveValidator.IsCapturingMove(lastSelectedPawn, lastSelectedTile);
    }

    private void CapturePawn()
    {

        ChangePawnParent();
        DeactivateAndAddCapturedPawn();
        CheckPromotion(); // 

        // After promotion, check if the pawn is now a king before handling multi-capture logic
        if (lastSelectedPawn.GetComponent<IPawnProperties>().IsKing)
        {
           
            if (GameRuleManager.Instance.breakFlowWhenPromoted)
            {
               
                return;
            }
        }

        CheckMulticapture();
    }

    private void CheckPromotion()
    {
        if (lastSelectedPawn.GetComponent<IPawnProperties>().IsKing) return;
        promotionChecker.CheckPromotion(lastSelectedPawn);
        if (lastSelectedPawn.GetComponent<IPawnProperties>().IsKing)
            lastMove.WasPawnPromoted = true;
    }

    private void ChangePawnParent()
    {
        if (lastSelectedPawn == null || lastSelectedTile == null)
        {
            Debug.LogError("ChangePawnParent: lastSelectedPawn or lastSelectedTile is null.");
            return;
        }
        lastSelectedPawn.transform.SetParent(lastSelectedTile.transform);
        lastSelectedPawn.transform.position = lastSelectedPawn.transform.parent.position;
    }
    public void SetparentForBegginer()
    {
        var Aiboard=GetComponent<TileGetter>();
        //var fromTileIndex = new TileIndex(5, 5);
        
        //var toTileIndex = new TileIndex(4, 4);
        //var fromTileClickDetector = tileGetter.GetTile(fromTileIndex).GetComponent<TileClickDetector>();
        //var toTileClickDetector = tileGetter.GetTile(toTileIndex).GetComponent<TileClickDetector>();
       // var aiPawn = fromTileIndex.GetComponentInChildren<AIPawnProperties>();
   //    aiPawn.gameObject.transform.SetParent(toTileIndex.transform);
        
        var fromTileIndexs=Aiboard.GetTile(cpuPlayer.tileReferenceSave);
        var toTileIndexs = Aiboard. GetTile(cpuPlayer.tileToReferenceSave);
        var aiPawns = fromTileIndexs.GetComponentInChildren<AIPawnProperties>();
        aiPawns.gameObject.transform.SetParent(toTileIndexs.transform);


    }
    private void DeactivateAndAddCapturedPawn()
    {
        GameObject capturedPawn = pawnMoveValidator.GetPawnToCapture();
        lastMove.CapturedPawn = capturedPawn;
        capturedPawn.SetActive(false);
    }

    private void CheckMulticapture()
    {
        lastMove.IsMulticapturing = moveChecker.PawnHasCapturingMove(lastSelectedPawn);
    }

    public void MovePawn()
    {
        ChangePawnParent();
        CheckPromotion();
    }

    private void ResetLastValues()
    {
        lastMove = null;
        lastSelectedPawn = null;
        lastSelectedTile = null;
    }

    public void UndoMove(Move move)
    {
        lastMove = move;
        SetUndoPawnAndTile();
        MovePawn();
        ActivateCapturedPawn();
        UndoPromotion();
        ResetLastValues();
    }

    private void SetUndoPawnAndTile()
    {
        lastSelectedPawn = GetUndoMovePawn();
        lastSelectedTile = GetUndoMoveTile();
    }

    private GameObject GetUndoMovePawn()
    {
        GameObject pawnTile = tileGetter.GetTile(lastMove.To);
        return GetPawnFromTile(pawnTile);
    }

    private GameObject GetUndoMoveTile()
    {
        return tileGetter.GetTile(lastMove.From);
    }

    private void ActivateCapturedPawn()
    {
        GameObject capturedPawn = lastMove.CapturedPawn;
        if (capturedPawn != null)
            capturedPawn.SetActive(true);
    }

    private void UndoPromotion()
    {
        if (lastMove.WasPawnPromoted)
            GetLastMovePawn().GetComponent<IPawnProperties>().IsKing = false;
    }
}