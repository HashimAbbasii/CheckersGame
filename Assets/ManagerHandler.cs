using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManagerHandler : MonoBehaviour
{
    #region Singleton
    public GameObject PauseButtonForOnline;
    public GameObject PlayerButtonForAi;
    public GameObject PlayerButton;
    public static ManagerHandler Instance;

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
        DontDestroyOnLoad(gameObject);
    }

    #endregion
    
    public DataManager dataManager;
    public NetworkManager networkManager;
    public AudioManager audioManager;
    public GameManager gameManager;
    public PhotonManager photonManager;
    public FullscreenWebGLManager fullScreenWebGLManager;

}
