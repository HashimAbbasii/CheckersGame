using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PawnMover : MonoBehaviour
{
    public List<PlayerScore> playerScores = new();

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
    public GameObject FirstClickTile;
    public GameObject FirstClickPawn;
    public AIPawnMover AIMOVE;
    public AIPawnsGenerator AIPawnsGenerator;

    public static PawnMover Instance { get; set; }

    private void Awake()
    {
        Instance = this;
        AIPawnsGenerator=AIPawnsGenerator.GetComponent<AIPawnsGenerator>();
        pawnMoveValidator = GetComponent<PawnMoveValidator>();
        moveChecker = GetComponent<MoveChecker>();
        promotionChecker = GetComponent<PromotionChecker>();
        turnHandler = GetComponent<TurnHandler>();
        cpuPlayer = GetComponent<CPUPlayer>();
      



    }

    private void Start()
    {
        //AIPawnMover.
        for (var i = 0; i < 2; i++)
        {
            PlayerScore playerScore = new();
            playerScores.Add(playerScore);
        }

       // StartCoroutine(delayPawn());
       // IntialMovePawn();
    }
    IEnumerator delayPawn()
    {
        yield return new WaitForSecondsRealtime(1f);
        FirstClickPawn = AIPawnsGenerator.pawnSelected[0];
        IntialMovePawn();
    }
    public void PawnClicked(GameObject pawn)
    {
        Debug.Log("PAwnClicked");

        turnHandler.SetTimerBool(true);
        if (!CanPawnBeSelected(pawn))
        {
            return;

        }
        if (pawn != lastClickedPawn)
        {
            SelectPawn(pawn);

        }
        else
        {
            UnselectPawn();

        }
    }

    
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
        if (moveChecker.PawnsHaveCapturingMove(turn) &&!moveChecker.PawnHasCapturingMove(pawn))
        {
            return false;
        }
        return true;
    }

    private void SelectPawn(GameObject pawn)
    {
        Debug.Log("PawnSelected");

        if (lastClickedPawn != null)
        {
            UnselectPawn();
        }
        lastClickedPawn = pawn;
        AddPawnSelection();
        // GameAudio.PlayButtonClickSound();
        ManagerHandler.Instance.audioManager.ButtonClicked();
    }

    private void AddPawnSelection()
    {
        lastClickedPawn.GetComponent<IPawnProperties>().AddPawnSelection();

        Debug.Log("PawnSelected");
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
    private void RemoveLastClickedPawnSelectionIntial()
    {
        FirstClickPawn.GetComponent<IPawnProperties>().RemovePawnSelection();
    }

    private PawnColor GetPawnColor(GameObject pawn)
    {
        return pawn.GetComponent<IPawnProperties>().PawnColor;
    }

    public void TileClicked(GameObject tile)
    {
        //TODO: Add available moves highlight.
        if (!CanTileBeClicked())
        {
            ///////...........ITS Work only when u click on wrong Block.................//
            return;
        }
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

    public void IntialMovePawn()
    {
        SendMoveToCpuIntial();
        ChangeMovedPawnParentIntial();
        StartCoroutine(AnimatePawnMoveIntial());
        RemoveLastClickedPawnSelectionIntial();
    }

    public void IntialAssignment()
    {
        if (IsMoveNoncapturingAndValid())
        {
            MovePawn();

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
        var toIndex = lastClickedTile.GetComponent<TileProperties>().GetTileIndex();
        cpuPlayer.DoPlayerMove(new Move(fromIndex, toIndex));
    }
    private void SendMoveToCpuIntial()
    {
        if (!ShouldMoveBeSentToCPUIntial())
        {
            return;
        }
        //....................KHA PAR JANA HAIN AUR KHA SY JANA HAIN.........................//
        var fromIndex = FirstClickPawn.GetComponent<IPawnProperties>().GetTileIndex();
        var toIndex = FirstClickTile.GetComponent<TileProperties>().GetTileIndex();
        cpuPlayer.DoPlayerMove(new Move(fromIndex, toIndex));
    }
    private bool ShouldMoveBeSentToCPU()
    {
        return cpuPlayer != null && cpuPlayer.enabled && GetPawnColor(lastClickedPawn) == PawnColor.Black;
    }
    private bool ShouldMoveBeSentToCPUIntial()
    {
        return cpuPlayer != null && cpuPlayer.enabled && GetPawnColor(FirstClickPawn) == PawnColor.Black;
    }

    private void ChangeMovedPawnParent()
    {
        lastClickedPawn.transform.SetParent(lastClickedTile.transform);
    }
    private void ChangeMovedPawnParentIntial()
    {
        lastClickedPawn.transform.SetParent(FirstClickTile.transform);
    }

    private IEnumerator AnimatePawnMove()
    {

        //////////// ---------------- Move ---------------------- ///////////////////

        var pawnProperties = lastClickedPawn.GetComponent<IPawnProperties>();


        if( turnHandler.GetTurn() == PawnColor.Black )
        {
            if (pawnProperties.IsKing)
            {
                PawnMover.Instance.playerScores[0].MovesByKing++;
            }
            else
            {
                PawnMover.Instance.playerScores[0].MovesByPawn++;
            }

        }
        else
        {
            if (pawnProperties.IsKing)
            {
                PawnMover.Instance.playerScores[1].MovesByKing++;
            }
            else
            {
                PawnMover.Instance.playerScores[1].MovesByPawn++;
            }

        }









     
        //////////// ---------------- Move ---------------------- ///////////////////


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




    private IEnumerator AnimatePawnMoveIntial()
    {

        //////////// ---------------- Move ---------------------- ///////////////////

        var pawnProperties = FirstClickPawn.GetComponent<IPawnProperties>();


        if (turnHandler.GetTurn() == PawnColor.Black)
        {
            if (pawnProperties.IsKing)
            {
                PawnMover.Instance.playerScores[0].MovesByKing++;
            }
            else
            {
                PawnMover.Instance.playerScores[0].MovesByPawn++;
            }

        }
        else
        {
            if (pawnProperties.IsKing)
            {
                PawnMover.Instance.playerScores[1].MovesByKing++;
            }
            else
            {
                PawnMover.Instance.playerScores[1].MovesByPawn++;
            }

        }







        //////////// ---------------- Move ---------------------- ///////////////////


        isPawnMoving = true;
        var targetPosition = FirstClickPawn.transform.parent.position;
        yield return MoveHorizontalIntial(targetPosition);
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

    private IEnumerator MoveHorizontalIntial(Vector3 targetPosition)
    {
        var pawnTransform = FirstClickPawn.transform;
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

        //////////// ---------------- Capture ---------------------- ///////////////////

        var pawnProperties = lastClickedPawn.GetComponent<IPawnProperties>();


        if (turnHandler.GetTurn() == PawnColor.Black)
        {
            if (pawnProperties.IsKing)
            {
                PawnMover.Instance.playerScores[0].KillsByKing++;
            }
            else
            {
                PawnMover.Instance.playerScores[0].KillsByPawn++;
            }

        }
        else
        {
            if (pawnProperties.IsKing)
            {
                PawnMover.Instance.playerScores[1].KillsByKing++;
            }
            else
            {
                PawnMover.Instance.playerScores[1].KillsByPawn++;
            }

        }


        //////////// ---------------- Capture ---------------------- ///////////////////
        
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
            // Check promotion if allowed during capturing
            if (GameRuleManager.Instance.doKingPromotionBetweenFlow)
            {
                _hasPromoted = promotionChecker.CheckPromotion(lastClickedPawn);
            }

            if (GameRuleManager.Instance.breakFlowWhenPromoted)
            {
                // End turn if promoted
                if (_hasPromoted)
                {
                    EndTurn();
                    return;
                }

                // Check promotion again if not promoted earlier
                var isPromoted = promotionChecker.CheckPromotion(lastClickedPawn);
                if (isPromoted)
                {
                    EndTurn();
                    return;
                }

                // Continue with multi-capture or end turn
                MulticaptureOrEndTurn();
            }
            else
            {
                // Handle multi-capture without breaking flow on promotion
                MyCheckMultiCaptureOrEndTurn();
            }
        }
        else
        {
            // Handle non-capturing move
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



[Serializable]
public class PlayerScore
{
    #region Score

    private int _score;
    private int _movesByKing;
    private int _movesByPawn;
    private int _killsByKing;
    private int _killsByPawn;
    private int _promotion;
    private int _time;

    public int Score
    {
        get => _score;
        set
        {
            _score = 200 * _killsByKing + 100 * _promotion + 100 * _killsByPawn + 50 * _movesByKing + 25 * _movesByPawn;

            if (_score < 0) _score = 0;

            if (PawnMover.Instance.turnHandler.GetTurn() == PawnColor.Black )
            {

                GameplayCanvasHandler.Instance.scoreTextPausePanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandler.Instance.scoreTextGameOverPanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandler.Instance.scoreTextYouWinPanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();


                ///////////////////////////////////////////////////////////////////////////////////////////////////

                GameplayCanvasHandler.Instance.scoreTextPlayer1PlayerVsPlayerPausePanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandler.Instance.scoreTextPlayer1VsPlayerGameOverPausePanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandler.Instance.scoreTextPlayer1VsPlayerYouWinPausePanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();


            }

            else if (PawnMover.Instance.turnHandler.GetTurn() == PawnColor.White)
            {
                ///////////////////////////////////////////////////////////////////////////////////////////////////

                GameplayCanvasHandler.Instance.scoreTextPlayer2PlayerVsPlayerPausePanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandler.Instance.scoreTextPlayer2VsPlayerGameOverPausePanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandler.Instance.scoreTextPlayer2VsPlayerYouWinPausePanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
            }





            if (PawnMover.Instance.turnHandler.GetTurn() == PawnColor.Black )
            {

                GameplayCanvasHandler.Instance.player0Points.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
            }

            else
            {
                GameplayCanvasHandler.Instance.player1Points.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
            }


        }
    }

    public int MovesByKing
    {
        get => _movesByKing;
        set
        {
            _movesByKing = value;
            Score++;
        }
    }
    public int MovesByPawn
    {
        get => _movesByPawn;
        set
        {
            _movesByPawn = value;
            Score++;
        }
    }

    public int KillsByKing
    {
        get => _killsByKing;
        set
        {
            _killsByKing = value;
            Score++;
        }
    }
    public int KillsByPawn
    {
        get => _killsByPawn;
        set
        {
            _killsByPawn = value;
            Score++;
        }
    }

    public int Promotion
    {
        get => _promotion;
        set
        {
            _promotion = value;
            Score++;
        }
    }


    public int TotalTime
    {
        get => _time;
        set
        {
            _time = value;
            Score++;
        }
    }

    #endregion
}