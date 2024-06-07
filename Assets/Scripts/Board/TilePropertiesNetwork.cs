using Photon.Pun;
using UnityEngine;

public class TilePropertiesNetwork : MonoBehaviour
{
    public PhotonView photonView;
    private void Awake()
    {
        photonView=GetComponent<PhotonView>();
    }
    private void Start()
    {
        var columnIndex = (int)photonView.InstantiationData[0];
        var rowIndex = (int)photonView.InstantiationData[1];

        var columnTransform = GameRuleManagerNetwork.Instance.networkScriptHandler.tilesGeneratorNetwork.transform.GetChild(columnIndex);

           transform.SetParent(columnTransform);
           gameObject.name = "Tile" + rowIndex;

        if ((columnIndex + rowIndex) % 2 != 0)
        {
            GetComponent<Renderer>().material = GameRuleManagerNetwork.Instance.networkScriptHandler.tilesGeneratorNetwork.WhiteMaterial;
        }
        else
        {
            GetComponent<Renderer>().material = GameRuleManagerNetwork.Instance.networkScriptHandler.tilesGeneratorNetwork.BlackMaterial;
            // blackTilesList.Add(instantiatedTile); // Add the black tile to the list
        }


    }
    public bool IsOccupied()
    {
        // Debug.Log("isOccupied");
        return GetComponentInChildren<IPawnProperties>() != null;
    }

    public GameObject GetPawn()
    {
        return GetComponentInChildren<IPawnProperties>().gameObject;
    }

    public TileIndex GetTileIndex()
    {
        return new TileIndex(transform.parent.GetSiblingIndex(), transform.GetSiblingIndex());
    }
}