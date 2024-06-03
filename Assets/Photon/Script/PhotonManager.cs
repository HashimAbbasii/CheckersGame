using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;
using UnityEngine.UI;

public class PhotonManager : MonoBehaviourPunCallbacks
{
    public InputField userNameText;

    [Header("PanelActivate")]
    public GameObject MainMenuPanel;
    public GameObject LobbyPanel;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    #region _UnityMethod
    public void OnLoginClick()
    {
        string name=userNameText.text;
        PhotonNetwork.LocalPlayer.NickName = name;
      
       if(!string.IsNullOrEmpty(name))
        {
            PhotonNetwork.LocalPlayer.NickName=name;
            PhotonNetwork.ConnectUsingSettings();
        }
        else
        {
            Debug.Log("Empty Name");
        }


    }

    #endregion

    #region _PhotonCallBack

    public override void OnConnected()
    {
        Debug.Log("Connected to Internet");
    }

    public override void OnConnectedToMaster()
    {
        base.OnConnectedToMaster();
        Debug.Log(PhotonNetwork.LocalPlayer.NickName + " is connected to photon");
        MainMenuPanel.SetActive(false);
        LobbyPanel.gameObject.SetActive(true);
        //ActiveMyPanel(LobbyPanel.name);
    }

    #endregion

    #region _public Method

    

    #endregion

}
