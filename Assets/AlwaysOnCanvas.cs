using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AlwaysOnCanvas : MonoBehaviour
{
    public static AlwaysOnCanvas Instance;


    [Header("TopMenu")]
    public GridLayoutGroup topMenu;
    public List<GameObject> buttons;
    public bool menuToggle;

    [Header("Bools")]
    public bool OnPointerDownBool = false;
    public bool fullscreenToggle = false;
    public bool soundToggle = false;
    public bool musicToggle = false;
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


    private void Update()
    {
        StartCoroutine(CheckIfGameStarted());
    }

    public IEnumerator CheckIfGameStarted()
    {
        //if(gameStarted)
        //{
        //    infoBtn.gameObject.SetActive(false);
        //}
        //else
        //{
        //    infoBtn.gameObject.SetActive(true);
        //}
        yield return null;
    }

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

        if(gameStarted)
        {
            topMenu.startCorner = GridLayoutGroup.Corner.LowerLeft;
            topMenu.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        }
        else
        {
            topMenu.startCorner = GridLayoutGroup.Corner.UpperRight;
            topMenu.constraint = GridLayoutGroup.Constraint.FixedRowCount;
        }

        if (toggle)
        {
            while (topMenu.spacing.x < 60f) // -207 
            {
                elapsedTime += Time.deltaTime;
                percentageComplete = elapsedTime / 1.8f;
                topMenu.spacing = new Vector2 (Mathf.Lerp(topMenu.spacing.x, 10f, percentageComplete), topMenu.spacing.y);  
                yield return new WaitForFixedUpdate();
            }
        }

        else
        {
            while (topMenu.spacing.x > -50f) //-580 ,-100
            {
                elapsedTime += Time.deltaTime;
                percentageComplete = elapsedTime / 1.8f;

                topMenu.spacing  = new Vector2 (Mathf.Lerp(topMenu.spacing.x, -580f, percentageComplete), topMenu.spacing.y);
                yield return new WaitForFixedUpdate();
            }

            foreach (var button in buttons)
            {
                button.SetActive(false);
            }
        }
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

}
