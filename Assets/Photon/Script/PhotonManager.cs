using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;
using UnityEngine.UI;
using Photon.Realtime;
using Photon.Pun.Demo.PunBasics;
using UnityEngine.SceneManagement;
using System;
using Random = UnityEngine.Random;

public class PhotonManager : MonoBehaviourPunCallbacks
{
    [Header("InputFields")]
    public InputField lobbyPanelInputField;
    public InputField createRoomPanelInputField;

    private PhotonView _photonView;

    [Header("Text")]
    public InputField userNameText;

    public InputField roomNameText;
    public TMP_InputField maxPlayer;

    [Header("Panel")]

    public GameObject LobbyPanel;
    public GameObject PlayerNamePanel;
    public GameObject RoomCreatePanel;
    public GameObject ConnectingPanel;
    public GameObject Roomlist;
    private Dictionary<string, RoomInfo> roomListData;
    public Dictionary<string, GameObject> roomListGameObject;
    private Dictionary<int, GameObject> playerListGameObject;
    public TextMeshProUGUI roomCreateReference;

    [Header("Room List info")]
    public RoomEntry roomListPrefab;
    public RectTransform roomListParent;
    public string referenceMode;
    public string referenceTime;

    [Header("Inside Room info")]
    public GameObject InsideRoomPanel;
    public PlayerEntry playerListItemPrefab;
    public RectTransform playerListItemParent;
    public GameObject PlayButton;
    public TextMeshProUGUI referenceText;
    public Button loginButton;
   // public static PhotonManager Instance;

    //public DateTime startingTime;
    public bool multiPlayerMode = false;


    #region UnityMethod
    public override void OnConnected()
    {
        Debug.Log("Connected to Internet");
    }
    public void OnCancelClick()
    {
        ActiveMyPanel(LobbyPanel.name);
    }
    public override void OnLeftLobby()
    {
        ClearRoomList();
        roomListData.Clear();
    }
    public override void OnConnectedToMaster()
    {
        Debug.Log(PhotonNetwork.LocalPlayer.NickName + " is connected to photon");
        MainSceneCanvasManager.Instance.onlineMode.gameObject.SetActive(false);
        ManagerHandler.Instance.networkManager.isOnlineGame = true;
        //  ActiveMyPanel(LobbyPanel.name);
        MainSceneCanvasManager.Instance.ConnectingPanel.gameObject.SetActive(false);
        MainSceneCanvasManager.Instance.LobbyPanel.gameObject.SetActive(true);


    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.LogError("Disconnected from Photon: " + cause);
        MainSceneCanvasManager.Instance.ConnectingPanel.gameObject.SetActive(false);
    }

    public GameObject onlinePanel;

    public void GameRuleSelection()
    {
        MainSceneCanvasManager.Instance.referenceMode = ManagerHandler.Instance.dataManager.gameRules.ToString();
    }

    public override void OnRoomListUpdate(List<RoomInfo> roomList)
    {
        ClearRoomList();
        foreach (RoomInfo room in roomList)
        {
            Debug.Log("Room Name" + room.Name);
            if (!room.IsOpen || !room.IsVisible || room.RemovedFromList)

            {
                if (roomListData.ContainsKey(room.Name))
                {
                    roomListData.Remove(room.Name);
                }
            }

            else
            {
                if (roomListData.ContainsKey(room.Name))
                {
                    roomListData[room.Name] = room;
                }
                else
                {
                    roomListData.Add(room.Name, room);
                }
            }

            //  roomListData.Add(rooms.Name, rooms);
        }
        foreach (RoomInfo roomitem in roomListData.Values)
        {
            var roomListItem = Instantiate(roomListPrefab, roomListParent.transform);
            roomListItem.transform.localPosition = Vector3.zero;
            RectTransform rectTransform = roomListItem.GetComponent<RectTransform>();
            rectTransform.position = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;

            // Room name ...Room player...Button room Join ...//
            //roomListItem.roomNameText.text = roomitem.Name;
            var rif = roomitem.Name.Split("|");
            roomListItem.roomNameText.text = rif[0];
            roomListItem.roomNumberText.text = rif[1];
            roomListItem.playerName.text = rif[2];
            roomListItem.Timer.text = rif[3] + " min";
            roomListItem.roomRule.text = rif[4];
            //roomListItem.Timer.text = referenceTime;
            roomListItem.joinRoomButton.onClick.AddListener(() => RoomJoinFromList(roomitem.Name));
            roomListGameObject.Add(roomitem.Name, roomListItem.gameObject);
        }
    }

    #endregion
    //public void RoomListBtnClicked()
    //{
    //    if (!PhotonNetwork.InLobby)
    //    {
    //        PhotonNetwork.JoinLobby();
    //    }
    //    ActiveMyPanel(Roomlist.name);
    //}
    #region UiMethod

    public void Awake()
    {
        
    }

    public void OnLoginClick()
    {

        PhotonNetwork.LocalPlayer.NickName = MainSceneCanvasManager.Instance.lobbyInputField.text;
        PhotonNetwork.ConnectUsingSettings();
        //ActiveMyPanel(ConnectingPanel.name);
        MainSceneCanvasManager.Instance.ConnectingPanel.gameObject.SetActive(true);
        //Debug.Log(roomNameText);
        //Debug.Log(roomNameText.text);
        //roomNameText.text = "";
        MainSceneCanvasManager.Instance.roomNameText.text = " ";
        //TNVirtualKeyboard.instance.words = "";


    }
    public void RoomJoinFromList(string roomName)
    {
        if (PhotonNetwork.InLobby)
        {
            PhotonNetwork.LeaveLobby();
        }
        PhotonNetwork.JoinRoom(roomName);
    }
    #region _PhotonCallBack

    public void CheckLoginName(string playerName)
    {
        loginButton.interactable = !string.IsNullOrEmpty(playerName);
    }



    public void BackFromRoomList()
    {
        if (PhotonNetwork.InLobby)
        {
            PhotonNetwork.LeaveLobby();

        }
        ActiveMyPanel(LobbyPanel.name);
    }

    public void BackFromPlayerList()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();

            foreach (var plgo in playerListGameObject)
            {
                Destroy(plgo.Value);
            }

            playerListGameObject.Clear();
            ManagerHandler.Instance.dataManager.playerNames.Clear();
            //Destroy(DestroyPurpose);

        }
        referenceText.text = " ".ToString();
        ActiveMyPanel(LobbyPanel.name);
    }
    public Button joinLobbyButton;
    private void Update()
    {
        //string roomName = roomNameText.text;
        //if (!string.IsNullOrEmpty(roomName))
        //{
        //    loginButton.interactable = true;
        //}
        //else
        //{
        //    loginButton.interactable = false;
        //}


        ////.................Work For Username..............//

        //string name = userNameText.text;
        //if (!string.IsNullOrEmpty(name))
        //{
        //    PhotonNetwork.LocalPlayer.NickName = name;
        //    joinLobbyButton.interactable = true;

        //}
        //else
        //{
        //    joinLobbyButton.interactable = false;
        //    Debug.Log("Empty Name");
        //}




    }

    public void OnClickRoomCreate()
    {
       
        string roomName = MainSceneCanvasManager.Instance.createRoomInputField.text;
        if (!string.IsNullOrEmpty(roomName))
        {
            MainSceneCanvasManager.Instance.CreateRoomButton.interactable = true;
            roomName = roomName + "|" + Random.Range(100000, 1000000) + "|" + MainSceneCanvasManager.Instance.userName.text + "|" + MainSceneCanvasManager.Instance.referenceTime + "|" + MainSceneCanvasManager.Instance.referenceMode;
            Debug.Log(roomName + "is ");
            //roomNameText.text=roomName;
        }
        else
        {
            loginButton.interactable = false;
        }

        RoomOptions roomOptions = new RoomOptions();
        roomOptions.MaxPlayers = 2;
        PhotonNetwork.CreateRoom(roomName, roomOptions);

    }
    public override void OnCreatedRoom()
    {
        //base.OnCreatedRoom();
        Debug.Log(PhotonNetwork.CurrentRoom.Name + "is created !");
    }
    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.LogError("Failed to join room: " + message);
    }
    public GameObject DestroyPurpose;
    public override void OnJoinedRoom()
    {
        //base.OnCreatedRoom();
        Debug.Log(PhotonNetwork.LocalPlayer.NickName + "Room Joined");
        MainSceneCanvasManager.Instance.TimeSelectPanels.gameObject.SetActive(false);
        MainSceneCanvasManager.Instance.InsideRoom.gameObject.SetActive(true);

        if (playerListGameObject == null)
        {
            playerListGameObject = new Dictionary<int, GameObject>();
        }

        if (PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom.PlayerCount > 1)
        {
            MainSceneCanvasManager.Instance.playButton.SetActive(true);
        }
        else
        {
            MainSceneCanvasManager.Instance.playButton.SetActive(false);
        }


        var roomInfo = PhotonNetwork.CurrentRoom.Name.Split("|");

        ManagerHandler.Instance.dataManager.SetTimer(float.Parse(roomInfo[3]) * 60);
        ManagerHandler.Instance.dataManager.gameRules = Enum.Parse<GameRules>(roomInfo[4]);


        foreach (Player p in PhotonNetwork.PlayerList)
        {
            var playerListItem = Instantiate(MainSceneCanvasManager.Instance.playerListItemPrefab, MainSceneCanvasManager.Instance. playerListItemParent.transform);
            playerListItem.transform.localPosition = Vector3.zero;
            RectTransform rectTransform = playerListItem.GetComponent<RectTransform>();
            rectTransform.position = Vector2.zero;
            rectTransform.anchoredPosition = Vector2.zero;

            playerListItem.playerNameText.text = p.NickName;
            if (p.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
            {
                playerListItem.meIndicator.SetActive(true);
            }
            else
            {
                playerListItem.meIndicator.SetActive(false);
            }
            playerListGameObject.Add(p.ActorNumber, playerListItem.gameObject);
            ManagerHandler.Instance.dataManager.playerNames.Add(playerListItem.playerNameText.text);
            MainSceneCanvasManager.Instance.MainMenu.gameObject.SetActive(false);
            MainSceneCanvasManager.Instance.RoomList.gameObject.SetActive(false);


            StartCoroutine(RoomName());

        }


    }
    string GetFirstThreeLetters(string input)
    {
        if (input.Length >= 3)
        {
            return input.Substring(0, 3);
        }
        else
        {
            return input; // or handle the case when the input string is shorter than 3 characters
        }
    }
    IEnumerator RoomName()
    {
        yield return null;
        if (PhotonNetwork.InRoom)
        {
            var rif = PhotonNetwork.CurrentRoom.Name.Split("|");
            string referenceTextassgn = rif[0];
            // string referenceTextassgn = PhotonNetwork.CurrentRoom.Name;
            MainSceneCanvasManager.Instance.refernceText.text = "" + referenceTextassgn;
            MainSceneCanvasManager.Instance.MainMenu.gameObject.SetActive(false);
        }
        else
        {
            Debug.Log("Room not created");
        }
    }
    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        var playerListItem = Instantiate(playerListItemPrefab, playerListItemParent.transform);
        playerListItem.transform.localPosition = Vector3.zero;
        //playerListItem.transform.SetParent(playerListItemParent.transform);
        //playerListItem.transform.localScale = Vector3.one;
        RectTransform rectTransform = playerListItem.GetComponent<RectTransform>();
        rectTransform.position = Vector2.zero;



        playerListItem.playerNameText.text = newPlayer.NickName;
        if (newPlayer.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
        {
            playerListItem.meIndicator.SetActive(true);
        }
        else
        {
            playerListItem.meIndicator.gameObject.SetActive(false);
        }
        playerListGameObject.Add(newPlayer.ActorNumber, playerListItem.gameObject);

        ManagerHandler.Instance.dataManager.playerNames.Add(playerListItem.playerNameText.text);

        if (PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom.PlayerCount > 1)
        {
            MainSceneCanvasManager.Instance.playButton.SetActive(true); // Enable the Play button
        }
    }
    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        Destroy(playerListGameObject[otherPlayer.ActorNumber]);
        playerListGameObject.Remove(otherPlayer.ActorNumber);
        if (PhotonNetwork.IsMasterClient && PhotonNetwork.CurrentRoom.PlayerCount > 1)
        {
            MainSceneCanvasManager.Instance.playButton.SetActive(true); // Enable the Play button
        }
        else
        {
            MainSceneCanvasManager.Instance.playButton.SetActive(false); // Disable the Play button
        }
    }
    public override void OnLeftRoom()
    {
        MainSceneCanvasManager.Instance.LobbyPanel.gameObject.SetActive(true);
        foreach (GameObject obj in playerListGameObject.Values)
        {
            Destroy(obj);
        }
    }
    #endregion
    #endregion
    // Start is called before the first frame update
    void Start()
    {
        _photonView = GetComponent<PhotonView>();
        roomListData = new Dictionary<string, RoomInfo>();
        roomListGameObject = new Dictionary<string, GameObject>();
        PhotonNetwork.AutomaticallySyncScene = true;
        //startingTime = DateTime.Now;
    }


    #region _PublicMethod

    public void ActiveMyPanel(GameObject panel)
    {
        LobbyPanel.SetActive(panel.Equals(LobbyPanel));
    }

    public void ActiveMyPanel(string panelName)
    {
        LobbyPanel.SetActive(panelName.Equals(LobbyPanel.name));
      //  PlayerNamePanel.SetActive(panelName.Equals(PlayerNamePanel.name));
        RoomCreatePanel.SetActive(panelName.Equals(RoomCreatePanel.name));
        ConnectingPanel.SetActive(panelName.Equals(ConnectingPanel.name));
        Roomlist.SetActive(panelName.Equals(Roomlist.name));
        InsideRoomPanel.SetActive(panelName.Equals(InsideRoomPanel.name));
    }
    public void ClearRoomList()
    {
        if (roomListGameObject.Count > 0)
        {
            foreach (var v in roomListGameObject.Values)
            {
                Destroy(v);
            }
            roomListGameObject.Clear();
        }
    }
    public void RoomListBtnClicked()
    {
        if (!PhotonNetwork.InLobby)
        {
            PhotonNetwork.JoinLobby();
        }
        MainSceneCanvasManager.Instance.RoomList.gameObject.SetActive(true);
    }

    public void OnClickPlayButton()
    {
        _photonView.RPC(nameof(MultiplayerModeRPC), RpcTarget.AllBuffered);
        if (PhotonNetwork.IsMasterClient)
        {
            if (SceneManager.sceneCount > 2)
            {
                SceneManager.UnloadSceneAsync(2);
            }

            // Load the scene additively
            PhotonNetwork.LoadLevel(2);

            //MyGameManager.isNetworkGame = true;
        }
    }
    #endregion

    [PunRPC]
    public void MultiplayerModeRPC()
    {
        multiPlayerMode = true;
    }


    public void CLearInputFields()
    {
        lobbyPanelInputField.text = "";
        createRoomPanelInputField.text = "";
    }

}
