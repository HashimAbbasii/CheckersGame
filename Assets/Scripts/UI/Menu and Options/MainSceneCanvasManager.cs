using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Security.Cryptography;
using Assets.SimpleLocalization.Scripts;
using System.Threading;
using Photon.Pun;
//using WebSocketSharp;


public class MainSceneCanvasManager : MonoBehaviour
{
    public Animator TitleScreenAnimator;
    [Header("MainMenuTimeModeSelection")]
    public LocalizedTextTMP TimeText;
    public LocalizedTextTMP TimeTextOnline;
    public Image TimerIcon;
    public Sprite blitzImage;
    public Sprite rapidImage;
    public Sprite classicImage;
    public Sprite unlimitedImage;

    [Header("Panels")]
    public GameObject onlineMode;
    public GameObject LobbyPanel;
    public GameObject ConnectingPanel;
    public GameObject CreateRoomPanel;
    public GameObject SelectRulePanel;
    public GameObject SelectRulePanelOffline;
    public GameObject difficultySelection;
    public GameObject timerSelecPanelOffline;
    public GameObject TimeSelectPanels;
    public GameObject InsideRoom;
    public GameObject playButton;
    public GameObject RoomList;
    public GameObject MainMenu;

    [Header("Refernce Text")]
    public TextMeshProUGUI refernceText;

    [Header("Photon Manager Instance")]
    public PlayerEntry playerListItemPrefab;
    public RectTransform playerListItemParent;



    [Header("OnlinePlayInputFields")]
    public InputField lobbyInputField;
    public InputField createRoomInputField;

    [Header("Input Field")]
    public InputField userName;
    public Button InputLogin;
    public Button CreateRoomButton;
    public InputField roomNameText;

    [Header("Timer")]
    public string referenceMode;
    public string referenceTime;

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
    private void Update()
    {
        if (string.IsNullOrEmpty(userName.text))
        {
            InputLogin.interactable = false;
        }
        else
        {
            InputLogin.interactable = true;
        }
        if (string.IsNullOrEmpty(createRoomInputField.text))
        {
            CreateRoomButton.interactable = false;
        }
        else
        {
            CreateRoomButton.interactable = true;
        }
    }
    public void BackFromPlayerList()
    {
        ManagerHandler.Instance.photonManager.BackFromPlayerList();
    }
    //public void BackFromRoomList()
    //{
    //    PhotonManager.BackFromRoomList();
    //}
    public void BackFromRoomList()
    {
        if (PhotonNetwork.InLobby)
        {
            PhotonNetwork.LeaveLobby();

        }
        //ActiveMyPanel(LobbyPanel.name);
    }
    public void RoomListButtonClick()
    {
        ManagerHandler.Instance.audioManager.ButtonClicked();
        LobbyPanel.gameObject.SetActive(false);
        ManagerHandler.Instance.photonManager.RoomListBtnClicked();
    }

    public void TimeSelectPanel()
    {
        ManagerHandler.Instance.audioManager.ButtonClicked();
        SelectRulePanel.gameObject.SetActive(false);

        TimeSelectPanels.gameObject.SetActive(true);
    }
    public void CreateRoomOn()
    {
        ManagerHandler.Instance.audioManager.ButtonClicked();
        LobbyPanel.gameObject.SetActive(false);
        CreateRoomPanel.gameObject.SetActive(true);
    }

    public void OnLoginClick()
    {
        ManagerHandler.Instance.photonManager.OnLoginClick();
        ManagerHandler.Instance.audioManager.ButtonClicked();
        
    }
    public void SelectGameRule()
    {
        LobbyPanel.gameObject.SetActive(false);
        ManagerHandler.Instance.audioManager.ButtonClicked();
        CreateRoomPanel.gameObject.SetActive(false);
        SelectRulePanel.gameObject.SetActive(true);


    }
    public void OnClickRoomCreate()
    {
        ManagerHandler.Instance.audioManager.ButtonClicked();
        ManagerHandler.Instance.photonManager.OnClickRoomCreate();
        ManagerHandler.Instance.networkManager.isOnlineGame = true;
    }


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

   

    private void Start()
    {

#if UNITY_ANDROID
        Application.targetFrameRate = 60;
#endif

        SetAI(false);
        InputLogin.interactable = false;
        CreateRoomButton.interactable = false;

    }

    public void SelectGameMode(bool online)
    {
        ManagerHandler.Instance.networkManager.isOnlineGame = online;
        ManagerHandler.Instance.dataManager.playerNames.Clear();
    }

    public void SelectTimeLimit(float value)
    {
        ManagerHandler.Instance.dataManager.SetTimer(value * 60f);
        TimeModeSelection(value);
    }

    public void TimeModeSelection(float mode)
    {
        if (mode == 5)
        {
            TimeText.LocalizationKey = "MainMenu.Blitz";
            LanguageManager.OnVariableChanged();
            TimerIcon.sprite = blitzImage;
        }
        else if (mode == 15)
        {
            TimeText.LocalizationKey = "MainMenu.Rapid";
            LanguageManager.OnVariableChanged();
            TimerIcon.sprite = rapidImage;
        }
        else if (mode == 45)
        {
            TimeText.LocalizationKey = "MainMenu.Classic";
            LanguageManager.OnVariableChanged();
            TimerIcon.sprite = classicImage;
        }
        else if (mode == -1)
        {
            TimeText.LocalizationKey = "MainMenu.Unlimited";
            LanguageManager.OnVariableChanged();
            TimerIcon.sprite = unlimitedImage;
        }

    }


    public void SetAI(bool value)
    {
        ManagerHandler.Instance.dataManager.SetAI(value);
    }
    public void BoolSetForHuman()
    {
        AlwaysOnCanvas.Instance.HumanMode=true;
    }
    public void BoolSetForAi()
    {
        AlwaysOnCanvas.Instance.AiMode = true;
    }

    public void Play()
    {
       StartCoroutine(LoadScene());
        Debug.Log("Play Button");
        //TitleScreenAnimator.SetTrigger("PlayGame");

    }
    
    public void Play(int difficulty)
    { 
        ManagerHandler.Instance.dataManager.SetDifficulty(difficulty);
       
        //TitleScreenAnimator.SetTrigger("PlayGame");
        AlwaysOnCanvas.Instance.gameStarted = true;
        AlwaysOnCanvas.Instance.StartAnimateCoroutine(false);   
        AlwaysOnCanvas.Instance.menuToggle = false;

        StartCoroutine(LoadScene());
    }

    public void GameStart()
    {
        AudioManager.Instance.PlayGameMusic();
    }
    //public void PlayGameMusic()
    //{
    //    if (musicAudioSource.isPlaying)
    //        musicAudioSource.Stop();
    //    musicAudioSource.clip = gameMusic;

    //    musicAudioSource.loop = true;
    //    musicAudioSource.Play();
    //}

    private IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(0.5f);
        Debug.Log("Starting LoadScene coroutine");
        if (ManagerHandler.Instance.networkManager.isOnlineGame)

        {
            ManagerHandler.Instance.dataManager.UserName = MainSceneCanvasManager.Instance.userName.text;
            yield return new WaitForSecondsRealtime(0.5f);
            Debug.Log("Online Mode");
            PhotonNetwork.LoadLevel(2);
        }
        else
        {
            SceneManager.LoadSceneAsync(ManagerHandler.Instance.dataManager.offlineScene, LoadSceneMode.Single);
        }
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


    public void ConfirmGameRules()
    {
        SelectRulePanelOffline.gameObject.SetActive(false);

        if (ManagerHandler.Instance.dataManager.vsAI)
        {
            difficultySelection.gameObject.SetActive(true);
        }
        else
        {
            timerSelecPanelOffline.gameObject.SetActive(true);
        }
    }
}

