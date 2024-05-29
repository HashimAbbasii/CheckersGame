using System;
using UnityEngine;

[Serializable]
public class Move
{
    [field:SerializeField]
    public TileIndex From { get; private set; }
    [field:SerializeField]
    public TileIndex To { get; private set; }
    [field:SerializeField]
    public GameObject CapturedPawn { get; set; }
    [field:SerializeField]
    public bool IsMulticapturing { get; set; }
    [field:SerializeField]
    public bool WasPawnPromoted { get; set; }
    [field:SerializeField]
    public int Score { get; set; }

    public Move(TileIndex from, TileIndex to)
    {
        From = from;
        To = to;
    }
}