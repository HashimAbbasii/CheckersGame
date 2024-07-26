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
using Photon.Realtime;
using Random = UnityEngine.Random;
using Photon.Pun.Demo.PunBasics;
//using WebSocketSharp;


public class MainSceneCanvasManager : MonoBehaviourPunCallbacks
{
    public GameObject photon;
    public PhotonManager PhotonManager;
    //[Header("Splash Screen Loading")]
    //public GameObject loadingSplashScreen;

    #region _Adaption Variable 
    [Header("Variable")]
    public GameObject LoadingSplashScreen;



    #endregion



    [Header("Bottom Panel")]
    public GameObject bottomPanel;

    [Header("Main Menu")]
    public GameObject mainMenuLogo;
    public GameObject mainMenuButtons;

    [Header("Difficulty Selection Panel")]
    public GameObject difficultyTopButton;
    public GameObject difficultyAllButton;

    [Header("Time Selection Panel")]
    public GameObject TimeallButton;

    [Header("Select Game Rule")]
    public GameObject SelectgameRules;
    public GameObject SelectBackGround;
    public GameObject SelectFeature;
    public GameObject NextButton;

    [Header("Online Mode Input Field")]
    public GameObject InputArea;
    public GameObject EnterName;
    public TextMeshProUGUI enterNameText;
    public GameObject LoginButtonOnlineMode;




    [Header("Lobby Online Mode")]
    public GameObject LobbyLogo;
    public GameObject LobbyButton;

    [Header("Online Mode Create Room")]
    public GameObject InputAreaCreateRoom;
    public GameObject EnterNameCreateRoom;
    public TextMeshProUGUI enterNameTextCreateRoom;
    public GameObject LoginButtonOnlineModeCreateRoom;

    [Header("Online Mode Inside Room")]

    public GameObject ScrollView;
    public GameObject HeadingText;
    public TextMeshProUGUI headingSet;
    public GameObject SearchBar;


    [Header("Online Mode Inside Room")]

    public GameObject ScrollViewInsideRoom;
    public GameObject HeadingTextInsideRoom;
    public TextMeshProUGUI headingSetInsideRoom;
    //public GameObject SearchBar;

    [Header("Select Game Rule")]
    public GameObject SelectgameRulesOnline;
    public GameObject SelectBackGroundOnline;
    public GameObject SelectFeatureOnline;
    public GameObject NextButtonOnline;


    [Header("Time Selection For Online")]
    public GameObject TimeallButtonOnline;




    //...................For LandScape Mode........................//

    public GameObject toggleButton;
    public GameObject bottomPanelForLandScape;
    public GameObject LocalizationLandScape;
    public GameObject SoundLandScape;
    public GameObject MusicLandScape;
    public GameObject InfoLandScape;

    [Header("LandScape For Splash Screen")]
   // public GameObject logoSplashLandScape;

    [Header("MainMenuForLandscape")]
    public GameObject logoMainMenuLandScape;
    public GameObject ButtonMainMenuLandScape;

    [Header("Offline Mode Landscape")]
    public GameObject LogoOnlineModeLandScape;
    public GameObject OfflineModeButtonLandScape;

    public TextMeshProUGUI humanText;
    public TextMeshProUGUI ComputerText;

    [Header("Select GameRule Landscape")]
    public GameObject gameRulesLandScape;
    public GameObject FeatureLandScape;
    public GameObject BackGroundLandScape;
    public GameObject nextLandScape;
    public TextMeshProUGUI nextFont;

    [Header("Difficulty Selection Panel")]
    public GameObject TopButtonLandScape;
    public GameObject AllButtonLandScape;
    public GameObject headingForDifficulty;


    [Header("Time Selection")]
    public GameObject AllButtonTimeLandScape;
    public GameObject HeadingForTimer;

    [Header("Bottom Panel Landscape")]
    public GameObject BottomLandScape;
    public GameObject infoLandScape;
    public GameObject MusicLandScapeBottom;
    public GameObject SoundLandScapeBottom;


    [Header("Enter Name")]
    public GameObject InputFieldForHorizontal;
    public GameObject LoginButtonHorizontal;
    //public GameObject PlaceHolder;
    //public GameObject EnterNameLandscape;
    public TextMeshProUGUI FontSizeEnterName;

    //public GameObject LoginButtonForLandScape;
    //public TextMeshProUGUI loginTextForLandscape;

    [Header("Portrait Lobby")]
    public GameObject LogoLobbyForPortrait;
    public GameObject LobbyButtonPortrait;



    [Header("Online Lobby For Horizontal")]
    public GameObject logoLobbyLandScape;
    public GameObject ButtonsLandscape;


    [Header("DropDown")]
    public GameObject DropDownHorizontal;

   

    //..........................LandScape Ended Variable.................................//







    public Animator TitleScreenAnimator;
    [Header("MainMenuTimeModeSelection")]
    public LocalizedTextTMP TimeText;
    public LocalizedTextTMP TimeTextOnline;
    public Image TimerIcon;
    public Sprite blitzImage;
    public Sprite rapidImage;
    public Sprite classicImage;
    public Sprite unlimitedImage;

    public bool OnPointerDownBool = false;

    [Header("BottomMenuButtons")]
    public Button BsoundBtn;
    public Button BmusicBtn;
    public Button TutorialBtn;
    public Button LanguageBtn;

    [Header("OnlinePlayButtons")]
    public GameObject createRoomBtn;
    public GameObject roomListRoomBtn;

    [Header("TutorialPanels")]
    public GameObject tutorialPanel;
    public GameObject tutorialPanelPortrait;
    public GameObject tutorialPanelLandScape;
    public bool tutorialPanelActiveButtonPressed = false;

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

    [Header("WebGL TopBars")]
    public GameObject onlinePlay;
    public GameObject createRoom;
    public GameObject findRoom;
    public GameObject difficultyLevel;
    public GameObject DifficultyText;
    public GameObject LobbyPanelText;
    public GameObject CreateRoomText;
    public GameObject FindRoomText;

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

    [Header("WebGL ScalingElements")]
    public GameObject RoomListSearchBar;
    public GameObject RoomListScrollView;

    public GameObject PlayBtnInsideRoomPanel;
    public GameObject keyboardPanel;


    [Header("TestTexts")]
    public TextMeshProUGUI testtext;
    public TextMeshProUGUI testtext2;
    public TextMeshProUGUI testtext3;
    public TMP_Dropdown dropdown;

    [Header("BottomMenuGameObject")]
    public GameObject BottomMenu;
    public GameObject buttonsPanel;

    [Header("WebGL ScalingElements")]
    public GameObject LoadingPanel;
    public GameObject keysParent;
    public Image keyboardPanelImg;
    public Image keyboardPanelImg2;
    public GameObject keyboardCanvas;

    public FullscreenWebGLManager fullScreenWebGLManager;

    public static MainSceneCanvasManager Instance { get; set; }


    [Header("Game Rules and Mode Related")]
    public GameRules gameRules;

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
        PhotonManager= photon.GetComponent<PhotonManager>();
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
        StartCoroutine(RotateCameraAndCanvas());
    }
    public void BackFromPlayerList()
    {
        PhotonManager.BackFromPlayerList();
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
        PhotonManager.RoomListBtnClicked();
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
        PhotonManager.OnLoginClick();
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
        PhotonManager.OnClickRoomCreate();
        ManagerHandler.Instance.networkManager.isOnlineGame = true;
    }

    public void ButtonClickAudioPlay()
    {
        AudioManager.Instance.ButtonClicked();
    }

    #region LanguageChange

    public void LanguageChange(int index)
    {
        ManagerHandler.Instance.gameManager.languageManager.LanguageSelect(index);
    }
    public void LanguageChangeForAndoid(int index)
    {
        ManagerHandler.Instance.gameManager.languageManager.LanguageSelectForAndroid(index);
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
        AudioManager.Instance.ButtonClicked();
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
    public GameObject pauseButtonForAi;
    public GameObject pauseButtonForOnline;


    public void Play()
    {
       StartCoroutine(LoadScene());
        Debug.Log("Play Button");

        AlwaysOnCanvas.Instance.gameStarted = true;
        AlwaysOnCanvas.Instance.StartAnimateCoroutine(false);
        AlwaysOnCanvas.Instance.menuToggle = false;
       // AlwaysOnCanvas.Instance.CheckPauseStatus = true;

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
    public void LevelStatusAudio()
    {
        AudioManager.Instance.PlayGameMusic();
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
            AlwaysOnCanvas.Instance.OnlinePauseButton.gameObject.SetActive(true);
            AlwaysOnCanvas.Instance.HumanPause.gameObject.SetActive(true);
            ManagerHandler.Instance.dataManager.UserName = MainSceneCanvasManager.Instance.userName.text;
            yield return new WaitForSecondsRealtime(0.5f);
            Debug.Log("Online Mode");
            PhotonNetwork.LoadLevel(2);
        }
        else
        {
            AlwaysOnCanvas.Instance.CheckPauseStatus = true;
           AlwaysOnCanvas.Instance.HumanPause.gameObject.SetActive(true);
            AlwaysOnCanvas.Instance.OnlinePauseButton.gameObject.SetActive(true);
            SceneManager.LoadSceneAsync(ManagerHandler.Instance.dataManager.offlineScene, LoadSceneMode.Single);
        }
    }

    public void WhiteMode()
    {
       // if (AlwaysOnCanvas.Instance.AiMode)
        {
            SetMode(GameMode.WhiteMode);

        }
    }
    public void BlackMode()
    {
        //if (AlwaysOnCanvas.Instance.AiMode)
        //{
            Debug.Log("Ai Mode Set Color");

            SetMode(GameMode.BlackMode);
        

    }

    public void RandomMode()
    {
       // if (AlwaysOnCanvas.Instance.AiMode)
        {

            GameMode randomMode = Random.Range(0, 2) == 0 ? GameMode.BlackMode : GameMode.WhiteMode;
            SetMode(randomMode);
        }
    }
    public void AIMode()
    {
       AlwaysOnCanvas.Instance.AiMode = true;
    }
    private void SetMode(GameMode mode)
    {
        //currentMode = mode;
        DataManager.Instance.currentMode = mode;
        Debug.Log($"Current Mode: {DataManager.Instance.currentMode}");

        // Add your mode handling logic here
        switch (DataManager.Instance.currentMode)
        {
            case GameMode.BlackMode:
                // Handle Black Mode
                break;
            case GameMode.WhiteMode:
                // Handle White Mode
                break;
            case GameMode.RandomMode:
                // Handle Random Mode
                break;
        }

    }



    //..................Set the resolution of the Screen according to the LandScape or Portrait mode.....................//


    public IEnumerator RotateCameraAndCanvas()
    {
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


            if (IsRunningOnAndroid() || IsRunningOniOS())
            {
                    //  Debug.Log("Check Status Webgl");
                    //  keyboardCanvas.gameObject.SetActive(true);

                    //BottomMenu.gameObject.SetActive(true);
                    //buttonsPanel.gameObject.SetActive(false);

                    //onlinePlay.gameObject.SetActive(true);
                    //createRoom.gameObject.SetActive(true);
                    //findRoom.gameObject.SetActive(true);
                    //difficultyLevel.gameObject.SetActive(true);
                    //DifficultyText.gameObject.SetActive(true);


                    // LobbyPanelText.gameObject.SetActive(false);


                    if (ratio < 1)  //_ratio  Portrait Android/iOS
                    {
                        //.............Rect Transform Adjustment For Portrait............//


                        //Debug.LogError("Working");

                        //..................Splash Screen For Android..........................//
                        #region _For Splash Screen
                        RectTransform logoSplashScreen = LoadingSplashScreen.GetComponent<RectTransform>();
                        logoSplashScreen.localScale = new Vector3(0.7f, 0.7f, 0.7f);
                    //logoSplashScreen.sizeDelta = new Vector2(1229.909f, 409f);
                    //RectTransform BottomPanelRect = bottomPanel.GetComponent<RectTransform>();
                    //BottomPanelRect.sizeDelta = new Vector2(10030f, 210f);
                    //BottomPanelRect.anchoredPosition = new Vector2(0, 138f);
                    //bottomPanel.gameObject.SetActive(true);
                    #endregion

                    //...................For Main Menu After Scaling.................................//
                    #region _MainMenu
                        RectTransform mainMenuLogoRect = mainMenuLogo.GetComponent<RectTransform>();
                        RectTransform mainMenuButtonRect = mainMenuButtons.GetComponent<RectTransform>();
                        mainMenuLogoRect.anchoredPosition = new Vector2(1221.4f, 406.7144f);
                        mainMenuLogoRect.localScale = new Vector3(0.8f, 0.8f);
                        mainMenuButtonRect.localScale = new Vector3(2f, 2f, 2f);
                    #endregion


                    //............Buttom Panel For Android In Portrait .......................//
                    RectTransform buttonPanelForPortrait= BottomLandScape.GetComponent<RectTransform>();
                    buttonPanelForPortrait.anchoredPosition = new Vector2(0f, 100.4639f);
                    buttonPanelForPortrait.sizeDelta = new Vector2(1080f, 134.39f);

                    RectTransform LocalizationLandScapeRect = LocalizationLandScape.GetComponent<RectTransform>();

                    LocalizationLandScapeRect.localScale = new Vector3(1f, 1f, 1f);
                    LocalizationLandScapeRect.anchoredPosition = new Vector2(-337, 0);

                    RectTransform infoRect = infoLandScape.GetComponent<RectTransform>();
                    infoRect.anchoredPosition = new Vector2(-125, 0);
                    infoRect.localScale = new Vector3(1f, 1f, 1f);

                    RectTransform MusicLandScapeBottomRect = MusicLandScapeBottom.GetComponent<RectTransform>();
                    MusicLandScapeBottomRect.anchoredPosition = new Vector2(343, 0);
                    MusicLandScapeBottomRect.localScale = new Vector3(1f, 1f, 1f);
                    RectTransform SoundLandScapeBottomRect = SoundLandScapeBottom.GetComponent<RectTransform>();
                    SoundLandScapeBottomRect.anchoredPosition = new Vector2(89, 0);
                    SoundLandScapeBottomRect.localScale = new Vector3(1f, 1f, 1f);


                    //...............Panel For Difficulty Select in Android Mode...............//

                    #region DifficultySelectionPanel
                    RectTransform DifficultytopButtonRect = difficultyTopButton.GetComponent<RectTransform>();
                        RectTransform DifficultyAllButtonRect = difficultyAllButton.GetComponent<RectTransform>();
                        DifficultytopButtonRect.anchoredPosition = new Vector2(24f, 833f);
                        DifficultytopButtonRect.localScale = new Vector3(3.01f, 3.01f, 3.01f);
                        DifficultyAllButtonRect.anchoredPosition = new Vector2(-69f, -184f);
                        DifficultyAllButtonRect.localScale = new Vector3(2.9f, 2.9f, 2.9f);

                    RectTransform headingForDifficultyRect = headingForDifficulty.GetComponent<RectTransform>();
                    headingForDifficultyRect.anchoredPosition = new Vector2(0f, -138f);
                    headingForDifficultyRect.sizeDelta = new Vector2(1080f, 117f);
                    headingForDifficultyRect.localScale = new Vector3(1f, 1f, 1f);











                    #endregion
                    //.....................Panel For Time Selct In Android Mode...............//
                    #region _Time Selection Panel
                    RectTransform TimeAllButtonRect = TimeallButton.GetComponent<RectTransform>();
                        TimeAllButtonRect.localScale = new Vector3(2f, 2f);


                        #endregion


                        //...................Panel For Rule Set..............................//
                        #region _Select GameRule
                        RectTransform SelectgameRulesRect = SelectgameRules.GetComponent<RectTransform>();
                        SelectgameRulesRect.anchoredPosition = new Vector2(0f, 964.7f);
                        SelectgameRulesRect.sizeDelta = new Vector2(700f, 600f);
                        SelectgameRulesRect.localScale = new Vector3(2.63f, 3.12f, 2.6f);

                        RectTransform SelectBackgoundRect = SelectBackGround.GetComponent<RectTransform>();
                        SelectBackgoundRect.anchoredPosition = new Vector2(0f, -355f);
                        SelectBackgoundRect.sizeDelta = new Vector2(1054f, 503f);
                        SelectBackgoundRect.localScale = new Vector3(2.4f, 2.4f, 2.4f);

                        RectTransform SelectFeatureRect = SelectFeature.GetComponent<RectTransform>();
                        SelectFeatureRect.anchoredPosition = new Vector2(0.09f, 592f);
                        SelectFeatureRect.sizeDelta = new Vector2(600f, 50f);
                        SelectFeatureRect.localScale = new Vector3(3.03f, 3.35f, 3.032f);

                        RectTransform SelectNextRect = SelectFeature.GetComponent<RectTransform>();
                        SelectNextRect.anchoredPosition = new Vector2(0.09f, 844f);
                        SelectNextRect.sizeDelta = new Vector2(1216f, 216f);
                        SelectNextRect.localScale = new Vector3(0.9f, 0.9f, 0.9f);

                    #endregion


                    #region _OnlineMode
                    //.......................Input Field Area..............................//
                    RectTransform InputAreaRect = InputArea.GetComponent<RectTransform>();
                    InputAreaRect.anchoredPosition = new Vector2(0f, 135f);
                    InputAreaRect.sizeDelta = new Vector2(0f, 50f);
                    InputAreaRect.localScale = new Vector3(2.4f, 2.4f, 2.4f);

                    //...........................Enter Name..........................//

                    RectTransform EnterNameRect = EnterName.GetComponent<RectTransform>();
                    EnterNameRect.anchoredPosition = new Vector2(-200f, 0.22f);
                    EnterNameRect.sizeDelta = new Vector2(348f, 66f);
                    EnterNameRect.localScale = new Vector3(1f, 1f, 1f);
                    TextMeshProUGUI textName=enterNameText.GetComponent<TextMeshProUGUI>();
                    textName.fontSize = 33.3f;

                    //............Login Button ..................//


                    RectTransform LoginButtonOnlineModeRect = LoginButtonOnlineMode.GetComponent<RectTransform>();
                    LoginButtonOnlineModeRect.anchoredPosition = new Vector2(0f, -287f);
                    LoginButtonOnlineModeRect.sizeDelta = new Vector2(350f, 80f);
                    LoginButtonOnlineModeRect.localScale = new Vector3(2.6f, 2.6f, 2.6f);



                    #endregion

                    #region _Lobby

                    RectTransform LobbyLogoRect = LobbyLogo.GetComponent<RectTransform>();
                    RectTransform LobbyButtonRect = LobbyButton.GetComponent<RectTransform>();
                    LobbyLogoRect.anchoredPosition = new Vector2(-29.04f, 263.4f);
                    LobbyLogoRect.sizeDelta = new Vector2(800.5f, 400.4f);
                    LobbyLogoRect.localScale = new Vector3(1.08f, 1.31f);
                    LobbyButtonRect.localScale = new Vector3(1.3f, 1.3f, 1.3f);

                    #endregion


                    #region _Create Room 

                    RectTransform InputAreaCreateRoomRect = InputAreaCreateRoom.GetComponent<RectTransform>();
                    InputAreaCreateRoomRect.anchoredPosition = new Vector2(0f, 135f);
                    InputAreaCreateRoomRect.sizeDelta = new Vector2(0f, 50f);
                    InputAreaCreateRoomRect.localScale = new Vector3(1.4f, 1.4f, 1.4f);

                    //...........................Enter Name..........................//

                    RectTransform EnterNameCreateRoomRect = EnterNameCreateRoom.GetComponent<RectTransform>();
                    EnterNameCreateRoomRect.anchoredPosition = new Vector2(-236f, 0.22f);
                    EnterNameCreateRoomRect.sizeDelta = new Vector2(348f, 66f);
                    EnterNameCreateRoomRect.localScale = new Vector3(1f, 1f, 1f);
                    TextMeshProUGUI textNameCreateRoom = enterNameTextCreateRoom.GetComponent<TextMeshProUGUI>();
                    textNameCreateRoom.fontSize = 33.3f;

                    //............Login Button ..................//


                    RectTransform LoginButtonOnlineModeCreateRoomRect = LoginButtonOnlineModeCreateRoom.GetComponent<RectTransform>();
                    LoginButtonOnlineModeCreateRoomRect.anchoredPosition = new Vector2(0f, -36f);
                    LoginButtonOnlineModeCreateRoomRect.sizeDelta = new Vector2(350f, 80f);
                    LoginButtonOnlineModeCreateRoomRect.localScale = new Vector3(1f, 1f, 1f);

                    #endregion

                    #region _RoomList
                    RectTransform ScrollViewRect = ScrollView.GetComponent<RectTransform>();
                    ScrollViewRect.anchoredPosition = new Vector2(-20.51172f, 154f);
                    ScrollViewRect.sizeDelta = new Vector2(1446f, 2351f);

                    //..............Search Bar......................//
                    RectTransform SearchBarRect = SearchBar.GetComponent<RectTransform>();
                    SearchBarRect.anchoredPosition = new Vector2(-1.51172f, -329f);
                    SearchBarRect.sizeDelta = new Vector2(1250f, 65f);
                    SearchBarRect.localScale = new Vector3(1.3f, 1.3f, 1.3f);


                    //..................Heading Bar..................................//
                    RectTransform headingSetRect = HeadingText.GetComponent<RectTransform>();
                    headingSetRect.anchoredPosition = new Vector2(0f, -100f);
                    headingSetRect.sizeDelta = new Vector2(600f, 50f);
                    headingSetRect.localScale = new Vector3(1f, 1f, 1f);



                    //.............   Text Heading.................................//
                    TextMeshProUGUI heading= headingSet.GetComponent<TextMeshProUGUI>();
                    heading.fontSize = 80;

                    #endregion


                    #region _InsideRoomPanel
                    RectTransform ScrollViewInsideRoomRect = ScrollViewInsideRoom.GetComponent<RectTransform>();
                    ScrollViewInsideRoomRect.anchoredPosition = new Vector2(-20.51172f, 154f);
                    ScrollViewInsideRoomRect.sizeDelta = new Vector2(1446f, 2351f);


                    //..................Heading Bar..................................//
                    RectTransform headingSetInsideRoomRect = HeadingTextInsideRoom.GetComponent<RectTransform>();
                    headingSetInsideRoomRect.anchoredPosition = new Vector2(0f, -100f);
                    headingSetInsideRoomRect.sizeDelta = new Vector2(600f, 50f);
                    headingSetInsideRoomRect.localScale = new Vector3(1f, 1f, 1f);

                    //.............   Text Heading.................................//
                    TextMeshProUGUI headingInside = headingSetInsideRoom.GetComponent<TextMeshProUGUI>();
                    headingInside.fontSize = 80;

                    #endregion


                    #region _SelectGameRuleOnline

                    RectTransform SelectgameRulesOnlineRect = SelectgameRulesOnline.GetComponent<RectTransform>();
                    SelectgameRulesOnlineRect.anchoredPosition = new Vector2(0f, 414.7f);
                    SelectgameRulesOnlineRect.sizeDelta = new Vector2(700f, 60f);
                    SelectgameRulesOnlineRect.localScale = new Vector3(1.53f, 1.52f, 1.5f);

                    RectTransform SelectBackgoundOnlineRect = SelectBackGroundOnline.GetComponent<RectTransform>();
                    SelectBackgoundOnlineRect.anchoredPosition = new Vector2(0f, -118f);
                    SelectBackgoundOnlineRect.sizeDelta = new Vector2(1054f, 503f);
                    SelectBackgoundOnlineRect.localScale = new Vector3(1.2f, 1.2f, 1.2f);

                    RectTransform SelectFeatureOnlineRect = SelectFeatureOnline.GetComponent<RectTransform>();
                    SelectFeatureOnlineRect.anchoredPosition = new Vector2(0.09f, 273f);
                    SelectFeatureOnlineRect.sizeDelta = new Vector2(600f, 50f);
                    SelectFeatureOnlineRect.localScale = new Vector3(1f, 1f, 1f);

                    RectTransform SelectNextOnlineRect = SelectFeatureOnline.GetComponent<RectTransform>();
                    SelectNextOnlineRect.anchoredPosition = new Vector2(0.09f, 646f);
                    SelectNextOnlineRect.sizeDelta = new Vector2(1216f, 216f);
                    SelectNextOnlineRect.localScale = new Vector3(0.3f, 0.3f, 0.3f);


                    #endregion


                    #region _TimeSelectionOnline

                    RectTransform TimeAllButtonOnlineRect = TimeallButtonOnline.GetComponent<RectTransform>();
                    TimeAllButtonOnlineRect.localScale = new Vector3(2f, 2f);
                    RectTransform headingForTimeRect=HeadingForTimer.GetComponent<RectTransform>();
                    headingForTimeRect.anchoredPosition = new Vector2(0f,-138f);
                    headingForTimeRect.sizeDelta = new Vector2(1080f, 117f);
                    headingForTimeRect.localScale = new Vector3(1f,1f,1f);


                    #endregion

                    #region _OfflineMode

                    RectTransform LogoOnlineModePortrait = LogoOnlineModeLandScape.GetComponent<RectTransform>();
                    LogoOnlineModePortrait.localScale = new Vector2(0.7f, 0.7f);
                    LogoOnlineModePortrait.sizeDelta = new Vector2(1229.09f, 494.569f);

                    RectTransform OfflineModeButtonPortrait = OfflineModeButtonLandScape.GetComponent<RectTransform>();
                    OfflineModeButtonPortrait.localScale = new Vector2(1.3f, 1.3f);
                    OfflineModeButtonPortrait.sizeDelta = new Vector2(350.09f, 180.569f);




                    #endregion


                    #region LobbyForPortrait
                    

                    #endregion


                    //RectTransform RoomListSearchBarRectTransform = RoomListSearchBar.GetComponent<RectTransform>();
                    //RoomListSearchBarRectTransform.anchoredPosition = new Vector2(-1.4314f, 824f);
                    //RoomListSearchBarRectTransform.sizeDelta = new Vector2(905.1232f, 54.3284f);
                    //RoomListSearchBarRectTransform.localScale = new Vector3(1f, 1f, 1f);

                    //RectTransform RoomListScrollViewRectTransform = RoomListScrollView.GetComponent<RectTransform>();
                    //RoomListScrollViewRectTransform.anchoredPosition = new Vector2(-1.4299f, 300.8922f);
                    //RoomListScrollViewRectTransform.sizeDelta = new Vector2(905.12f, 943.9157f);
                    //RoomListScrollViewRectTransform.localScale = new Vector3(1f, 1f, 1f);


                    if (tutorialPanelActiveButtonPressed == true)
                        {
                            //tutorialPanelLandScape.gameObject.SetActive(false);
                            //tutorialPanelPortrait.gameObject.SetActive(true);
                        }



                        //RectTransform nextbuttonRectTransform = nextBtn.GetComponent<RectTransform>();         //Next, Random, TimeText Set in Ship Placement Scene
                        //RectTransform randombuttonRectTransform = randomBtn.GetComponent<RectTransform>();
                        //RectTransform enemyShipTextRectTransform = enemyShipText.GetComponent<RectTransform>();
                        //RectTransform playerShipRectTransform = playerShipText.GetComponent<RectTransform>();
                        //RectTransform topTextRectTransform = topTextLocalization.GetComponent<RectTransform>();

                        //nextbuttonRectTransform.anchoredPosition = new Vector3(-137f, 225f, 0f);
                        //randombuttonRectTransform.anchoredPosition = new Vector3(134f, 225f, 0f);

                        //testtext2.text = " Android | iOS, Portrait ";


                        //RectTransform keysParentRectTransform = keysParent.GetComponent<RectTransform>();
                        //keysParentRectTransform.sizeDelta = new Vector3(100f, 100f);
                        //keysParentRectTransform.localScale = new Vector3(1.06f, 1.42f, 0.71715f);
                        //keysParentRectTransform.localPosition = new Vector2(0.70713f, 110f);


                        //RectTransform loadingPanelRectTransform = LoadingPanel.GetComponent<RectTransform>();
                        //loadingPanelRectTransform.sizeDelta = new Vector3(1283f, 912.1758f);

                        //keyboardPanelImg.gameObject.SetActive(false);
                        //keyboardPanelImg2.gameObject.SetActive(false);





                        // Botttom Menu Buttons

                        //RectTransform BsoundBtnRectTransform = BsoundBtn.GetComponent<RectTransform>();
                        //BsoundBtnRectTransform.sizeDelta = new Vector2(80f, 80f);


                        //RectTransform BmusicBtnRectTransform = BmusicBtn.GetComponent<RectTransform>();
                        //BmusicBtnRectTransform.sizeDelta = new Vector2(80f, 80f);


                        //RectTransform BtutorialBtnRectTransform = TutorialBtn.GetComponent<RectTransform>();
                        //BtutorialBtnRectTransform.sizeDelta = new Vector2(80f, 80f);

                        //RectTransform BlangBtnRectTransform = LanguageBtn.GetComponent<RectTransform>();
                        //BlangBtnRectTransform.sizeDelta = new Vector2(80f, 80f);


                        //RectTransform playBtnInsideRoomPanelRectTransform = PlayBtnInsideRoomPanel.GetComponent<RectTransform>();
                        //playBtnInsideRoomPanelRectTransform.anchoredPosition = new Vector2(0f, 424f);
                        //playBtnInsideRoomPanelRectTransform.sizeDelta = new Vector3(300f, 85f);
                        //playBtnInsideRoomPanelRectTransform.localScale = new Vector3(1f, 1f, 1f);


                        //RectTransform keyboardPanelRectTransform = keyboardPanel.GetComponent<RectTransform>();
                        //keyboardPanelRectTransform.offsetMin = new Vector2(0, keyboardPanelRectTransform.offsetMin.y);
                        //keyboardPanelRectTransform.offsetMax = new Vector2(0, keyboardPanelRectTransform.offsetMax.y);
                        //Vector2 sizeDelta = keyboardPanelRectTransform.sizeDelta;
                        //sizeDelta.y = 201.9893f;
                        //keyboardPanelRectTransform.sizeDelta = sizeDelta;
                        //Vector2 anchoredPosition = keyboardPanelRectTransform.anchoredPosition;
                        //anchoredPosition.y = 145f;
                        //keyboardPanelRectTransform.anchoredPosition = anchoredPosition;



                        //RectTransform difficultyTextRectTransform = DifficultyText.GetComponent<RectTransform>();
                        //difficultyTextRectTransform.anchoredPosition = new Vector2(0.611f, -37f);

                        //RectTransform lobbyPanelTextRectTransform = LobbyPanelText.GetComponent<RectTransform>();
                        //lobbyPanelTextRectTransform.anchoredPosition = new Vector2(0f, 940f);                 ///////////////////////////

                        //RectTransform createRoomTextRectTransform = CreateRoomText.GetComponent<RectTransform>();
                        //createRoomTextRectTransform.anchoredPosition = new Vector2(179f, -55f);

                        //RectTransform findRoomTextRectTransform = FindRoomText.GetComponent<RectTransform>();
                        //findRoomTextRectTransform.anchoredPosition = new Vector2(134f, -44f);




                        //RectTransform createRoomBtnRectTransform = createRoomBtn.GetComponent<RectTransform>();
                        //createRoomBtnRectTransform.localScale = new Vector3(1f, 1f, 1f);




                        //RectTransform roomListRoomBtnRectTransform = roomListRoomBtn.GetComponent<RectTransform>();
                        //roomListRoomBtnRectTransform.localScale = new Vector3(1f, 1f, 1f);

                        //playerShipRectTransform.anchoredPosition = new Vector3(-622f, -476f, 0f);     // Positions for WebGl portrait Ship Placement Scene
                        //playerShipRectTransform.sizeDelta = new Vector2(365f, 70f);
                        //enemyShipTextRectTransform.anchoredPosition = new Vector3(777.9999f, -467f, 0f);
                        //enemyShipTextRectTransform.sizeDelta = new Vector2(375f, 70f);
                    }

                    else if (ratio >= 2) //_ratio  LAndScape Android/iOS
                    {


                    toggleButton.gameObject.SetActive(false);
                 //   bottomPanelForLandScape.gameObject.SetActive(true);
                    bottomPanel.gameObject.SetActive(false);



                    #region _BottomPanelForLandScape
                    RectTransform bottomPanelForLandScapeRect = bottomPanelForLandScape.GetComponent<RectTransform>();
                    bottomPanelForLandScapeRect.anchoredPosition = new Vector2(0f, 74f);
                    bottomPanelForLandScapeRect.sizeDelta = new Vector2(2150f, 117.39f);

                    RectTransform LocalizationLandScapeRect = LocalizationLandScape.GetComponent<RectTransform>();

                    LocalizationLandScapeRect.localScale =new Vector3(0.7f, 0.7f, 0.7f);
                    LocalizationLandScapeRect.anchoredPosition = new Vector2(-748,0);

                    RectTransform infoRect = infoLandScape.GetComponent<RectTransform>();
                    infoRect.anchoredPosition = new Vector2(-367,0);
                    infoRect.localScale = new Vector3(0.7f, 0.7f, 0.7f);

                    RectTransform MusicLandScapeBottomRect = MusicLandScapeBottom.GetComponent<RectTransform>();
                    MusicLandScapeBottomRect.anchoredPosition = new Vector2(-649, 0);
                    MusicLandScapeBottomRect.localScale = new Vector3(0.7f, 0.7f, 0.7f);
                    RectTransform SoundLandScapeBottomRect = SoundLandScapeBottom.GetComponent<RectTransform>();
                    SoundLandScapeBottomRect.anchoredPosition = new Vector2(93, 0);
                    SoundLandScapeBottomRect.localScale = new Vector3(0.7f, 0.7f, 0.7f);

                    #endregion
                    #region _ForSplashScreen ForLandScape 

                    RectTransform logoSplashLandScapeRect = LoadingSplashScreen.GetComponent<RectTransform>();
                    logoSplashLandScapeRect.anchoredPosition = new Vector2(0f, 0f);
                    logoSplashLandScapeRect.sizeDelta = new Vector2(1229.09f, 409.569f);

                    #endregion

                    #region _ForMainMenu ForLandScape 

                    RectTransform logoMainMenuLandScapeRect = logoMainMenuLandScape.GetComponent<RectTransform>();
                    logoMainMenuLandScapeRect.anchoredPosition = new Vector2(0f, 203f);
                    logoMainMenuLandScapeRect.sizeDelta = new Vector2(1229.09f, 409.569f);


                    //................Button Set................................//
                    RectTransform ButtonMainMenuLandScapeRect = ButtonMainMenuLandScape.GetComponent<RectTransform>();
                    ButtonMainMenuLandScapeRect.anchoredPosition = new Vector2(0f, -97f);
                    ButtonMainMenuLandScapeRect.sizeDelta = new Vector2(350.09f, 180f);

                    #endregion


                    #region _Offline ForLandScape 

                    RectTransform LogoOnlineModeLandScapeRect = LogoOnlineModeLandScape.GetComponent<RectTransform>();
                    LogoOnlineModeLandScapeRect.anchoredPosition = new Vector2(0f, 219f);
                    LogoOnlineModeLandScapeRect.sizeDelta = new Vector2(1229.09f, 494.569f);


                    //................Button Set................................//
                    RectTransform OfflineModeButtonLandScapeRect = OfflineModeButtonLandScape.GetComponent<RectTransform>();
                    OfflineModeButtonLandScapeRect.anchoredPosition = new Vector2(0f, -166f);
                    OfflineModeButtonLandScapeRect.sizeDelta = new Vector2(404.09f, 214f);
                    TextMeshProUGUI humanTextmeshPro=humanText.GetComponent<TextMeshProUGUI>();
                    humanTextmeshPro.fontSize = 54.3f;
                    TextMeshProUGUI ComputerTextmeshPro = ComputerText.GetComponent<TextMeshProUGUI>();
                    ComputerTextmeshPro.fontSize = 54.3f;

                    #endregion

                    #region Select GameRule ForLandScape 

                    RectTransform gameRulesLandScapeRect = gameRulesLandScape.GetComponent<RectTransform>();
                    gameRulesLandScapeRect.anchoredPosition = new Vector2(0f, -415f);  //..To BE cONTINUE...........,,//
                    gameRulesLandScapeRect.sizeDelta = new Vector2(700f, 600f);
                    gameRulesLandScapeRect.localScale = new Vector3(1f, 1f, 1f);


                    //................Button Set................................//
                    RectTransform FeatureLandScapeRect = FeatureLandScape.GetComponent<RectTransform>();
                    FeatureLandScapeRect.anchoredPosition = new Vector2(0f, 328f);
                    FeatureLandScapeRect.sizeDelta = new Vector2(600.09f, 50f);
                    FeatureLandScapeRect.localScale = new Vector3(1f, 1f, 1f);


                    RectTransform BackGroundLandScapeRect = BackGroundLandScape.GetComponent<RectTransform>();
                    BackGroundLandScapeRect.anchoredPosition = new Vector2(0f, -55f);
                    BackGroundLandScapeRect.sizeDelta = new Vector2(1054.09f, 503f);
                    BackGroundLandScapeRect.localScale = new Vector3(1.24f, 1.24f, 1.24f);

                    RectTransform nextLandScapeRect = nextLandScape.GetComponent<RectTransform>();
                    nextLandScapeRect.anchoredPosition = new Vector2(0f, 175f);
                    nextLandScapeRect.sizeDelta = new Vector2(1216.09f, 216f);
                    nextLandScapeRect.localScale = new Vector3(0.36f, 0.36f, 0.36f);
                    TextMeshProUGUI nextFontTextmeshPro = nextFont.GetComponent<TextMeshProUGUI>();
                    nextFontTextmeshPro.fontSize = 180f;
                    #endregion

                    #region _Difficulty Selection Panel

                    RectTransform TopButtonLandScapeRect = TopButtonLandScape.GetComponent<RectTransform>();
                    TopButtonLandScapeRect.anchoredPosition = new Vector2(24f, 229f);  
                    TopButtonLandScapeRect.sizeDelta = new Vector2(500f, 93f);
                    TopButtonLandScapeRect.localScale = new Vector3(1.7f, 1.7f, 1.7f);  


                     


                    RectTransform AllButtonLandScapeRect = AllButtonLandScape.GetComponent<RectTransform>();
                    AllButtonLandScapeRect.anchoredPosition = new Vector2(0f, 0f);
                    AllButtonLandScapeRect.sizeDelta = new Vector2(500f, 400f);
                    AllButtonLandScapeRect.localScale = new Vector3(1.5f, 1.5f, 1.5f);

                    RectTransform headingForDifficultyRect = headingForDifficulty.GetComponent<RectTransform>();
                    headingForDifficultyRect.anchoredPosition = new Vector2(0f, -138f);
                    headingForDifficultyRect.sizeDelta = new Vector2(2150f, 119f);
                    headingForDifficultyRect.localScale = new Vector3(1f, 1f, 1f);



                    #endregion



                    #region TimeSelection For LandScape

                    RectTransform AllButtonTimeLandScapeRect = AllButtonTimeLandScape.GetComponent<RectTransform>();
                    AllButtonTimeLandScapeRect.anchoredPosition = new Vector2(0f, 0f);
                    AllButtonTimeLandScapeRect.sizeDelta = new Vector2(500f, 400f);
                    AllButtonTimeLandScapeRect.localScale = new Vector3(1.2f, 1.2f, 1.2f);
                    RectTransform HeadingForTimerRect=HeadingForTimer.GetComponent<RectTransform>();
                    HeadingForTimerRect.anchoredPosition=new Vector2(0f, -138f);
                    HeadingForTimerRect.sizeDelta = new Vector2(2150f, 119f);
                    HeadingForTimerRect.localScale=new Vector3(1f,1f,1f);
                    #endregion




                    #region _EnterName

                    //.......................Input Field ...............................//

                    RectTransform InputFieldRect=InputFieldForHorizontal.GetComponent<RectTransform>();
                    InputFieldRect.anchoredPosition = new Vector2(-57f, 135);
                    InputFieldRect.sizeDelta = new Vector2(0f, 50f);
                    InputFieldRect.localScale = new Vector3(1.5f, 1.5f, 1.5f);

                    RectTransform LoginButtonHorizontalRect = LoginButtonHorizontal.GetComponent<RectTransform>();
                    LoginButtonHorizontalRect.anchoredPosition = new Vector2(47f, -13);
                    LoginButtonHorizontalRect.sizeDelta = new Vector2(350f, 80f);
                    LoginButtonHorizontalRect.localScale = new Vector3(1f, 1f, 1f);

                    //RectTransform PlaceHolderRect = PlaceHolder.GetComponent<RectTransform>();
                    ////PlaceHolderRect.anchoredPosition = new Vector2(136.1574f, -3.3712f);
                    ////PlaceHolderRect.sizeDelta = new Vector2(1082.832f, 74.723f);
                    //PlaceHolderRect.localScale = new Vector3(2f, 2f, 2f);


                    //RectTransform EnterNameLandscapeRect = EnterNameLandscape.GetComponent<RectTransform>();
                    //EnterNameLandscapeRect.anchoredPosition = new Vector2(-621.1574f, 2.2f);
                    //EnterNameLandscapeRect.sizeDelta = new Vector2(330.832f, 85.723f);
                    //EnterNameLandscapeRect.localScale = new Vector3(1f, 1f, 1f);

                   

                    //RectTransform LoginButtonForLandScapeRect = LoginButtonForLandScape.GetComponent<RectTransform>();
                    //LoginButtonForLandScapeRect.anchoredPosition = new Vector2(-68.1574f, -41.2f);
                    //LoginButtonForLandScapeRect.sizeDelta = new Vector2(434.832f, 100.723f);
                    //LoginButtonForLandScapeRect.localScale = new Vector3(1f, 1f, 1f);

                    TextMeshProUGUI textReferences= FontSizeEnterName.GetComponent<TextMeshProUGUI>();
                    textReferences.fontSize = 65.1f;

                    #endregion 
                    //#region BottonPanel For LandScape

                    // RectTransform BottomLandScapeRect = BottomLandScape.GetComponent<RectTransform>();
                    // AllButtonTimeLandScapeRect.anchoredPosition = new Vector2(0f, 0f);
                    // AllButtonTimeLandScapeRect.sizeDelta = new Vector2(500f, 400f);
                    // AllButtonTimeLandScapeRect.localScale = new Vector3(1.5f, 1.5f, 1.5f);

                    // #endregion


                    //#region BottomPanel Icon For LandScape

                    //RectTransform infoLandScapeLandscape = infoLandScape.GetComponent<RectTransform>();
                    ////AllButtonTimeLandScapeRect.anchoredPosition = new Vector2(0f, 0f);
                    ////AllButtonTimeLandScapeRect.sizeDelta = new Vector2(500f, 400f);
                    //infoLandScapeLandscape.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                    //RectTransform MusicLandScapeRect = MusicLandScape.GetComponent<RectTransform>();
                    ////AllButtonTimeLandScapeRect.anchoredPosition = new Vector2(0f, 0f);
                    ////AllButtonTimeLandScapeRect.sizeDelta = new Vector2(500f, 400f);
                    //MusicLandScapeRect.localScale = new Vector3(0.5f, 0.5f, 0.5f);


                    //RectTransform SoundLandScapeRect = SoundLandScape.GetComponent<RectTransform>();
                    ////AllButtonTimeLandScapeRect.anchoredPosition = new Vector2(0f, 0f);
                    ////AllButtonTimeLandScapeRect.sizeDelta = new Vector2(500f, 400f);
                    //SoundLandScapeRect.localScale = new Vector3(0.5f, 0.5f, 0.5f);



                    //#endregion


                    #region _Lobby LandScape

                    RectTransform logoLobbyLandScapeRect = logoLobbyLandScape.GetComponent<RectTransform>();
                    logoLobbyLandScapeRect.anchoredPosition = new Vector2(0f, 278f);
                    logoLobbyLandScapeRect.sizeDelta = new Vector2(1600f, 406f);
                    logoLobbyLandScapeRect.localScale = new Vector3(1f, 1f, 1f);


                    RectTransform ButtonsLandscapeRect = ButtonsLandscape.GetComponent<RectTransform>();
                    //logoLobbyLandScapeRect.anchoredPosition = new Vector2(0f, 278f);
                    //logoLobbyLandScapeRect.sizeDelta = new Vector2(1600f, 406f);
                    ButtonsLandscapeRect.localScale = new Vector3(1.5f, 1.5f, 1.5f);


                    #endregion


                    #region _DropDownLanguage
                    RectTransform dropDownRect = DropDownHorizontal.GetComponent<RectTransform>();
                    dropDownRect.localScale = new Vector3(1.5f, 1.5f);
                    #endregion









                    //tutorialPanelPortrait.gameObject.SetActive(false);

                    //if (tutorialPanelActiveButtonPressed == true)
                    //{
                    //    //tutorialPanelLandScape.gameObject.SetActive(true);
                    //    //tutorialPanelPortrait.gameObject.SetActive(false);
                    //}


                    //RectTransform RoomListSearchBarRectTransform = RoomListSearchBar.GetComponent<RectTransform>();
                    //RoomListSearchBarRectTransform.anchoredPosition = new Vector2(-174f, 301f);
                    //RoomListSearchBarRectTransform.sizeDelta = new Vector2(739.2109f, 54.3284f);
                    //RoomListSearchBarRectTransform.localScale = new Vector3(1f, 1f, 1f);

                    //RectTransform RoomListScrollViewRectTransform = RoomListScrollView.GetComponent<RectTransform>();
                    //RoomListScrollViewRectTransform.anchoredPosition = new Vector2(-3f, -68f);
                    //RoomListScrollViewRectTransform.sizeDelta = new Vector2(1080f, 662.0298f);
                    //RoomListScrollViewRectTransform.localScale = new Vector3(1f, 1f, 1f);



                    //testtext2.text = " Android | iOS, LandScape ";

                    //RectTransform keysParentRectTransform = keysParent.GetComponent<RectTransform>();
                    //keysParentRectTransform.sizeDelta = new Vector3(100f, 100f);
                    //keysParentRectTransform.localScale = new Vector3(0.71715f, 0.71715f, 0.71715f);
                    //keysParentRectTransform.localPosition = new Vector2(0.70713f, -0.14143f);


                    //RectTransform loadingPanelRectTransform = LoadingPanel.GetComponent<RectTransform>();
                    //loadingPanelRectTransform.sizeDelta = new Vector3(1949.1f, 1385.721f);

                    if (OnPointerDownBool)
                        {
                            //keyboardPanelImg.gameObject.SetActive(true);
                            //keyboardPanelImg2.gameObject.SetActive(true);
                        }



                        // Botttom Menu Buttons

                        //RectTransform BsoundBtnRectTransform = BsoundBtn.GetComponent<RectTransform>();
                        //BsoundBtnRectTransform.sizeDelta = new Vector2(80f, 80f);


                        //RectTransform BmusicBtnRectTransform = BmusicBtn.GetComponent<RectTransform>();
                        //BmusicBtnRectTransform.sizeDelta = new Vector2(80f, 80f);

                        //RectTransform BtutorialBtnRectTransform = TutorialBtn.GetComponent<RectTransform>();
                        //BtutorialBtnRectTransform.sizeDelta = new Vector2(80f, 80f);

                        //RectTransform BlangBtnRectTransform = LanguageBtn.GetComponent<RectTransform>();
                        //BlangBtnRectTransform.sizeDelta = new Vector2(80f, 80f);


                        //RectTransform playBtnInsideRoomPanelRectTransform = PlayBtnInsideRoomPanel.GetComponent<RectTransform>();
                        //playBtnInsideRoomPanelRectTransform.anchoredPosition = new Vector2(0f, 80f);
                        //playBtnInsideRoomPanelRectTransform.sizeDelta = new Vector3(300f, 85f);
                        //playBtnInsideRoomPanelRectTransform.localScale = new Vector3(0.796f, 0.796f, 0.796f);



                        if (RoomSearch.roomListActive)
                        {
                            //RectTransform keyboardPanelRectTransform = keyboardPanel.GetComponent<RectTransform>();
                            //keyboardPanelRectTransform.offsetMin = new Vector2(0, keyboardPanelRectTransform.offsetMin.y);
                            //keyboardPanelRectTransform.offsetMax = new Vector2(0, keyboardPanelRectTransform.offsetMax.y);
                            //Vector2 sizeDelta = keyboardPanelRectTransform.sizeDelta;
                            //sizeDelta.y = 188.07f;
                            //keyboardPanelRectTransform.sizeDelta = sizeDelta;
                            //Vector2 anchoredPosition = keyboardPanelRectTransform.anchoredPosition;
                            //anchoredPosition.y = 120f;
                            //keyboardPanelRectTransform.anchoredPosition = anchoredPosition;
                        }
                        else
                        {

                            //RectTransform keyboardPanelRectTransform = keyboardPanel.GetComponent<RectTransform>();
                            //keyboardPanelRectTransform.offsetMin = new Vector2(0, keyboardPanelRectTransform.offsetMin.y);
                            //keyboardPanelRectTransform.offsetMax = new Vector2(0, keyboardPanelRectTransform.offsetMax.y);
                            //Vector2 sizeDelta = keyboardPanelRectTransform.sizeDelta;
                            //sizeDelta.y = 144.064f;
                            //keyboardPanelRectTransform.sizeDelta = sizeDelta;
                            //Vector2 anchoredPosition = keyboardPanelRectTransform.anchoredPosition;
                            //anchoredPosition.y = 124f;
                            //keyboardPanelRectTransform.anchoredPosition = anchoredPosition;
                        }


                        //RectTransform difficultyTextRectTransform = DifficultyText.GetComponent<RectTransform>();
                        //difficultyTextRectTransform.anchoredPosition = new Vector2(0.611f, -31f);

                        ////RectTransform lobbyPanelTextRectTransform = LobbyPanelText.GetComponent<RectTransform>();
                        ////lobbyPanelTextRectTransform.anchoredPosition = new Vector2(0f, 363f);

                        //RectTransform createRoomTextRectTransform = CreateRoomText.GetComponent<RectTransform>();
                        //createRoomTextRectTransform.anchoredPosition = new Vector2(179f, -55f);

                        //RectTransform findRoomTextRectTransform = FindRoomText.GetComponent<RectTransform>();
                        //findRoomTextRectTransform.anchoredPosition = new Vector2(134f, -63f);



                        //RectTransform createRoomBtnRectTransform = createRoomBtn.GetComponent<RectTransform>();
                        //createRoomBtnRectTransform.localScale = new Vector3(1f, 1f, 1f);




                        //RectTransform roomListRoomBtnRectTransform = roomListRoomBtn.GetComponent<RectTransform>();
                        //roomListRoomBtnRectTransform.localScale = new Vector3(1f, 1f, 1f);


                    }

                }




            else if (ratio >= 1.55) // WebGL PC
            {
                //BottomMenu.gameObject.SetActive(false);
                //buttonsPanel.gameObject.SetActive(true);

                //LobbyPanelText.gameObject.SetActive(true);


                //testtext2.text = "WebGL PC";

                //RectTransform keysParentRectTransform = keysParent.GetComponent<RectTransform>();
                //keysParentRectTransform.sizeDelta = new Vector3(100f, 100f);
                //keysParentRectTransform.localScale = new Vector3(0.71715f, 0.71715f, 0.71715f);
                //keysParentRectTransform.localPosition = new Vector2(0.70713f, -0.14143f);


                //RectTransform loadingPanelRectTransform = LoadingPanel.GetComponent<RectTransform>();
                //loadingPanelRectTransform.sizeDelta = new Vector3(1949.1f, 1385.721f);

                //keyboardCanvas.gameObject.SetActive(false);






            }

        }
        yield return null;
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

