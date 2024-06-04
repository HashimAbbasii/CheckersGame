using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// ReSharper disable all SwitchStatementHandlesSomeKnownEnumValuesWithDefault
public class PlaySceneLoader : MonoBehaviour
{
    public MenuAudio MenuAudio;

    public void LoadPlayScene()
    {
        if (ManagerHandler.Instance.networkManager.isOnlineGame)
        {
            
        }
        else
        {
            SceneManager.LoadScene(ManagerHandler.Instance.dataManager.offlineScene, LoadSceneMode.Single);
            
            // switch (ManagerHandler.Instance.dataManager.gameRules)
            // {
            //     case GameRules.Brazilian:
            //         SceneManager.LoadScene(ManagerHandler.Instance.dataManager.brazilianScene, LoadSceneMode.Single);
            //         break;
            //     case GameRules.Russian:
            //         SceneManager.LoadScene(ManagerHandler.Instance.dataManager.russianScene, LoadSceneMode.Single);
            //         break;
            //     case GameRules.English:
            //         SceneManager.LoadScene(ManagerHandler.Instance.dataManager.englishScene, LoadSceneMode.Single);
            //         break;
            // }
        }
    }

    public void FadeMenuMusic()
    {
       // MenuAudio.FadeMenuMusic();
    }
}