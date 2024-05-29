using UnityEngine;
using System;

[Serializable]
public class TileIndex
{
    [field: SerializeField]
    public int Column { get; private set; }
    [field: SerializeField]
    public int Row { get; private set; }

    public TileIndex(int column, int row)
    {
        Column = column;
        Row = row;
    }

    public static TileIndex operator +(TileIndex firstTileIndex, TileIndex secondTileIndex)
    {
        return new TileIndex(firstTileIndex.Column + secondTileIndex.Column,
            firstTileIndex.Row + secondTileIndex.Row);
    }

    public static TileIndex operator -(TileIndex firstTileIndex, TileIndex secondTileIndex)
    {
        return new TileIndex(firstTileIndex.Column - secondTileIndex.Column,
            firstTileIndex.Row - secondTileIndex.Row);
    }

    public static bool operator !=(TileIndex firstTileIndex, TileIndex secondTileIndex)
    {
        return !(firstTileIndex == secondTileIndex);
    }

    public static bool operator ==(TileIndex firstTileIndex, TileIndex secondTileIndex)
    {
        if (ReferenceEquals(null, firstTileIndex)) return false;
        return firstTileIndex.Equals(secondTileIndex);
    }

    public override bool Equals(object obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != this.GetType()) return false;
        return Equals((TileIndex)obj);
    }

    protected bool Equals(TileIndex other)
    {
        return Column == other.Column && Row == other.Row;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            return (Column * 397) ^ Row;
        }
    }
}