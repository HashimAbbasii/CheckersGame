using UnityEngine;

public class TilePropertiesNetwork : MonoBehaviour
{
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