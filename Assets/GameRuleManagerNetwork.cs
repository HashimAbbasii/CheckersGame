using Photon.Pun;
using Photon.Realtime;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;


public class GameRuleManagerNetwork : MonoBehaviourPunCallbacks
{
    #region Singleton

    public static GameRuleManagerNetwork Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
           MyAwake();
           Debug.Log("Instance Null");
        }
        else
        {
            Debug.Log("Destroy");
            Destroy(this);
        }

    }

    #endregion

    private PhotonView photonView;
    public float TimerStore { get; set; }

    public GameObject pauseButtonForOnlineMode;
    public GameObject pauseButtonForAiMode;
    public bool OnlineMode=true;
    
    public bool captureBackwards;
    public bool doKingPromotionBetweenFlow;
    public bool flyingKingMovement;
    public bool breakFlowWhenPromoted;

    public float gameTime;
    public NetworkScriptHandler networkScriptHandler;

    private void MyAwake()
    {
        
        Debug.Log("Time Limit"+ ManagerHandler.Instance.dataManager.TimeLimit);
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
        AudioManager.Instance.PlayGameMusic();
    }


    private void Start()
    {
        Debug.Log("Start Chala");
        photonView = GetComponent<PhotonView>();
        SetBool(true,false,false,false);
        pauseButtonForOnlineMode = ManagerHandler.Instance.PauseButtonForOnline;
        pauseButtonForAiMode = ManagerHandler.Instance.PlayerButtonForAi;
        //PausePanelButtonVisibility();
    }
    public void SetBool(bool onlineMode, bool AiMode, bool HumanMode,bool CheckPauseStatus)
    {
        AlwaysOnCanvas.Instance.onlineMode = true;
        AlwaysOnCanvas.Instance.AiMode = false;
        AlwaysOnCanvas.Instance.HumanMode = false;
        AlwaysOnCanvas.Instance.CheckPauseStatus = false;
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
            pauseButtonForOnlineMode.SetActive(true);
            pauseButtonForAiMode.SetActive(false);
            // Call the RPC method
            Debug.Log("Online Mode");
          //  photonView.RPC(nameof(SetPauseButtons), RpcTarget.All, true, false);
        }
        else
        {
            // Directly set the buttons for single player mode
            //pauseButtonForOnlineMode.SetActive(true);
            //pauseButtonForAiMode.SetActive(false);
        }

    }
    [PunRPC]
    void SetPauseButtons(bool onlineModeActive, bool aiMode)
    {
        pauseButtonForOnlineMode.SetActive(true);
        pauseButtonForAiMode.SetActive(false);
    }
    public void LoadMenuScene()
    {
        AlwaysOnCanvas.Instance.menuToggle = false;
        AlwaysOnCanvas.Instance.StartAnimateCoroutine(false);
        AlwaysOnCanvas.Instance.gameStarted = false;
        SetBool(false, false, false, false);
        PhotonNetwork.LeaveRoom();
        //SceneManager.LoadScene("Menu", LoadSceneMode.Single);
    }
    public override void OnLeftRoom()
    {
        // Disconnect from the lobby
        PhotonNetwork.Disconnect();
    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        // Load the menu scene after disconnecting
        SceneManager.LoadScene("Menu", LoadSceneMode.Single);
    }
    private void OnDisable()
    {
        Debug.Log("On Disable Huya");
        //if (Instance == null)
        //{
        //    Instance = null; // Clear the instance reference
        //}
       // Destroy(gameObject); // Destroy the game object
      
    }
}
