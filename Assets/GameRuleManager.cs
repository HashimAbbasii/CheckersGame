using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class GameRuleManager : MonoBehaviour
{
    #region Singleton

    public static GameRuleManager Instance;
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


    [Header("Board Resolution")]
    public GameObject cameraPosition;
    public GameObject profile1;
    public GameObject profile2;

    public float gameTime;

    private void MyAwake()
    {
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


    private void Update()
    {
        StartCoroutine(CheckResolution());
    }

    IEnumerator CheckResolution()
    {
        yield return null;
        float ratio = (Screen.width * 1f / Screen.height);
        //  testtext.text = ratio.ToString();
        // Debug.Log("Apllication PlatForm" + Application.platform);

        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            //  Debug.Log("Check");
            var width = Screen.width;
            var height = Screen.height;

            if (width / height < 1)
            {
                ratio = (Screen.width * 1f / Screen.height);
            }

#if UNITY_WEBGL

            if (IsRunningOnAndroid() || IsRunningOniOS())
            {

                if (ratio < 1)  //_ratio  Portrait Android/iOS
                {
                    var cameraPositionTransform = cameraPosition.transform;
                    cameraPositionTransform.position = new Vector3(cameraPositionTransform.position.x, 5.3f, cameraPositionTransform.position.z);


                }
            }


#endif

        }
    }


    public bool IsRunningOnAndroid()
    {
        return SystemInfo.operatingSystem.ToLower().Contains("android");

    }
    public bool IsRunningOniOS()
    {
        return SystemInfo.operatingSystem.ToLower().Contains("iphone") ||
               SystemInfo.operatingSystem.ToLower().Contains("ipad") ||
               SystemInfo.operatingSystem.ToLower().Contains("ios");
    }


}
