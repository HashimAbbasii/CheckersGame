using UnityEngine;

public class AIPawnProperties : MonoBehaviour, IPawnProperties
{
    public PawnColor PawnColor { get; set; }
    public bool IsKing { get; set; }

    //public TileIndex GetTileIndex()
    //{
    //    return GetComponentInParent<TileProperties>().GetTileIndex();
    //}

    [ContextMenu("GetTileIndex")]
    public TileIndex GetTileIndex()
    {
        Debug.Log("Row =" + GetComponentInParent<TileProperties>().GetTileIndex().Row + " Col =" + GetComponentInParent<TileProperties>().GetTileIndex().Column);
        return GetComponentInParent<TileProperties>().GetTileIndex();
    }

    public void PromoteToKing()
    {
        IsKing = true;
    }

    public void AddPawnSelection()
    {
    }

    public void RemovePawnSelection()
    {
    }
}