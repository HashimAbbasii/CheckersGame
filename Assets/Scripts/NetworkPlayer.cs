using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Photon.Pun;
using Photon.Pun.Demo.PunBasics;
using UnityEngine;
using System;

public class NetworkPlayer : MonoBehaviour
{
    public PhotonView photonView;

    public string playerName;
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Player Created");

        NetworkGameManager.Instance.networkPlayers.Add(this);

        NetworkGameManager.Instance.networkPlayers = NetworkGameManager.Instance.networkPlayers.OrderBy(ch => ch.photonView.ViewID).ToList();

        foreach (var view in NetworkGameManager.Instance.networkPlayers.Where(vw => vw.photonView.IsMine))
        {
            PhotonNetwork.NickName = NetworkGameManager.Instance.networkPlayers.IndexOf(view).ToString();
            NetworkGameManager.Instance.myNetworkPlayer = view;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
   
}
