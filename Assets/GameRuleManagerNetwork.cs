using Photon.Pun;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class GameRuleManagerNetwork : MonoBehaviour
{

    public GameObject pauseButtonForOnlineMode;
    public GameObject pauseButtonForAiMode;
    public bool OnlineMode=true;
    #region Singleton

    public static GameRuleManagerNetwork Instance;
    private PhotonView photonView;
    public float TimerStore { get; set; }
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        MyAwake();
    }
    private void Start()
    {
        photonView = GetComponent<PhotonView>();
         SetBool();
         pauseButtonForOnlineMode =ManagerHandler.Instance.PauseButtonForOnline;
        pauseButtonForAiMode = ManagerHandler.Instance.PlayerButtonForAi;
        //PausePanelButtonVisibility();
    }
    public void SetBool()
    {
        AlwaysOnCanvas.Instance.onlineMode = true;
        AlwaysOnCanvas.Instance.AiMode = false;
        AlwaysOnCanvas.Instance.HumanMode = false;
        AlwaysOnCanvas.Instance.CheckPauseStatus = false;
    }

    #endregion

    public bool captureBackwards;
    public bool doKingPromotionBetweenFlow;
    public bool flyingKingMovement;
    public bool breakFlowWhenPromoted;

    public float gameTime;
    public NetworkScriptHandler networkScriptHandler;
    
    private void MyAwake()
    {
        AudioManager.Instance.PlayGameMusic();
        gameTime = ManagerHandler.Instance.dataManager.TimeLimit;
        switch (ManagerHandler.Instance.dataManager.gameRules)
        {
            case GameRules.Brazilian:
                flyingKingMovement = true;
                captureBackwards = true;
                doKingPromotionBetweenFlow = false;
                breakFlowWhenPromoted = false;
                break;
            case GameRules.Russian:
                flyingKingMovement = true;
                captureBackwards = true;
                doKingPromotionBetweenFlow = true;
                breakFlowWhenPromoted = false;
                break;
            case GameRules.English:
                flyingKingMovement = false;
                captureBackwards = false;
                doKingPromotionBetweenFlow = true;
                breakFlowWhenPromoted = true;
                break;
        }
        
    }

    //public void PausePanelButtonVisibility()
    //{
    //    pauseButtonForOnlineMode.gameObject.SetActive(true);
    //    pauseButtonForAiMode.gameObject.SetActive(false);

    //}
    public void PausePanelButtonVisibility()
    {
        if (PhotonNetwork.InRoom)
        {
            // Call the RPC method
            Debug.Log("Online Mode");
            photonView.RPC(nameof(SetPauseButtons), RpcTarget.All, true, false);
        }
        else
        {
            // Directly set the buttons for single player mode
            pauseButtonForOnlineMode.SetActive(true);
            pauseButtonForAiMode.SetActive(false);
        }

    }
    [PunRPC]
    void SetPauseButtons(bool onlineModeActive, bool aiMode)
    {
        pauseButtonForOnlineMode.SetActive(true);
        pauseButtonForAiMode.SetActive(false);
    }
}
