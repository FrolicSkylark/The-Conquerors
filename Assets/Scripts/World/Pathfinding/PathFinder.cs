using System.Collections.Generic;
using UnityEngine;
using TheConquerors.Client.Game.Enum;

public class Pathfinder : MonoBehaviour
{
    private static readonly Vector2Int[] NeighborOffsets =
    {
        new Vector2Int(0, -1),   // Up
        new Vector2Int(0, 1),    // Down
        new Vector2Int(-1, 0),   // Left
        new Vector2Int(1, 0),    // Right
        new Vector2Int(-1, -1),  // UpLeft
        new Vector2Int(1, -1),   // UpRight
        new Vector2Int(-1, 1),   // DownLeft
        new Vector2Int(1, 1)     // DownRight
    };

    public List<Vector3> FindPath(Vector3 startWorldPos, Vector3 targetWorldPos, TerrainType terrainType)
    {
        int startX = Mathf.RoundToInt(startWorldPos.x / ClientGameConstants.TILE_SIZE);
        int startY = Mathf.RoundToInt(Mathf.Abs(startWorldPos.y) / ClientGameConstants.TILE_SIZE);
        int targetX = Mathf.RoundToInt(targetWorldPos.x / ClientGameConstants.TILE_SIZE);
        int targetY = Mathf.RoundToInt(Mathf.Abs(targetWorldPos.y) / ClientGameConstants.TILE_SIZE);

        if (!IsWalkable(targetX, targetY, terrainType))
            return null;

        PathNode startNode = new PathNode(startX, startY);
        PathNode targetNode = new PathNode(targetX, targetY);

        startNode.gCost = 0;
        startNode.hCost = GetDistance(startNode, targetNode);

        List<PathNode> openList = new List<PathNode> { startNode };
        HashSet<string> closedList = new HashSet<string>();

        while (openList.Count > 0)
        {
            PathNode currentNode = openList[0];

            for (int i = 1; i < openList.Count; i++)
            {
                if (openList[i].fCost < currentNode.fCost ||
                    (openList[i].fCost == currentNode.fCost && openList[i].hCost < currentNode.hCost))
                {
                    currentNode = openList[i];
                }
            }

            openList.Remove(currentNode);
            closedList.Add(GetNodeKey(currentNode.x, currentNode.y));

            if (currentNode.x == targetNode.x && currentNode.y == targetNode.y)
            {
                return RetracePath(startNode, currentNode);
            }

            foreach (PathNode neighbor in GetNeighbors(currentNode, terrainType))
            {
                string neighborKey = GetNodeKey(neighbor.x, neighbor.y);

                if (closedList.Contains(neighborKey)) continue;

                int tentativeGCost = currentNode.gCost + GetStepCost(currentNode, neighbor);

                PathNode existingNeighbor = openList.Find(n => n.x == neighbor.x && n.y == neighbor.y);

                if (existingNeighbor == null || tentativeGCost < existingNeighbor.gCost)
                {
                    if (existingNeighbor == null)
                        existingNeighbor = neighbor;

                    existingNeighbor.gCost = tentativeGCost;
                    existingNeighbor.hCost = GetDistance(existingNeighbor, targetNode);
                    existingNeighbor.cameFrom = currentNode;

                    if (!openList.Contains(existingNeighbor))
                        openList.Add(existingNeighbor);
                }
            }
        }

        return null;
    }

    private List<Vector3> RetracePath(PathNode startNode, PathNode endNode)
    {
        List<Vector3> path = new List<Vector3>();
        PathNode currentNode = endNode;

        while (currentNode != null && currentNode != startNode)
        {
            float worldX = currentNode.x * ClientGameConstants.TILE_SIZE;
            float worldY = -currentNode.y * ClientGameConstants.TILE_SIZE;
            path.Add(new Vector3(worldX, worldY, 0f));

            currentNode = currentNode.cameFrom;
        }

        path.Reverse();
        return path;
    }

    private List<PathNode> GetNeighbors(PathNode node, TerrainType terrainType)
    {
        List<PathNode> neighbors = new List<PathNode>();

        foreach (Vector2Int offset in NeighborOffsets)
        {
            int neighborX = node.x + offset.x;
            int neighborY = node.y + offset.y;

            if (!CanMoveToNeighbor(node.x, node.y, neighborX, neighborY, terrainType))
                continue;

            neighbors.Add(new PathNode(neighborX, neighborY));
        }

        return neighbors;
    }

    private bool CanMoveToNeighbor(int fromX, int fromY, int toX, int toY, TerrainType terrainType)
    {
        if (!IsWalkable(toX, toY, terrainType))
            return false;

        int dx = toX - fromX;
        int dy = toY - fromY;

        bool isDiagonal = Mathf.Abs(dx) == 1 && Mathf.Abs(dy) == 1;

        if (!isDiagonal)
            return true;

        // Prevent cutting through corners:
        // To move diagonally, both adjacent side tiles must also be walkable.
        bool sideA = IsWalkable(fromX + dx, fromY, terrainType);
        bool sideB = IsWalkable(fromX, fromY + dy, terrainType);

        return sideA && sideB;
    }

    private int GetStepCost(PathNode fromNode, PathNode toNode)
    {
        int dx = Mathf.Abs(fromNode.x - toNode.x);
        int dy = Mathf.Abs(fromNode.y - toNode.y);

        if (dx == 1 && dy == 1)
            return 14; // diagonal

        return 10; // straight
    }

    private int GetDistance(PathNode nodeA, PathNode nodeB)
    {
        int dstX = Mathf.Abs(nodeA.x - nodeB.x);
        int dstY = Mathf.Abs(nodeA.y - nodeB.y);

        if (dstX > dstY)
            return 14 * dstY + 10 * (dstX - dstY);

        return 14 * dstX + 10 * (dstY - dstX);
    }

    private string GetNodeKey(int x, int y)
    {
        return $"{x},{y}";
    }

    private bool IsWalkable(int x, int y, TerrainType myTerrainType)
    {
        if (x < 0 || x >= MapController.mapWorldWidth || y < 0 || y >= MapController.mapWorldHeight)
            return false;

        TileData tile = MapController.mapGrid[x, y];

        if (tile == null)
            return false;

        if (tile.blockedByBuilding)
            return false;

        return myTerrainType.isValidPosition(tile);
    }
}