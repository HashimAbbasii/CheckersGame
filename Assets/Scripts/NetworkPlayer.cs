using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Photon.Pun.Demo.PunBasics;
using UnityEngine;
using System;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;

public class NetworkPlayer : MonoBehaviour
{
    public PhotonView photonView;
  //  public TextMeshProUGUI player0Text;
   // public TextMeshProUGUI player1Text;

    public string playerName;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Player Created");

        NetworkGameManager.Instance.networkPlayers.Add(this);

        NetworkGameManager.Instance.networkPlayers = NetworkGameManager.Instance.networkPlayers.OrderBy(ch => ch.photonView.ViewID).ToList();

        foreach (var view in NetworkGameManager.Instance.networkPlayers.Where(vw => vw.photonView.IsMine))
        {
            PhotonNetwork.NickName = NetworkGameManager.Instance.networkPlayers.IndexOf(view).ToString();
            NetworkGameManager.Instance.myNetworkPlayer = view;
        }

        //............Text Mesh PRO......................//
        //player0Text.text=NetworkGameManager.Instance.playerScore[0].text;
        //player1Text.text = NetworkGameManager.Instance.playerScore[1].text;
        //GameObject taggedObject = GameObject.FindWithTag("Player1");
        //GameObject taggedObject1 = GameObject.FindWithTag("Player2");
        //player0Text.text = taggedObject.name;
        //player1Text.text = taggedObject1.name;
    }


    #region Score

    public int _score;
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

            if (PawnMoverNetwork.Instance.turnHandler.GetTurn()==PawnColor.Black)
            {

                photonView.RPC(nameof(UpdatePlayerScore), RpcTarget.AllBuffered);
            }
            if (PawnMoverNetwork.Instance.turnHandler.GetTurn() == PawnColor.White)
            {

               photonView.RPC(nameof(UpdatePlayerScore1), RpcTarget.AllBuffered);
            }

            if (PawnMoverNetwork.Instance.turnHandler.GetTurn() == PawnColor.Black)
            {

                GameplayCanvasHandlerNetwork.Instance.scoreTextPausePanel.variableText = NetworkGameManager.Instance.playerScore[0].text;
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandlerNetwork.Instance.scoreTextGameOverPanel.variableText = NetworkGameManager.Instance.playerScore[0].text;
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandlerNetwork.Instance.scoreTextYouWinPanel.variableText = NetworkGameManager.Instance.playerScore[0].text;
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandlerNetwork.Instance.scoreTextConnectionTimeoOutPanel.variableText = NetworkGameManager.Instance.playerScore[0].text;
                LanguageManager.OnVariableChanged();


                ///////////////////////////////////////////////////////////////////////////////////////////////////

                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer1PlayerVsPlayerPausePanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer1VsPlayerGameOverPausePanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer1VsPlayerYouWinPausePanel.variableText = _score.ToString();
                LanguageManager.OnVariableChanged();
                Debug.Log("Score" + _score);
                //NetworkGameManager.Instance.player0text.text = _score.ToString();
              //  photonView.RPC(nameof(UpdatePlayerScore), RpcTarget.AllBuffered);
                LanguageManager.OnVariableChanged();
                //  player0Text.text= _score.ToString();


            }

            if (PawnMoverNetwork.Instance.turnHandler.GetTurn() == PawnColor.White)
            {
                ///////////////////////////////////////////////////////////////////////////////////////////////////

                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer2PlayerVsPlayerPausePanel.variableText = NetworkGameManager.Instance.playerScore[1].text;
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer2VsPlayerGameOverPausePanel.variableText = NetworkGameManager.Instance.playerScore[1].text;
                LanguageManager.OnVariableChanged();
                GameplayCanvasHandlerNetwork.Instance.scoreTextPlayer2VsPlayerYouWinPausePanel.variableText = NetworkGameManager.Instance.playerScore[1].text;
             //   photonView.RPC(nameof(UpdatePlayerScore1), RpcTarget.AllBuffered);
                LanguageManager.OnVariableChanged();
            }





            if (PawnMoverNetwork.Instance.turnHandler.GetTurn() == PawnColor.Black)
            {
                ////photonView.RPC(nameof(ScoreUpdate), RpcTarget.AllBuffered);
                ////  GameplayCanvasHandlerNetwork.Instance.player0Points.variableText = _score.ToString();
                //Debug.Log("Score" + _score);
                //NetworkGameManager.Instance.player0text.text=_score.ToString();
                //LanguageManager.OnVariableChanged();
                ////  player0Text.text= _score.ToString();
                //photonView.RPC(nameof(UpdatePlayerScore), RpcTarget.All);

            }

            else
            {
                //Debug.Log("Score1" + _score);
                ////photonView.RPC(nameof(ScoreUpdate1), RpcTarget.AllBuffered);
                //NetworkGameManager.Instance.player1text.text = _score.ToString();
                //LanguageManager.OnVariableChanged();
                ////player1Text.text = _score.ToString();
                //photonView.RPC(nameof(UpdatePlayerScore1), RpcTarget.AllBuffered);
                //NetworkGameManager.Instance.playerScore[1].text= _score.ToString();
                //GameplayCanvasHandlerNetwork.Instance.player1Points.variableText = _score.ToString();
                //LanguageManager.OnVariableChanged();
            }


        }
    }
    [PunRPC]
    public void UpdatePlayerScore()
    {
        NetworkGameManager.Instance.playerScore[0].text = _score.ToString();
    }
    [PunRPC]
    public void UpdatePlayerScore1()
    {
        NetworkGameManager.Instance.playerScore[1].text = _score.ToString();
    }


    [PunRPC]
    public void ScoreUpdate()
    {
       // GameplayCanvasHandlerNetwork.Instance.player0Points.variableText = networkPlayers[0].Score.ToString();
        //LanguageManager.OnVariableChanged();
    }
    [PunRPC]

    public void ScoreUpdate1()
    {
        //GameplayCanvasHandlerNetwork.Instance.player1Points.variableText = networkPlayers[1].Score.ToString();
        //LanguageManager.OnVariableChanged();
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
