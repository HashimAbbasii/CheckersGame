using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using Photon.Pun;
using TMPro;
using Photon.Pun.Demo.PunBasics;
using Photon.Realtime;
using UnityEngine.SceneManagement;

public class NetworkGameManager : MonoBehaviourPunCallbacks
{
    public TextMeshProUGUI player0text;
    public TextMeshProUGUI player1text;
    private PhotonView photonView;
    [SerializeField] private GameObject playerPrefab;
    public NetworkPlayer myNetworkPlayer;
    public List<NetworkPlayer> networkPlayers = new();
    private List<PhotonView> photonViews = new List<PhotonView>();
    public TextMeshProUGUI player0Name;
    public TextMeshProUGUI player1Name;
    public static NetworkGameManager Instance;

    public TextMeshProUGUI[] playerScore;
    // Start is called before the first frame update


    private void Awake()
    {
        Instance = this;
    }
    void Start()
    {

        photonView = GetComponent<PhotonView>();
        AlwaysOnCanvas.Instance.gameStarted = true;
        if (PhotonNetwork.IsConnectedAndReady)
        {
            PhotonNetwork.Instantiate(playerPrefab.name, transform.position, transform.rotation);

        }
        CreateNetworkList();
        foreach (PhotonView view in photonViews)
        {
            Debug.Log("PhotonView attached to GameObject: " + view.gameObject.name);
            Debug.Log("Owner of PhotonView: " + view.Owner.NickName);
        }
        player0Name.text = ManagerHandler.Instance.dataManager.playerNames[0];
        player1Name.text = ManagerHandler.Instance.dataManager.playerNames[1];

        // Synchronize player names across the network
        photonView.RPC(nameof(UpdatePlayerNames), RpcTarget.AllBuffered,
                      ManagerHandler.Instance.dataManager.playerNames[0], ManagerHandler.Instance.dataManager.playerNames[1]);
        //MyGameManager.Instance.playerNames[1]);
    }


    [PunRPC]
    void UpdatePlayerNames(string name0,string name1)
    {
        player0Name.text = name0;
        player1Name.text = name1;
    }


    // Update is called once per frame
    void Update()
    {
        
    }
    public void CreateNetworkList()
    {
        PhotonView[] photonViews = GameObject.FindObjectsOfType<PhotonView>();

    }

    private void CheckHierarchyForPhotonScripts(Transform currentTransform)
    {
        // Check if the current GameObject has a PhotonView component attached
        PhotonView photonView = currentTransform.GetComponent<PhotonView>();

        foreach (PhotonView view in photonViews)
        {
            Debug.Log("Found GameObject with PhotonView component: " + view.gameObject.name);
            // Do whatever you need with the GameObject here
        }

        // Continue searching in the children of the current GameObject
        foreach (Transform child in currentTransform)
        {
            CheckHierarchyForPhotonScripts(child);
        }
    }
    public override void OnDisconnected(DisconnectCause cause)
    {
        Debug.Log("Disconnected from server for reason: " + cause.ToString());
        // Load the main menu scene
        SceneManager.LoadScene(0);
    }
    public override void OnJoinRoomFailed(short returnCode, string message)
    {
        Debug.Log("Failed to join room: " + message);
        SceneManager.LoadScene(0);
    }
  

}
