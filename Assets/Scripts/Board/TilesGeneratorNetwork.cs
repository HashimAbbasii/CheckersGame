using Photon.Pun;
using System.Collections;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class TilesGeneratorNetwork : MonoBehaviour, ITilesGenerator
{
    public int BoardSize { get; private set; } = 8;
    public GameObject Tile;
    public Material WhiteMaterial;
    public Material BlackMaterial;
    public GameObject[] blackTilesArray;
    private List<GameObject> blackTilesList = new List<GameObject>();
    public List<GameObject> newList = new List<GameObject>();
    
    int[] indicesToFetch = { 8, 9, 10, 11 };

    private void Start()
    {
        CreateTileColumns();
        CreateTiles();
       // blackTilesArray = blackTilesList.ToArray();
       // StartCoroutine(fetchtiles());
    }

    IEnumerator fetchtiles()
    {
        yield return null;
        for (int i = 0; i < blackTilesList.Count; i++)
        {
           // Debug.Log("In List");
            if (i == 2 || i == 10 || i == 18 || i == 26)
            {
                //newList[i] = blackTilesList[i];
                newList.Add(blackTilesList[i]);
            }
            else
            {
                Debug.Log("Not Usable");
            }
        }
    }

    private void Awake()
    {
        // if (PlayerPrefs.HasKey("BoardSize"))
        //     BoardSize = PlayerPrefs.GetInt("BoardSize");
        
        if (ManagerHandler.Instance.dataManager.BoardSize != 0)
            BoardSize = ManagerHandler.Instance.dataManager.BoardSize;
    }

    private void CreateTileColumns()
    {
        for (var i = 0; i < BoardSize; ++i)
            CreateTileColumn(i);
    }

    private void CreateTileColumn(int columnIndex)
    {
        GameObject tileColumn = new GameObject("TileColumn" + columnIndex);
        tileColumn.transform.parent = this.gameObject.transform;
        tileColumn.transform.position = tileColumn.transform.parent.position + Vector3.right * columnIndex;
    }

    private void CreateTiles()
    {
        for (var columnIndex = 0; columnIndex < BoardSize; ++columnIndex)
        {
            for (var rowIndex = 0; rowIndex < BoardSize; ++rowIndex)
                CreateTile(columnIndex, rowIndex);
        }
    }

    private void CreateTile(int columnIndex, int rowIndex)
    {
        if (PhotonNetwork.IsMasterClient)
        {
            object[] data = new object[]
            {
                columnIndex,
                rowIndex,

            };



            var columnTransform = transform.GetChild(columnIndex);

            GameObject instantiatedTile = PhotonNetwork.Instantiate(Tile.name,
                columnTransform.position + Vector3.forward * rowIndex, Tile.transform.rotation, 0, data);
            //    instantiatedTile.transform.SetParent(columnTransform);


            instantiatedTile.name = "Tile" + rowIndex;
            if ((columnIndex + rowIndex) % 2 != 0)
            {
                instantiatedTile.GetComponent<Renderer>().material = WhiteMaterial;
            }
            else
            {
                instantiatedTile.GetComponent<Renderer>().material = BlackMaterial;
                // blackTilesList.Add(instantiatedTile); // Add the black tile to the list
            }


        }
    }
    
}