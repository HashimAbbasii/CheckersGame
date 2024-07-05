using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using TMPro;

public class RoomEntry : MonoBehaviour
{
    public TMP_Text roomNameText;
    public TMP_Text roomNumberText;
    public TMP_Text Timer;
    public TMP_Text roomRule;
    public Button joinRoomButton;
    public TMP_Text playerName;

    private string roomName;

    public void Start()
    {
        joinRoomButton.onClick.AddListener(() =>
        {
           // MainSceneCanvasManager.Instance.MainMenu.gameObject.SetActive(false);

            if (PhotonNetwork.InLobby)
            {
                Debug.Log("Leave Lobby");
                PhotonNetwork.LeaveLobby();
            }

            PhotonNetwork.JoinRoom(roomName);

         //   referenceName.text = GameObject.Find("RoomName").GetComponent<TextMeshProUGUI>().text;
           // referenceName.text= PhotonNetwork.JoinRoom(roomName).ToString();
        });
    }

    //public void Initialize(string name, byte currentPlayers, byte maxPlayers)
    //{
    //    roomName = name;

    //    roomNameText.text = name;
    //    Timer.text = ManagerHandler.Instance.photonManager.referenceTime;
    //}
}
