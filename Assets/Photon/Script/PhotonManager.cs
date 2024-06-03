using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;
using UnityEngine.UI;
using Photon.Realtime;

public class PhotonManager : MonoBehaviourPunCallbacks
{
    public InputField userNameText;
    public InputField roomNameText;

    [Header("PanelActivate")]
    public GameObject MainMenuPanel;
    public GameObject LobbyPanel;
    public GameObject ConnectingPanel;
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
            ConnectingPanel.SetActive(true);
        }
        else
        {
            Debug.Log("Empty Name");
        }


    }

    public void OnClickRoomCreate()
    {
        string roomName=roomNameText.text;
        if(string.IsNullOrEmpty(roomName))
        {
            roomName = roomName+Random.Range(0,1000);



        }

        RoomOptions roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = 2;
        PhotonNetwork.CreateRoom(roomName, roomOptions);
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
        ConnectingPanel.gameObject.SetActive(false);
        Debug.Log(PhotonNetwork.LocalPlayer.NickName + " is connected to photon");
        MainMenuPanel.SetActive(false);
        LobbyPanel.gameObject.SetActive(true);
        //ActiveMyPanel(LobbyPanel.name);
    }
    public override void OnCreatedRoom()
    {
        Debug.Log(PhotonNetwork.CurrentRoom.Name + " is connected to photon");
    }

    public override void OnJoinedRoom()
    {
        base.OnJoinedRoom();
        Debug.Log(PhotonNetwork.LocalPlayer.NickName + " Room Joined");
    }
    #endregion

    #region _public Method



    #endregion

}
