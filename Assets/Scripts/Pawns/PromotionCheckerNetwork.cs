using UnityEngine;

public class PromotionCheckerNetwork : MonoBehaviour
{
    private int boardSize;

    private void Start()
    {
        boardSize = GetComponent<ITilesGenerator>().BoardSize;
    }

    public bool CheckPromotion(GameObject pawnToCheck)
    {
        var pawnProperties = pawnToCheck.GetComponent<IPawnProperties>();
        if (pawnProperties.IsKing) return false;
        
        var tileIndex = pawnProperties.GetTileIndex();
        int promotionRow = GetPromotionRow(pawnProperties);

        if (tileIndex.Row != promotionRow) return false;
        
        pawnProperties.PromoteToKing();
        return true;

    }

    private int GetPromotionRow(IPawnProperties pawnProperties)
    {
        return pawnProperties.PawnColor == PawnColor.Black ? boardSize - 1 : 0;
    }
}