public class PathNode
{
    public int x;
    public int y;

    public int gCost;
    public int hCost;
    public int fCost { get { return gCost + hCost; } }

    public PathNode cameFrom;

    public PathNode(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
}
