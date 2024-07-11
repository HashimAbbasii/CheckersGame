using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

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


        AudioManager.Instance.audioMixer.GetFloat("Music", out var mVal);
        AudioManager.Instance.audioMixer.GetFloat("VFX", out var vVal);

        if (mVal > -40)
        {
            //Music is On
            musicBtn.image.sprite = OnMusicToggle;
            BmusicBtn.image.sprite = BOnMusicToggle;
            musicToggle = true;


        }
        else
        {
            //Music is off
            musicBtn.image.sprite = OffMusicToggle;
            BmusicBtn.image.sprite = BOffMusicToggle;
            musicToggle = false;


        }

        if (vVal > -40)
        {

            soundBtn.image.sprite = OnSoundToggle;
            BsoundBtn.image.sprite = BOnSoundToggle;
            soundToggle = true;

        }
        else
        {
            soundBtn.image.sprite = OffSoundToggle;
            BsoundBtn.image.sprite = BOffSoundToggle;
            soundToggle = false;

        }
    }

    #endregion

    public bool captureBackwards;
    public bool doKingPromotionBetweenFlow;
    public bool flyingKingMovement;
    public bool breakFlowWhenPromoted;
    [Header("BottomMenuButtons")]
    public Button BsoundBtn;
    public Button BmusicBtn;
    public Button BfullScreenBtn;


    [Header("ButtonSprites")]
    public Sprite OnSoundToggle;
    public Sprite OffSoundToggle;
    public Sprite OnMusicToggle;
    public Sprite OffMusicToggle;
    public Sprite OnFullScreenToggle;
    public Sprite OffFullScreenToggle;


    [Header("TopMenuButtons")]
    public Button soundBtn;
    public Button musicBtn;
    public Button fullScreenBtn;


    [Header("Bools")]
    public bool fullscreenToggle = false;
    public bool soundToggle = false;
    public bool musicToggle = false;
    private bool isToggle = true;


    [Header("BottomButtonSprites")]
    public Sprite BOnSoundToggle;
    public Sprite BOffSoundToggle;
    public Sprite BOnMusicToggle;
    public Sprite BOffMusicToggle;
    public Sprite BOnFullScreenToggle;
    public Sprite BOffFullScreenToggle;


    [Header("Board Resolution")]
    public GameObject cameraPosition;
    public GameObject profile1;
    public GameObject profile2;

    public GameObject bottomPanel;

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
                    bottomPanel.gameObject.SetActive(true);
                    bottomPanel.gameObject.SetActive(true);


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

    public void ToggleBoolMusic()
    {

        // Debug.Log("ToggleBoolSound");
        musicToggle = !musicToggle;

        AudioManager.Instance.ToggleMusicSound(musicToggle);

        if (musicToggle)
        {
            // Debug.Log("true");
            //musicSoundToggleAnimator.Play("Music Anim Reverse");
            musicBtn.image.sprite = OnMusicToggle;
            BmusicBtn.image.sprite = BOnMusicToggle;
        }
        else
        {
            Debug.Log("false");
            //musicSoundToggleAnimator.Play("Music Anim");
            musicBtn.image.sprite = OffMusicToggle;
            BmusicBtn.image.sprite = BOffMusicToggle;
        }

    }


    public void MenuBoolSound()
    {
        soundToggle = !soundToggle;

        AudioManager.Instance.ToggleVFXSound(soundToggle);

        if (soundToggle)
        {
            //  Debug.Log("true");
            // VfxSoundToggleAnimator.Play("vfx sound Anim Reverse");
            soundBtn.image.sprite = OnSoundToggle;
            BsoundBtn.image.sprite = BOnSoundToggle;
        }
        else
        {
            //   Debug.Log("false");
            // VfxSoundToggleAnimator.Play("vfx sound Anim");
            soundBtn.image.sprite = OffSoundToggle;
            BsoundBtn.image.sprite = BOffSoundToggle;
        }
    }
}
