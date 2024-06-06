using Photon.Pun;
using UnityEngine;

public class PawnClickDetectorNetwork : MonoBehaviour
{
    private void OnMouseDown()
    {
        //if (GameControllerNetwork.turn != int.Parse(PhotonNetwork.NickName)) return;
        GetComponentInParent<TileClickDetectorNetwork>().ChildPawnClicked();
    }
}
