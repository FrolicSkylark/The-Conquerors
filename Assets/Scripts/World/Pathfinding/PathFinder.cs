using System.Collections.Generic;
using UnityEngine;
using TheConquerors.Client.Game.Enum;

public class Pathfinder : MonoBehaviour
{
    private static readonly Vector2Int[] NeighborOffsets =
    {
        new Vector2Int(0, -1),
        new Vector2Int(0, 1),
        new Vector2Int(-1, 0),
        new Vector2Int(1, 0),
        new Vector2Int(-1, -1),
        new Vector2Int(1, -1),
        new Vector2Int(-1, 1),
        new Vector2Int(1, 1)
    };

    public List<Vector3> FindPath(Vector3 startWorldPos, Vector3 targetWorldPos, TerrainType terrainType)
    {
        int startX = Mathf.RoundToInt(startWorldPos.x / ClientGameConstants.TILE_SIZE);
        int startY = Mathf.RoundToInt(Mathf.Abs(startWorldPos.y) / ClientGameConstants.TILE_SIZE);
        int targetX = Mathf.RoundToInt(targetWorldPos.x / ClientGameConstants.TILE_SIZE);
        int targetY = Mathf.RoundToInt(Mathf.Abs(targetWorldPos.y) / ClientGameConstants.TILE_SIZE);

        List<Vector2Int> gridPath = null;

        if (IsWalkable(targetX, targetY, terrainType))
        {
            gridPath = FindPathToGridTarget(startX, startY, targetX, targetY, terrainType);
        }
        else
        {
            Vector2Int? bestTarget = FindNearestReachableTarget(startX, startY, targetX, targetY, terrainType);

            if (bestTarget.HasValue)
            {
                gridPath = FindPathToGridTarget(startX, startY, bestTarget.Value.x, bestTarget.Value.y, terrainType);
            }
        }

        if (gridPath == null)
            return null;

        List<Vector2Int> smoothPath = SmoothPath(gridPath, terrainType);
        return ConvertGridPathToWorldPath(smoothPath);
    }

    private List<Vector2Int> FindPathToGridTarget(int startX, int startY, int targetX, int targetY, TerrainType terrainType)
    {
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
                return RetraceGridPath(startNode, currentNode);
            }

            foreach (PathNode neighbor in GetNeighbors(currentNode, terrainType))
            {
                string neighborKey = GetNodeKey(neighbor.x, neighbor.y);

                if (closedList.Contains(neighborKey))
                    continue;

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

    private Vector2Int? FindNearestReachableTarget(int startX, int startY, int targetX, int targetY, TerrainType terrainType)
    {
        int maxRadius = Mathf.Max(MapController.mapWorldWidth, MapController.mapWorldHeight);

        for (int radius = 1; radius <= maxRadius; radius++)
        {
            List<Vector2Int> candidates = GetRingTiles(targetX, targetY, radius);

            candidates.Sort((a, b) =>
            {
                int distA = Mathf.Abs(a.x - targetX) + Mathf.Abs(a.y - targetY);
                int distB = Mathf.Abs(b.x - targetX) + Mathf.Abs(b.y - targetY);
                return distA.CompareTo(distB);
            });

            foreach (Vector2Int candidate in candidates)
            {
                if (!IsWalkable(candidate.x, candidate.y, terrainType))
                    continue;

                List<Vector2Int> testPath = FindPathToGridTarget(startX, startY, candidate.x, candidate.y, terrainType);

                if (testPath != null)
                    return candidate;
            }
        }

        return null;
    }

    private List<Vector2Int> GetRingTiles(int centerX, int centerY, int radius)
    {
        List<Vector2Int> tiles = new List<Vector2Int>();

        for (int y = centerY - radius; y <= centerY + radius; y++)
        {
            for (int x = centerX - radius; x <= centerX + radius; x++)
            {
                bool isOnRing = x == centerX - radius || x == centerX + radius ||
                                y == centerY - radius || y == centerY + radius;

                if (!isOnRing)
                    continue;

                if (x < 0 || x >= MapController.mapWorldWidth || y < 0 || y >= MapController.mapWorldHeight)
                    continue;

                tiles.Add(new Vector2Int(x, y));
            }
        }

        return tiles;
    }

    private List<Vector2Int> RetraceGridPath(PathNode startNode, PathNode endNode)
    {
        List<Vector2Int> path = new List<Vector2Int>();
        PathNode currentNode = endNode;

        while (currentNode != null && currentNode != startNode)
        {
            path.Add(new Vector2Int(currentNode.x, currentNode.y));
            currentNode = currentNode.cameFrom;
        }

        path.Reverse();
        return path;
    }

    private List<Vector2Int> SmoothPath(List<Vector2Int> rawPath, TerrainType terrainType)
    {
        if (rawPath == null || rawPath.Count <= 2)
            return rawPath;

        List<Vector2Int> smoothPath = new List<Vector2Int>();
        int currentIndex = 0;

        smoothPath.Add(rawPath[currentIndex]);

        while (currentIndex < rawPath.Count - 1)
        {
            int farthestReachableIndex = currentIndex + 1;

            for (int i = currentIndex + 1; i < rawPath.Count; i++)
            {
                if (HasLineOfSight(rawPath[currentIndex], rawPath[i], terrainType))
                {
                    farthestReachableIndex = i;
                }
                else
                {
                    break;
                }
            }

            smoothPath.Add(rawPath[farthestReachableIndex]);
            currentIndex = farthestReachableIndex;
        }

        return smoothPath;
    }

    private bool HasLineOfSight(Vector2Int from, Vector2Int to, TerrainType terrainType)
    {
        Vector2 start = new Vector2(from.x + 0.5f, from.y + 0.5f);
        Vector2 end = new Vector2(to.x + 0.5f, to.y + 0.5f);

        float distance = Vector2.Distance(start, end);
        int steps = Mathf.CeilToInt(distance * 2f);

        for (int i = 0; i <= steps; i++)
        {
            float t = steps == 0 ? 0f : (float)i / steps;
            Vector2 sample = Vector2.Lerp(start, end, t);

            int sampleX = Mathf.FloorToInt(sample.x);
            int sampleY = Mathf.FloorToInt(sample.y);

            if (!IsWalkable(sampleX, sampleY, terrainType))
                return false;
        }

        return true;
    }

    private List<Vector3> ConvertGridPathToWorldPath(List<Vector2Int> gridPath)
    {
        List<Vector3> worldPath = new List<Vector3>();

        foreach (Vector2Int point in gridPath)
        {
            float worldX = point.x * ClientGameConstants.TILE_SIZE;
            float worldY = -point.y * ClientGameConstants.TILE_SIZE;
            worldPath.Add(new Vector3(worldX, worldY, 0f));
        }

        return worldPath;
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

        bool sideA = IsWalkable(fromX + dx, fromY, terrainType);
        bool sideB = IsWalkable(fromX, fromY + dy, terrainType);

        return sideA && sideB;
    }

    private int GetStepCost(PathNode fromNode, PathNode toNode)
    {
        int dx = Mathf.Abs(fromNode.x - toNode.x);
        int dy = Mathf.Abs(fromNode.y - toNode.y);

        return (dx == 1 && dy == 1) ? 14 : 10;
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