using System;
using UnityEngine;

public class MainSceneCanvasManager : MonoBehaviour
{
    public Animator TitleScreenAnimator;

    // public void Play(bool vsCPU)
    // {
    //     TitleScreenAnimator.SetTrigger("PlayGame");
    //     PlayerPrefs.SetInt("VsCPU", vsCPU ? 1 : 0);
    // }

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