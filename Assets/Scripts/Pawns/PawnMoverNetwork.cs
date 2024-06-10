using Photon.Pun;
using System;
using System.Collections;
using UnityEngine;


public class PawnMoverNetwork : MonoBehaviour
{
    public GameAudio GameAudio;
    public float HorizontalMovementSmoothing;
    public float VerticalMovementSmoothing;
    public float PositionDifferenceTolerance;

    public GameObject lastClickedTile;
    public GameObject lastClickedPawn;
    public PawnMoveValidatorNetwork pawnMoveValidator;
    public MoveCheckerNetwork moveChecker;
    public PromotionCheckerNetwork promotionChecker;
    public TurnHandlerNetwork turnHandler;
    public CPUPlayerNetwork cpuPlayer;
    public bool isPawnMoving;
     private PhotonView photonView;
    private bool isMoveMulticapturing;

    private void Awake()
    {
        pawnMoveValidator = GetComponent<PawnMoveValidatorNetwork>();
        moveChecker = GetComponent<MoveCheckerNetwork>();
        promotionChecker = GetComponent<PromotionCheckerNetwork>();
        turnHandler = GetComponent<TurnHandlerNetwork>();
        cpuPlayer = GetComponent<CPUPlayerNetwork>();
    }



    public void PawnClicked(GameObject pawn)
    {
        int pawnViewID = pawn.GetComponent<PhotonView>().ViewID;
        if ((int)(turnHandler.turn) != int.Parse(PhotonNetwork.NickName)) return;
        photonView.RPC(nameof(PawnClicked_Rpc), RpcTarget.AllBuffered, pawnViewID);
    }
    [PunRPC]

    public void PawnClicked_Rpc(int pawnViewID)
    {
        GameObject pawn = PhotonView.Find(pawnViewID).gameObject;
        //if (pawn == null)
        //{
        //    Debug.Log("andhr nahi geya");
        //    return;
        //}
        //else
        //{

        //    Debug.Log(pawn.gameObject.name);
        //    return;
        //}
      

        turnHandler.SetTimerBool(true);
        if (!CanPawnBeSelected(pawn))
        {
            Debug.Log("Can pawn Select");
            return;

        }
        if (pawn != lastClickedPawn)
        {
            SelectPawn(pawn);
           // photonView.RPC(nameof(RPC_SelectPawn), RpcTarget.AllBuffered, pawnViewID);
            //RPC.SP
        }
        else
        {
            UnselectPawn();
            //RPC.USP
            //photonView.RPC(nameof(RPC_UnselectPawn), RpcTarget.AllBuffered, pawnViewID);
        }
    }


    
    private bool CanPawnBeSelected(GameObject pawn)
    {
        PawnColor turn = turnHandler.GetTurn();

        Debug.Log("moveChecker.PawnHasCapturingMove(pawn) " + moveChecker.PawnHasCapturingMove(pawn));

        if (isPawnMoving || turn != GetPawnColor(pawn) || isMoveMulticapturing || !moveChecker.PawnHasAnyMove(pawn))
        {
            return false;
        }
        if (moveChecker.PawnsHaveCapturingMove(turn) && !moveChecker.PawnHasCapturingMove(pawn))
        {
            return false;
        }
        return true;
    }

    private void SelectPawn(GameObject pawn)
    {
        if (lastClickedPawn != null)
        {
            UnselectPawn();
        }

        lastClickedPawn = pawn;
        AddPawnSelection();

        // Call RPC to notify other clients about the pawn selection
        //photonView.RPC(nameof(RPC_SelectPawn), RpcTarget.Others, pawn.GetComponent<PhotonView>().ViewID);

        // Play button click sound on the local client
        ManagerHandler.Instance.audioManager.ButtonClicked();
    }

    [PunRPC]
    private void RPC_SelectPawn(int pawnViewID)
    {
        GameObject pawn = PhotonView.Find(pawnViewID).gameObject;
        if (pawn != null)
        {
            if (lastClickedPawn != null)
            {
                UnselectPawn();
            }
            lastClickedPawn = pawn;
            AddPawnSelection();
        }
    }
    //[PunRPC]



    //public void SelectPawn(GameObject pawn)
    //{
    //    if (lastClickedPawn != null)
    //    {
    //        UnselectPawn();
    //    }

    //    lastClickedPawn = pawn;
    //    AddPawnSelection();

    //    // Call RPC to notify other clients about the pawn selection
    //    photonView.RPC("RPC_SelectPawn", RpcTarget.Others, pawn.GetComponent<PhotonView>().ViewID);

    //    // Play button click sound on the local client
    //    ManagerHandler.Instance.audioManager.ButtonClicked();
    //}


    private void AddPawnSelection()
    {
        lastClickedPawn.GetComponent<IPawnProperties>().AddPawnSelection();
    }

    private void UnselectPawn()
    {
        RemoveLastClickedPawnSelection();
        lastClickedPawn = null;
        //GameAudio.PlayButtonClickSound();
        ManagerHandler.Instance.audioManager.ButtonClicked();
    }
    private void RemoveLastClickedPawnSelection()
    {
        lastClickedPawn.GetComponent<IPawnProperties>().RemovePawnSelection();
    }

    [PunRPC]
    private void RPC_UnselectPawn(int pawnViewID)
    {
        GameObject pawn = PhotonView.Find(pawnViewID).gameObject;
        RemoveLastClickedPawnSelection();
        lastClickedPawn = null;
        ManagerHandler.Instance.audioManager.ButtonClicked();
    }

    //private void RemoveSelection()
    //{
    //    lastClickedPawn.GetComponent<IPawnProperties>().RemovePawnSelection();
    //}
   //private void RemoveLastClickedPawnSelection()
   // {
   //    lastClickedPawn.GetComponent<IPawnProperties>().RemovePawnSelection();
   // }





    private PawnColor GetPawnColor(GameObject pawn)
    {
        return pawn.GetComponent<IPawnProperties>().PawnColor;
    }

    public void TileClicked(GameObject tile)
    {
        if (!CanTileBeClicked())
        {
            // It's only working when you click on the wrong block
            return;
        }
        lastClickedTile = tile;

        // Call RPC to notify other clients about the tile click
        photonView.RPC(nameof(RPC_TileClicked), RpcTarget.AllBuffered, tile.GetComponent<PhotonView>().ViewID);

        //if (IsMoveNoncapturingAndValid())
        //{
        //    MovePawn();
        //}
        //else if (IsMoveCapturingAndValid())
        //{
        //    CapturePawn();
        //}
    }


    [PunRPC]
    private void RPC_TileClicked(int tileViewID)
    {
        GameObject tile = PhotonView.Find(tileViewID).gameObject;
        if (tile != null)
        {
            lastClickedTile = tile;

            if (IsMoveNoncapturingAndValid())
            {
                MovePawn();
            }
            else if (IsMoveCapturingAndValid())
            {
                CapturePawn();
            }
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
    private void Start()
    {
        photonView = GetComponent<PhotonView>();

    }
    public void MovePawn()
    {
        //SendMoveToCPU();
        ChangeMovedPawnParent();
        StartPawnMoveAnimation();
        RemoveLastClickedPawnSelection();
    }
    [PunRPC]
    private void MovePawnRPC()
    {
        
        // StartCoroutine(AnimatePawnMove());
    }
    public void StartPawnMoveAnimation()
    {
       // if (PhotonNetwork.IsMasterClient)
        {
            StartCoroutine(AnimatePawnMove());
        }
    }
    private void SendMoveToCPU()
    {
        if (!ShouldMoveBeSentToCPU())
        {
            return;
        }
        //....................KHA PAR JANA HAIN AUR KHA SY JANA HAIN.........................//
        var fromIndex = lastClickedPawn.GetComponent<IPawnProperties>().GetTileIndex();
        var toIndex = lastClickedTile.GetComponent<TilePropertiesNetwork>().GetTileIndex();
        cpuPlayer.DoPlayerMove(new Move(fromIndex, toIndex));
    }

    private bool ShouldMoveBeSentToCPU()
    {
        return cpuPlayer != null && cpuPlayer.enabled && GetPawnColor(lastClickedPawn) == PawnColor.Black;
    }

    private void ChangeMovedPawnParent()
    {
        lastClickedPawn.transform.SetParent(lastClickedTile.transform);
    }


    
    private void ChangeParent()
    {
        //lastClickedPawn.transform.SetParent(lastClickedTile.transform);
    }

    //private IEnumerator AnimatePawnMove()
    //{
    //    isPawnMoving = true;
    //    var targetPosition = lastClickedPawn.transform.parent.position;
    //    yield return MoveHorizontal(targetPosition);
    //    // promotionChecker.CheckPromotion(lastClickedPawn);
    //    isPawnMoving = false;
    //    PawnMoved(false);
    //    // EndTurn();

    //    //GameAudio.PlayPawnSound();
    //    ManagerHandler.Instance.audioManager.PlayPawnSound();
    //}

   
    private void RPC_StartPawnMoveAnimation()
    {
        StartCoroutine(AnimatePawnMove());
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

        //GameAudio.PlayPawnSound();
        ManagerHandler.Instance.audioManager.PlayPawnSound();
    }

    private void EndTurn()
    {
        lastClickedPawn = null;
        isMoveMulticapturing = false;
        turnHandler.NextTurn();
    }
    //[PunRPC]
    //private void RPC_EndTurn()
    //{
    //    lastClickedPawn = null;
    //    isMoveMulticapturing = false;
    //    turnHandler.NextTurn();
    //}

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
       // SendMoveToCPU();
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

        // GameAudio.PlayPawnSound();
        ManagerHandler.Instance.audioManager.PlayPawnSound();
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
        
        switch (turnHandler.GetTurn())
        {
            case PawnColor.Black:
                turnHandler.whitePawns.Remove(pawnToCapture);    
                break;
            
            case PawnColor.White:
                turnHandler.blackPawns.Remove(pawnToCapture);
                break;
        }
        
        turnHandler.DecrementPawnCount(pawnToCapture);
        Destroy(pawnToCapture);
    }

    bool _hasPromoted = false;
    
    private void PawnMoved(bool isCapturing)
    {
        _hasPromoted = false;
        
        if (isCapturing)
        {
            if (GameRuleManagerNetwork.Instance.doKingPromotionBetweenFlow)
            {
                _hasPromoted = promotionChecker.CheckPromotion(lastClickedPawn);
            }

            if (GameRuleManagerNetwork.Instance.breakFlowWhenPromoted)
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
        return cpuPlayer != null && cpuPlayer.enabled && GetPawnColor(lastClickedPawn) == PawnColor.White;
    }
}