using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ManagerHandler : MonoBehaviour
{
    #region Singleton

    public static ManagerHandler Instance;

    private void Awake()
    {
        if (Instance != null) Destroy(gameObject);
        
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    #endregion
    
    public DataManager dataManager;
    public NetworkManager networkManager;
    public AudioManager audioManager;

}
