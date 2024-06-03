using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainSceneCanvasManager : MonoBehaviour
{
    public Animator TitleScreenAnimator;

    [Header("TopMenu")]
    public HorizontalLayoutGroup topMenu;
    public List<GameObject> buttons;
    public bool menuToggle;

    [Header("Bools")]
    public bool OnPointerDownBool = false;
    public bool fullscreenToggle = false;
    public bool soundToggle = false;
    public bool musicToggle = false;
    private bool isToggle = true;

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


    [Header("OnlinePlayInputFields")]
    public InputField lobbyInputField;
    public InputField createRoomInputField;


    public FullscreenWebGLManager fullScreenWebGLManager;

    public static MainSceneCanvasManager Instance { get; set; }

#if UNITY_WEBGL

    [DllImport("__Internal")]
    private static extern void closewindow();

    public void QuitAndClose()
    {
        Application.Quit();
        closewindow();
    }

#endif


    // public void Play(bool vsCPU)
    // {
    //     TitleScreenAnimator.SetTrigger("PlayGame");
    //     PlayerPrefs.SetInt("VsCPU", vsCPU ? 1 : 0);
    // }


    #region TopMenu
    public void MenuButtonToggle()
    {
        if (menuToggle)
        {
            menuToggle = false;
            StopAllCoroutines();
            StartCoroutine(AnimateTopMenu(false));
        }

        else
        {
            menuToggle = true;
            foreach (var button in buttons)
            {
                button.SetActive(true);
            }
            StopAllCoroutines();
            StartCoroutine(AnimateTopMenu(true));
        }
    }
    private IEnumerator AnimateTopMenu(bool toggle)
    {
#if UNITY_ANDROID
        buttons[2].gameObject.SetActive(false);
#endif

        float elapsedTime = 0;
        float percentageComplete = 0;

        if (toggle)
        {
            while (topMenu.spacing < -207f) //10f
            {
                elapsedTime += Time.deltaTime;
                percentageComplete = elapsedTime / 1.8f;
                topMenu.spacing = Mathf.Lerp(topMenu.spacing, 10f, percentageComplete);
                yield return new WaitForFixedUpdate();
            }
        }

        else
        {
            while (topMenu.spacing > -580f)
            {
                elapsedTime += Time.deltaTime;
                percentageComplete = elapsedTime / 1.8f;

                topMenu.spacing = Mathf.Lerp(topMenu.spacing, -580f, percentageComplete);
                yield return new WaitForFixedUpdate();
            }

            foreach (var button in buttons)
            {
                button.SetActive(false);
            }
        }
    }
    #endregion

    #region LanguageChange

    public void LanguageChange(int index)
    {
        ManagerHandler.Instance.gameManager.languageManager.LanguageSelect(index);
    }

    #endregion

    #region FullScreen
    private void Awake()
    {
        Instance = this;

        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            if (IsRunningOnAndroid())
            {
                fullScreenWebGLManager.EnterFullscreen();
            }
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


    #endregion

    #region TopMenuButtons


    public void ToggleBoolSound()
    {
        Debug.Log("ToggleBoolSound");
        soundToggle = !soundToggle;

        MyAudioManager.Instance.ToggleVFXSound(soundToggle);

        if (soundToggle)
        {
            soundBtn.image.sprite = OffSoundToggle;
        }
        else
        {
            soundBtn.image.sprite = OnSoundToggle;
        }
    }

    public void ToggleBoolMusic()
    {
        musicToggle = !musicToggle;
        MyAudioManager.Instance.ToggleMusicSound(musicToggle);

        if (musicToggle)
        {
            musicBtn.image.sprite = OffMusicToggle;
        }
        else
        {
            musicBtn.image.sprite = OnMusicToggle;
        }

    }

    public void OnPointerDown()
    {
        ToggleBoolean();
        ToggleBoolFullScreen(isToggle);
    }

    public void ToggleBoolean()
    {
        isToggle = !isToggle;
    }

    public void ToggleBoolFullScreen(bool isToggle)
    {

        if (isToggle)
        {
            ManagerHandler.Instance.gameManager.fullScreenWebGLManager.EnterFullscreen();
            fullScreenBtn.image.sprite = OnFullScreenToggle;
        }
        else
        {
            ManagerHandler.Instance.gameManager.fullScreenWebGLManager.ExitFullscreen();
            fullScreenBtn.image.sprite = OffFullScreenToggle;
        }
    }

    #endregion

    private void Start()
    {

#if UNITY_ANDROID
        Application.targetFrameRate = 60;
        fullScreenBtn.gameObject.SetActive(false);
#endif

        SetAI(false);

    }

    public void SelectGameMode(bool online)
    {
        ManagerHandler.Instance.networkManager.isOnlineGame = online;
    }

    public void SetAI(bool value)
    {
        ManagerHandler.Instance.dataManager.SetAI(value);
    }
    
    public void Play()
    {
        TitleScreenAnimator.SetTrigger("PlayGame");
    }
    
    public void Play(int difficulty)
    {
        ManagerHandler.Instance.dataManager.SetDifficulty(difficulty);
        TitleScreenAnimator.SetTrigger("PlayGame");
    }
    
    public void ExitGame()
    {
        Application.Quit();
    }

    public void ClearInputFields()
    {
        lobbyInputField.text = "";
        createRoomInputField.text = "";
    }
}

