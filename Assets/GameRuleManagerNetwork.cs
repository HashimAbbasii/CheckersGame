using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class GameRuleManagerNetwork : MonoBehaviour
{
    #region Singleton

    public static GameRuleManagerNetwork Instance;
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
}
