using TMPro;
using UnityEngine;
using Photon.Pun;

public class TurnTextChangerNetwork : MonoBehaviour
{
    private TextMeshProUGUI turnTextNetwork;
    private Animator textAnimatorNetwork;

    [Header("TurnHighlightGameObjects")]
    public GameObject player0HighlightImg1Network;
    public GameObject player0HighlightImg2Network;

    public GameObject player1HighlightImg1Network;
    public GameObject player1HighlightImg2Network;
    public PhotonView photonView;
    [Header("PlayerNameText")]
    public TextMeshProUGUI player2NameNetwork;


    private void Start()
    {
        turnTextNetwork = GetComponent<TextMeshProUGUI>();
        textAnimatorNetwork = GetComponent<Animator>();
        photonView=GetComponent<PhotonView>();

        //if(ManagerHandler.Instance.dataManager.vsAI == true)
        //{
        //    player2NameNetwork.text = "Computer";
        //}
        //else
        //{
        //    player2NameNetwork.text = "Player 2";
        //}

    }

    public void ChangeTurnText(PawnColor pawnColor)
    {
        photonView.RPC(nameof(ChangeTurnTextNetwork), RpcTarget.All, pawnColor);
        //if(pawnColor == PawnColor.White)
        //{
        //    //turnTextNetwork.text = "White".ToUpper() + "'S TURN";

        //    player0HighlightImg1Network.gameObject.SetActive(false);
        //    player0HighlightImg2Network.gameObject.SetActive(false);

        //    player1HighlightImg1Network.gameObject.SetActive(true);
        //    player1HighlightImg2Network.gameObject.SetActive(true);



        //}
        //else
        //{
        //    //turnTextNetwork.text = "Black".ToUpper() + "'S TURN";

        //    player0HighlightImg1Network.gameObject.SetActive(true);
        //    player0HighlightImg2Network.gameObject.SetActive(true);

        //    player1HighlightImg1Network.gameObject.SetActive(false);
        //    player1HighlightImg2Network.gameObject.SetActive(false);

        //}
        ////turnText.text = pawnColor.ToString().ToUpper() + "'S TURN";
        //textAnimatorNetwork.SetTrigger("NextTurn");
    }
    [PunRPC]
    public void ChangeTurnTextNetwork(PawnColor pawnColor)
    {
        if (pawnColor == PawnColor.White)
        {
            //turnTextNetwork.text = "White".ToUpper() + "'S TURN";

            player0HighlightImg1Network.gameObject.SetActive(false);
            player0HighlightImg2Network.gameObject.SetActive(false);

            player1HighlightImg1Network.gameObject.SetActive(true);
            player1HighlightImg2Network.gameObject.SetActive(true);



        }
        else
        {
            //turnTextNetwork.text = "Black".ToUpper() + "'S TURN";

            player0HighlightImg1Network.gameObject.SetActive(true);
            player0HighlightImg2Network.gameObject.SetActive(true);

            player1HighlightImg1Network.gameObject.SetActive(false);
            player1HighlightImg2Network.gameObject.SetActive(false);

        }
        //turnText.text = pawnColor.ToString().ToUpper() + "'S TURN";
        textAnimatorNetwork.SetTrigger("NextTurn");
    }
}