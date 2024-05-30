using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainSceneCanvasManager : MonoBehaviour
{
    public Animator TitleScreenAnimator;

    [Header("TopMenu")]
    public HorizontalLayoutGroup topMenu;
    public List<GameObject> buttons;
    public bool menuToggle;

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
       GameManager.Instance.languageManager.LanguageSelect(index);
    }

    #endregion

    private void Start()
    {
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
    
    public void ExitGame()
    {
        Application.Quit();
    }
}