using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class ProceduralGenerationAlgorithms 
{
    public static HashSet<Vector2Int> SimpleRandomWalk(Vector2Int startPosition, int walkLength)
    {
        HashSet<Vector2Int> path = new HashSet<Vector2Int>();

        path.Add(startPosition);
        var previousPosition = startPosition;

        for (int i = 0; i < walkLength; i++)
        {
            var newPosition = previousPosition + Direction2D.GetRandomCardinalDirection(); 
            path.Add(newPosition);
            previousPosition = newPosition; 
        }
        return path;
    }

    public static List<Vector2Int> RandomWalkCorridor(Vector2Int startPosition, int corridorLength)
    {
        List<Vector2Int> corridor = new List<Vector2Int>();
        var direction = Direction2D.GetRandomCardinalDirection();
        
        var currentPosition = startPosition;
        corridor.Add(currentPosition);
        for (int i = 0; i < corridorLength; i++)
        {
            currentPosition += direction;
            corridor.Add(currentPosition);
        }
        return corridor;
    }

    //Metodo para partición binaria del espacio (crear salas de antemano)
    public static List<BoundsInt> BinarySpacePartitioning(BoundsInt spaceToSplit, int minWidth, int minHeight)
    {
        Queue<BoundsInt> roomsQueue = new Queue<BoundsInt>();
        List<BoundsInt> roomsList = new List<BoundsInt>();
        roomsQueue.Enqueue(spaceToSplit);
        while (roomsQueue.Count > 0)
        {
            var room = roomsQueue.Dequeue();
            if(room.size.y >= minHeight && room.size.x >= minWidth)
            {
                if (Random.value < 0.5f)
                {
                    if (room.size.y >= minHeight * 2)
                    {
                        SplitHorizontally(minHeight, roomsQueue, room);
                    }
                    else if (room.size.x >= minWidth * 2)
                    {
                        SplitVertically(minWidth, roomsQueue, room);
                    }
                    else if (room.size.x >= minWidth && room.size.y >= minHeight)
                    {
                        roomsList.Add(room);
                    }
                }
                else
                {
                    if (room.size.x >= minWidth * 2)
                    {
                        SplitVertically(minWidth, roomsQueue, room);
                    }
                    else if (room.size.y >= minHeight * 2)
                    {
                        SplitHorizontally(minHeight, roomsQueue, room);
                    }
                    else if (room.size.x >= minWidth && room.size.y >= minHeight)
                    {
                        roomsList.Add(room);
                    }
                }
            }
        }
        return roomsList;
    }

    private static void SplitVertically(int minWidth, Queue<BoundsInt> roomsQueue, BoundsInt room)
    {
        var xSplit = Random.Range(1, room.size.x);
        BoundsInt room1 = new BoundsInt(room.min, new Vector3Int(xSplit, room.size.y, room.size.z));
        BoundsInt room2 = new BoundsInt(new Vector3Int(room.min.x + xSplit, room.min.y, room.min.z),
            new Vector3Int(room.size.x - xSplit, room.size.y, room.size.z));
        roomsQueue.Enqueue(room1);
        roomsQueue.Enqueue(room2);
    }

    private static void SplitHorizontally(int minHeight, Queue<BoundsInt> roomsQueue, BoundsInt room)
    {
        var ySplit = Random.Range(1, room.size.y);
        BoundsInt room1 = new BoundsInt(room.min, new Vector3Int(room.size.x, ySplit, room.size.z));
        BoundsInt room2 = new BoundsInt(new Vector3Int(room.min.x, room.min.y + ySplit, room.min.z),
            new Vector3Int(room.size.x, room.size.y - ySplit, room.size.z));
        roomsQueue.Enqueue(room1);
        roomsQueue.Enqueue(room2);
    }
}

public static class Direction2D
{
    public static List<Vector2Int> cardinalDirectionsList = new List<Vector2Int>
    {
        new Vector2Int(0,1), //up
        new Vector2Int(1,0), //right
        new Vector2Int(0, -1), // down
        new Vector2Int(-1, 0) //left
    };

    public static List<Vector2Int> diagonalDirectionsList = new List<Vector2Int>
    {
        new Vector2Int(1, 1), //up-right
        new Vector2Int(1,-1), //right-down
        new Vector2Int(-1, -1), // down-left
        new Vector2Int(-1, 1) //left-up 
    };

    public static List<Vector2Int> eightDirectionsList = new List<Vector2Int>
    {
        new Vector2Int(0,1), //up
        new Vector2Int(1, 1), //up-right
        new Vector2Int(1,0), //right
        new Vector2Int(1,-1), //right-down
        new Vector2Int(0, -1), // down
        new Vector2Int(-1, -1), // down-left
        new Vector2Int(-1, 0), //left
        new Vector2Int(-1, 1) //left-up 
    };

    public static Vector2Int GetRandomCardinalDirection()
    {
        return cardinalDirectionsList[Random.Range(0, cardinalDirectionsList.Count)];
    }

    public static HashSet<Vector2Int> FillDungeonArea(HashSet<Vector2Int> floorPositions, int maxHoleSize = 20)
    {
        if (floorPositions == null || floorPositions.Count == 0)
            return floorPositions;

        // 1️⃣ Determinar límites
        int minX = int.MaxValue, maxX = int.MinValue;
        int minY = int.MaxValue, maxY = int.MinValue;
        foreach (var pos in floorPositions)
        {
            if (pos.x < minX) minX = pos.x;
            if (pos.x > maxX) maxX = pos.x;
            if (pos.y < minY) minY = pos.y;
            if (pos.y > maxY) maxY = pos.y;
        }

        minX--; minY--;
        maxX++; maxY++;

        HashSet<Vector2Int> visited = new HashSet<Vector2Int>();
        HashSet<Vector2Int> filled = new HashSet<Vector2Int>(floorPositions);

        // 2️⃣ Revisar cada celda vacía dentro del área
        for (int x = minX; x <= maxX; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                Vector2Int start = new Vector2Int(x, y);
                if (floorPositions.Contains(start) || visited.Contains(start))
                    continue;

                // Flood fill local para identificar cavidad
                Queue<Vector2Int> queue = new Queue<Vector2Int>();
                HashSet<Vector2Int> cavity = new HashSet<Vector2Int>();

                queue.Enqueue(start);
                visited.Add(start);
                cavity.Add(start);

                bool touchesEdge = false;

                while (queue.Count > 0)
                {
                    Vector2Int current = queue.Dequeue();

                    foreach (var dir in cardinalDirectionsList)
                    {
                        Vector2Int neighbor = current + dir;
                        if (neighbor.x < minX || neighbor.x > maxX || neighbor.y < minY || neighbor.y > maxY)
                        {
                            touchesEdge = true; // toca el borde exterior
                            continue;
                        }

                        if (floorPositions.Contains(neighbor) || visited.Contains(neighbor))
                            continue;

                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                        cavity.Add(neighbor);
                    }
                }

                // 3️⃣ Si la cavidad no toca el borde y es pequeña → rellenar
                if (!touchesEdge && cavity.Count <= maxHoleSize)
                {
                    foreach (var pos in cavity)
                    {
                        filled.Add(pos);
                    }
                }
            }
        }

        return filled;
    }

}
