using System.Collections.Generic;
using UnityEngine;
using TheConquerors.Client.Game.Enum;

public class Pathfinder : MonoBehaviour
{
    public List<Vector3> FindPath(Vector3 startWorldPos, Vector3 targetWorldPos, TerrainType terrainType)
    {
        // Convert World Coordinates to Array Indexes
        int startX = Mathf.RoundToInt(startWorldPos.x / ClientGameConstants.TILE_SIZE);
        int startY = Mathf.RoundToInt(Mathf.Abs(startWorldPos.y) / ClientGameConstants.TILE_SIZE);
        int targetX = Mathf.RoundToInt(targetWorldPos.x / ClientGameConstants.TILE_SIZE);
        int targetY = Mathf.RoundToInt(Mathf.Abs(targetWorldPos.y) / ClientGameConstants.TILE_SIZE);

        if (!IsWalkable(targetX, targetY, terrainType)) return null;

        PathNode startNode = new PathNode(startX, startY);
        PathNode targetNode = new PathNode(targetX, targetY);

        List<PathNode> openList = new List<PathNode> { startNode };
        HashSet<string> closedList = new HashSet<string>();

        while (openList.Count > 0)
        {
            PathNode currentNode = openList[0];
            for (int i = 1; i < openList.Count; i++)
            {
                if (openList[i].fCost < currentNode.fCost || (openList[i].fCost == currentNode.fCost && openList[i].hCost < currentNode.hCost))
                {
                    currentNode = openList[i];
                }
            }

            openList.Remove(currentNode);
            closedList.Add($"{currentNode.x},{currentNode.y}");

            if (currentNode.x == targetNode.x && currentNode.y == targetNode.y)
            {
                return RetracePath(startNode, currentNode);
            }

            foreach (PathNode neighbor in GetNeighbors(currentNode))
            {
                if (closedList.Contains($"{neighbor.x},{neighbor.y}") || !IsWalkable(neighbor.x, neighbor.y, terrainType))
                {
                    continue;
                }

                int tentativeGCost = currentNode.gCost + 10; // 10 is the cost of one straight step

                // See if this neighbor is already in the open list
                PathNode existingNeighbor = openList.Find(n => n.x == neighbor.x && n.y == neighbor.y);

                if (existingNeighbor == null || tentativeGCost < existingNeighbor.gCost)
                {
                    if (existingNeighbor == null) existingNeighbor = neighbor;

                    existingNeighbor.gCost = tentativeGCost;
                    existingNeighbor.hCost = GetDistance(existingNeighbor, targetNode);
                    existingNeighbor.cameFrom = currentNode;

                    if (!openList.Contains(existingNeighbor)) openList.Add(existingNeighbor);
                }
            }
        }

        return null;
    }

    private List<Vector3> RetracePath(PathNode startNode, PathNode endNode)
    {
        List<Vector3> path = new List<Vector3>();
        PathNode currentNode = endNode;

        while (currentNode != startNode)
        {
            float worldX = currentNode.x * ClientGameConstants.TILE_SIZE;
            float worldY = -currentNode.y * ClientGameConstants.TILE_SIZE;
            path.Add(new Vector3(worldX, worldY, 0));

            currentNode = currentNode.cameFrom;
        }

        path.Reverse();
        return path;
    }

    private List<PathNode> GetNeighbors(PathNode node)
    {
        return new List<PathNode>
        {
            new PathNode(node.x, node.y - 1),
            new PathNode(node.x, node.y + 1),
            new PathNode(node.x - 1, node.y),
            new PathNode(node.x + 1, node.y)
        };
    }

    private int GetDistance(PathNode nodeA, PathNode nodeB)
    {
        int dstX = Mathf.Abs(nodeA.x - nodeB.x);
        int dstY = Mathf.Abs(nodeA.y - nodeB.y);
        return dstX + dstY;
    }

    private bool IsWalkable(int x, int y, TerrainType myTerrainType)
    {
        // Checks if the coordinate is out of bounds
        if (x < 0 || x >= MapController.mapWorldWidth || y < 0 || y >= MapController.mapWorldHeight) return false;

        TileData tile = MapController.mapGrid[x, y];

        // Sanity check and check if the tile is occupied by a building
        if (tile == null) return false;
        if (tile.blockedByBuilding) return false;

        // Check if the tile's terrain type is walkable by the troop (myTerrainType)
        return myTerrainType.isValidPosition(tile);
    }
}