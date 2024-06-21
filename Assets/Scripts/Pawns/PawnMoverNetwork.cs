using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PawnMoverNetwork : MonoBehaviour
{
    public GameAudio GameAudio;
   // public List<PlayerScoreNetwork> playerScores = new();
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
    //public NetworkScore networkScore;

    public static PawnMoverNetwork Instance { get; set; }
    private void Awake()
    {
        Instance = this;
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
            Debug.Log("Can not select pawn");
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


    // public void Start()
    //{
    //    PlayerScore playerScore = new();
    //}
    private bool CanPawnBeSelected(GameObject pawn)
    {
        PawnColor turn = turnHandler.GetTurn();


        //Debug.Log("isPawnMoving " + isPawnMoving);
        //Debug.Log("turn " + turn);
        //Debug.Log("GetPawnColor(pawn) " + GetPawnColor(pawn));
        //Debug.Log("isMoveMulticapturing " + isMoveMulticapturing);
        //Debug.Log("moveChecker.PawnHasAnyMove(pawn) " + moveChecker.PawnHasAnyMove(pawn));
        //Debug.Log("moveChecker.PawnsHaveCapturingMove(turn) " + moveChecker.PawnsHaveCapturingMove(turn));
        //Debug.Log("moveChecker.PawnHasCapturingMove(pawn) " + moveChecker.PawnHasCapturingMove(pawn));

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
        photonView.RPC(nameof(RPC_TileClicked), RpcTarget.Others, tile.GetComponent<PhotonView>().ViewID);

        if (IsMoveNoncapturingAndValid())
        {
            MovePawn();
        }
        else if (IsMoveCapturingAndValid())
        {
            CapturePawn();
        }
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
        //for (var i = 0; i < 2; i++)
        //{
        //    //PlayerScoreNetwork playerScore = new();
        //    //playerScores.Add(playerScore);
        //}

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

    //[PunRPC]

    //public void MoveScoreUpdateRPCByKing(int playerViewID)
    //{
    //    PhotonView.Find(playerViewID).GetComponent<NetworkScore>().MovesByKing++;
    //}
    //[PunRPC]
    //public void KillUpdateRPCByKing(int playerViewID)
    //{
    //    PhotonView.Find(playerViewID).GetComponent<NetworkScore>().KillsByKing++;
    //}
    //public void KillUpdateRPCByPawn(int playerViewID)
    //{
    //    PhotonView.Find(playerViewID).GetComponent<NetworkScore>().KillsByPawn++;
    //}
    //[PunRPC]
    //public void MoveScoreUpdateRPC(int playerViewID)
    //{
    //    PhotonView.Find(playerViewID).GetComponent<NetworkScore>().MovesByPawn++;
    //}






    private IEnumerator AnimatePawnMove()
    {

        var pawnProperties = lastClickedPawn.GetComponent<IPawnProperties>();

        //NO RPC IN THIS PLACE

        if (turnHandler.GetTurn() == PawnColor.Black)
        {
            if (pawnProperties.IsKing)
            {
                 NetworkGameManager.Instance.networkPlayers[0].MovesByKing++;
                 //int check = NetworkGameManager.Instance.networkPlayers[0].MovesByKing++;

            }
            else
            {
                NetworkGameManager.Instance.networkPlayers[0].MovesByPawn++;
            }
        }
        else
        {
            if(pawnProperties.IsKing)
            {

            NetworkGameManager.Instance.networkPlayers[1].MovesByKing++;
            }
            else
            {
                NetworkGameManager.Instance.networkPlayers[1].MovesByPawn++;
            }
        }

            //if (turnHandler.GetTurn() == PawnColor.Black)
            //{
            //    if (pawnProperties.IsKing)
            //    {
            //        photonView.RPC(nameof(MoveScoreUpdateRPCByKing), RpcTarget.AllBuffered, NetworkGameManager.Instance.myNetworkPlayer.photonView.ViewID);
            //        // PawnMoverNetwork.Instance.playerScores[0].MovesByKing++;
            //    }
            //    else
            //    {
            //        photonView.RPC(nameof(MoveScoreUpdateRPC), RpcTarget.AllBuffered, NetworkScore.Instance.photonView.ViewID);
            //    }

            //}
            //else
            //{
            //    if (pawnProperties.IsKing)
            //    {
            //        photonView.RPC(nameof(MoveScoreUpdateRPCByKing), RpcTarget.AllBuffered, NetworkScore.Instance.photonView.ViewID);
            //    }
            //    else
            //    {
            //        photonView.RPC(nameof(MoveScoreUpdateRPC), RpcTarget.AllBuffered, NetworkScore.Instance.photonView.ViewID);
            //    }

            //}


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

    [PunRPC]
    public void MovesByPawn(int playerViewID)
    {
        //PlayerScoreNetwork.Instance.MovesByPawn++;
       // PhotonView.Find(playerViewID).GetComponent<PlayerScoreNetwork>().MovesByPawn++;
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


        var pawnProperties = lastClickedPawn.GetComponent<IPawnProperties>();


        if (turnHandler.GetTurn() == PawnColor.Black)
        {
           if (pawnProperties.IsKing)
          {
                  NetworkGameManager.Instance.networkPlayers[0].KillsByKing++;
                //
                //      photonView.RPC(nameof(KillUpdateRPCByKing), RpcTarget.AllBuffered, NetworkScore.Instance.photonView.ViewID);
            }
            else
           {
                NetworkGameManager.Instance.networkPlayers[0].KillsByPawn++;
                //       photonView.RPC(nameof(KillUpdateRPCByPawn), RpcTarget.AllBuffered, NetworkScore.Instance.photonView.ViewID);
            }

        }
        else
        {
            if (pawnProperties.IsKing)
           {
                NetworkGameManager.Instance.networkPlayers[1].KillsByKing++;
                //        photonView.RPC(nameof(KillUpdateRPCByKing), RpcTarget.AllBuffered, NetworkScore.Instance.photonView.ViewID);
            }
            else
            {
                NetworkGameManager.Instance.networkPlayers[1].KillsByPawn++;
                //        photonView.RPC(nameof(KillUpdateRPCByPawn), RpcTarget.AllBuffered, NetworkScore.Instance.photonView.ViewID);
            }

        }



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


//[Serializable]
//public class PlayerScoreNetwork:MonoBehaviour
//{
//    public PhotonView photonView;
//    #region Score

//    private int _score;
//    private int _movesByKing;
//    private int _movesByPawn;
//    private int _killsByKing;
//    private int _killsByPawn;
//    private int _promotion;
//    private int _time;
//    public static PlayerScoreNetwork Instance;
//    private void Awake()
//    {
//        Instance = this;
//    }

//    private void Start()
//    {
//        photonView=GetComponent<PhotonView>();
//    }
//    public int Score
//    {
//        get => _score;
//        set
//        {
//            _score = 200 * _killsByKing + 100 * _promotion + 100 * _killsByPawn + 50 * _movesByKing + 25 * _movesByPawn;

//            if (_score < 0) _score = 0;

//            if (PawnMoverNetwork.Instance.turnHandler.GetTurn() == PawnColor.Black)
//            {

//                GameplayCanvasHandlerNetwork.Instance.scoreTextPausePanel.variableText = _score.ToString();
//                LanguageManager.OnVariableChanged();
//                GameplayCanvasHandlerNetwork.Instance.scoreTextGameOverPanel.variableText = _score.ToString();
//                LanguageManager.OnVariableChanged();
//                GameplayCanvasHandlerNetwork.Instance.scoreTextYouWinPanel.variableText = _score.ToString();
//                LanguageManager.OnVariableChanged();


//                ///////////////////////////////////////////////////////////////////////////////////////////////////

//                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer1PlayerVsPlayerPausePanel.variableText = _score.ToString();
//                LanguageManager.OnVariableChanged();
//                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer1VsPlayerGameOverPausePanel.variableText = _score.ToString();
//                LanguageManager.OnVariableChanged();
//                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer1VsPlayerYouWinPausePanel.variableText = _score.ToString();
//                LanguageManager.OnVariableChanged();


//            }

//            else if (PawnMoverNetwork.Instance.turnHandler.GetTurn() == PawnColor.White)
//            {
//                ///////////////////////////////////////////////////////////////////////////////////////////////////

//                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer2PlayerVsPlayerPausePanel.variableText = _score.ToString();
//                LanguageManager.OnVariableChanged();
//                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer2VsPlayerGameOverPausePanel.variableText = _score.ToString();
//                LanguageManager.OnVariableChanged();
//                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer2VsPlayerYouWinPausePanel.variableText = _score.ToString();
//                LanguageManager.OnVariableChanged();
//            }





//            if (PawnMoverNetwork.Instance.turnHandler.GetTurn() == PawnColor.Black)
//            {
//                photonView.RPC(nameof(ScoreUpdate), RpcTarget.AllBuffered);
//                GameplayCanvasHandlerNetwork.Instance.player0Points.variableText = _score.ToString();
//                LanguageManager.OnVariableChanged();
//            }

//            else
//            {
//                photonView.RPC(nameof(ScoreUpdate1), RpcTarget.AllBuffered);
//                GameplayCanvasHandlerNetwork.Instance.player1Points.variableText = _score.ToString();
//                LanguageManager.OnVariableChanged();
//            }


//        }
//    }

//    [PunRPC]
//    public void ScoreUpdate()
//    {
//        GameplayCanvasHandlerNetwork.Instance.player0Points.variableText = PawnMoverNetwork.Instance.playerScores[0].Score.ToString();
//        LanguageManager.OnVariableChanged();
//    }
//    [PunRPC]

//    public void ScoreUpdate1()
//    {
//        GameplayCanvasHandlerNetwork.Instance.player1Points.variableText = PawnMoverNetwork.Instance.playerScores[1].Score.ToString();
//        LanguageManager.OnVariableChanged();
//    }
//    public int MovesByKing
//    {
//        get => _movesByKing;
//        set
//        {
//            _movesByKing = value;
//            Score++;
//        }
//    }
//    public int MovesByPawn
//    {
//        get => _movesByPawn;
//        set
//        {
//            _movesByPawn = value;
//            Score++;
//        }
//    }

//    public int KillsByKing
//    {
//        get => _killsByKing;
//        set
//        {
//            _killsByKing = value;
//            Score++;
//        }
//    }
//    public int KillsByPawn
//    {
//        get => _killsByPawn;
//        set
//        {
//            _killsByPawn = value;
//            Score++;
//        }
//    }

//    public int Promotion
//    {
//        get => _promotion;
//        set
//        {
//            _promotion = value;
//            Score++;
//        }
//    }


//    public int TotalTime
//    {
//        get => _time;
//        set
//        {
//            _time = value;
//            Score++;
//        }
//    }

//    #endregion
//}

