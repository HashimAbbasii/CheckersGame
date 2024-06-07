using UnityEngine;

public class TileClickDetectorNetwork : MonoBehaviour
{
    private TilePropertiesNetwork tileProperties;
    private PawnMoverNetwork pawnMover;

    private void Awake()
    {
        tileProperties = GetComponent<TilePropertiesNetwork>();
    }

    private void Start()
    {
        pawnMover = GameRuleManagerNetwork.Instance.networkScriptHandler.pawnMoverNetwork;
    }

    public void ChildPawnClicked()
    {
        OnMouseDown();
    }

    private void OnMouseDown()
    {

        //.............When u click its check u click on pawn and select and unselect the pawns............................// 
        if (tileProperties.IsOccupied())
        {
            //.......................When u clicked on pawns...............................//
            // Debug.Log("When u clicked on pawns");
            pawnMover.PawnClicked(tileProperties.GetPawn());
        }
        else
        {
            //.......................When u click on another tile in which pawn not Exist..............................//
          //  Debug.Log("When u click on another tile in which pawn not Exist");
            pawnMover.TileClicked(this.gameObject);
        }
    }

    public void ClickTile()
    {
        OnMouseDown();
    }
}