using System.Collections;
using System.Collections.Generic;
//using Unity.Android.Types;
using UnityEngine;
using UnityEngine.UI;

public class AlwaysOnCanvas : MonoBehaviour
{
    public static AlwaysOnCanvas Instance;

    [Header("TopMenuAnimationValues")]
    [SerializeField]
    int toggleOnValue = 0;
    [SerializeField]
    int toggleOffValue = 0;
    [Header("TopMenu")]
    public GridLayoutGroup topMenu;
    public List<GameObject> buttons;
    public bool menuToggle;

    [Header("Bools")]
    public bool OnPointerDownBool = false;
    public bool fullscreenToggle = false;
    public bool soundToggle = true;
    public bool musicToggle = true;
    private bool isToggle = true;
    public bool gameStarted = false;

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
    public Button infoBtn;
    public Button pauseBtn;

    [Header("Bool For Ai and Human")]

    public bool HumanMode=false;
    public bool AiMode=false;
    public bool onlineMode=false;


    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        
    }

    private void Start()
    {

#if UNITY_ANDROID
        fullScreenBtn.gameObject.SetActive(false);
#endif

    }
    public GameObject HumanPause;
    public GameObject OnlinePauseButton;
    public bool CheckPauseStatus=false;
    
    #region TopMenu
    public void MenuButtonToggle()
    {


        if (menuToggle)
        {
            Debug.Log("menu toggle");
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
            if (onlineMode == true)
            {
                Debug.Log("VERTICAL");
                AlwaysOnCanvas.Instance.gameStarted = true;
                StartAnimateCoroutine(true);
            }
            else
            {
              StartAnimateCoroutine(true);

            }
           // StartCoroutine(AnimateTopMenu(true));
        }


        if (CheckPauseStatus == false && onlineMode==false)
        {
            Debug.Log("Check Status");
            OnlinePauseButton.gameObject.SetActive(false);
            HumanPause.gameObject.SetActive(false);
        }
        else if (AiMode && CheckPauseStatus==true)
        {
            Debug.Log("Ai Mode");
            HumanPause.gameObject.SetActive(true);
            OnlinePauseButton.gameObject.SetActive(false);
           
        }

         else if (HumanMode && CheckPauseStatus)
        {
            Debug.Log("Human Mode");
            HumanPause.gameObject.SetActive(true);
            OnlinePauseButton.gameObject.SetActive(false);
        }
        else if (onlineMode==true)
        {
            AlwaysOnCanvas.Instance.gameStarted = true;
            Debug.Log("Online Mode");
             GameRuleManagerNetwork.Instance.PausePanelButtonVisibility();
        }
        //else if (NetworkManager.Instance.isOnlineGame == true)
        //{
        //   
        //}
    }

    public void StartAnimateCoroutine(bool toggle)
    {
        StartCoroutine(AnimateTopMenu(toggle));
    }
    private IEnumerator AnimateTopMenu(bool toggle)
    {
#if UNITY_ANDROID
        buttons[4].gameObject.SetActive(false);
#endif

        float elapsedTime = 0;
        float percentageComplete = 0;
        
        if(gameStarted)
        {
            //buttons[1].gameObject.SetActive(false);
            //buttons[5].gameObject.SetActive(false);
            toggleOnValue = 70;
            toggleOffValue = -70; //580 

            if (toggle)
            {
                buttons[1].gameObject.SetActive(false);
                buttons[5].gameObject.SetActive(false);

                while (topMenu.spacing.y < toggleOnValue) // -207 
                {
                    elapsedTime += Time.deltaTime;
                    percentageComplete = elapsedTime / 0.8f;
                    topMenu.spacing = new Vector2(topMenu.spacing.x, Mathf.Lerp(topMenu.spacing.y, 20f, percentageComplete));
                    yield return new WaitForFixedUpdate();
                }
            }

            else
            {
                while (topMenu.spacing.y > toggleOffValue) //-580 ,-100
                {
                    elapsedTime += Time.deltaTime;
                    percentageComplete = elapsedTime / 0.4f;

                    topMenu.spacing = new Vector2(topMenu.spacing.x, Mathf.Lerp(topMenu.spacing.y, -70f, percentageComplete)); //-580
                    yield return new WaitForFixedUpdate();
                }

                buttons[1].gameObject.SetActive(false);
                buttons[5].gameObject.SetActive(false);

                foreach (var button in buttons)
                {
                    button.SetActive(false);
                }
            }
            
            topMenu.startCorner = GridLayoutGroup.Corner.LowerLeft;
            topMenu.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
           
        }
        else
        {
            topMenu.startCorner = GridLayoutGroup.Corner.UpperRight;
            topMenu.constraint = GridLayoutGroup.Constraint.FixedRowCount;

            buttons[0].gameObject.SetActive(false);

            toggleOnValue = 70;
            toggleOffValue = -30;

             if (toggle)
        {
            while (topMenu.spacing.x < toggleOnValue) // -207 
            {
                elapsedTime += Time.deltaTime;
                percentageComplete = elapsedTime / 1.8f;
                topMenu.spacing = new Vector2 (Mathf.Lerp(topMenu.spacing.x, 30f, percentageComplete), topMenu.spacing.y);  
                yield return new WaitForFixedUpdate();
            }
        }

        else
        {
            while (topMenu.spacing.x > toggleOffValue) //-580 ,-100
            {
                elapsedTime += Time.deltaTime;
                percentageComplete = elapsedTime / 1.8f;

                topMenu.spacing  = new Vector2 (Mathf.Lerp(topMenu.spacing.x, -70f, percentageComplete), topMenu.spacing.y);
                yield return new WaitForFixedUpdate();
            }

            foreach (var button in buttons)
            {
                button.SetActive(false);
            }
        }

        }

       
    }
    #endregion

    #region TopMenuButtons


    public void ToggleBoolSound()
    {
        soundToggle = !soundToggle;

        MyAudioManager.Instance.ToggleVFXSound(soundToggle);

        if (soundToggle)
        {
            soundBtn.image.sprite = OnSoundToggle;
        }
        else
        {
            soundBtn.image.sprite = OffSoundToggle;
        }
    }

    public void ToggleBoolMusic()
    {
        musicToggle = !musicToggle;
        MyAudioManager.Instance.ToggleMusicSound(musicToggle);

        if (musicToggle)
        {
            musicBtn.image.sprite = OnMusicToggle;
        }
        else
        {
            musicBtn.image.sprite = OffMusicToggle;
        }

    }

    public void OnPointerDown()
    {
        Debug.Log("OPD");
        ToggleBoolean();
        ToggleBoolFullScreen(isToggle);
    }

    public void ToggleBoolean()
    {
        
        isToggle = !isToggle;
        Debug.Log("TB" + isToggle);
    }

    public void ToggleBoolFullScreen(bool isToggle)
    {
        Debug.Log("TBFS");
        if (isToggle)
        {
            Debug.Log("True");
            ManagerHandler.Instance.fullScreenWebGLManager.EnterFullscreen();
            fullScreenBtn.image.sprite = OnFullScreenToggle;
        }
        else
        {
            Debug.Log("false");
            ManagerHandler.Instance.fullScreenWebGLManager.ExitFullscreen();
            fullScreenBtn.image.sprite = OffFullScreenToggle;
        }
    }

    public void ActivePausePanel()
    {
        GameplayCanvasHandler.Instance.pauseGame();
    }
    public void ActivePausePanelNetwork()
    {
        
        GameplayCanvasHandlerNetwork.Instance.pauseGame();
    }

    #endregion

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

}
