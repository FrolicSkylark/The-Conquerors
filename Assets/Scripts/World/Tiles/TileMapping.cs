using UnityEngine.Tilemaps;

[System.Serializable]
public class TileMapping
{
    public TileBase baseTile;
    public TileBase edgeTile;
    public TileBase cornerTile;
    public TileBase invertedCornerTile;

    public TileBase overlayTile;
    public bool useResourceOverlay;
}