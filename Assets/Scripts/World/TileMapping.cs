using UnityEngine.Tilemaps;

[System.Serializable]
public class TileMapping
{
    public TileBase baseTile;
    public TileBase edgeTile;
    public TileBase cornerTile;
    public TileBase invertedCornerTile;
}

// public class TileMapping
// {
//     public char symbol;
//     public string sprite;
//     public string edgeSprite;
//     public string cornerSprite;
//     public string invertedCornerSprite;
// }