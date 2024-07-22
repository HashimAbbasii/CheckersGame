using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NetworkManager : MonoBehaviour
{
    public  static NetworkManager Instance;
    public bool isOnlineGame;
    private void Start()
    {
        Instance = this;
        isOnlineGame = false;
    }

}
