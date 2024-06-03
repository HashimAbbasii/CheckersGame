using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region Singleton

    public static GameManager Instance { get; private set; }

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    #endregion


    public LanguageManager languageManager;
    public FullscreenWebGLManager fullScreenWebGLManager;
    
}
public enum Scenes
{
    MainMenu,
    Gameplay,
    Multiplayer
}