using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class WallGenerator
{
    public static void CreateWalls(HashSet<Vector2Int> floorPositions, TileMapVisualizer tilemapVisualizer)
    {
        var basicWallPositions = FindWallsInDirections(floorPositions, Direction2D.cardinalDirectionsList);
        var cornerWallPositions = FindWallsInDirections(floorPositions, Direction2D.diagonalDirectionsList);
        CreateBasicWalls(tilemapVisualizer, basicWallPositions, floorPositions);
        CreateCornerWalls(tilemapVisualizer, cornerWallPositions, floorPositions);

        // 🔍 Mostrar el perímetro del piso y su binario de 8 direcciones
        // 🔍 Mostrar el perímetro del piso y su binario de 8 direcciones (agrupado y legible)
        // Lista para almacenar los tiles del borde (celdas vacías al lado del piso)
        var perimeterFloorTiles = new List<Vector2Int>();

        foreach (var pos in floorPositions)
        {
            // Revisar las 8 direcciones para encontrar celdas vacías alrededor del piso
            foreach (var dir in Direction2D.eightDirectionsList)
            {
                Vector2Int neighbourPos = pos + dir;

                // Solo agregamos la celda vacía al borde
                if (!floorPositions.Contains(neighbourPos) && !perimeterFloorTiles.Contains(neighbourPos))
                {
                    perimeterFloorTiles.Add(neighbourPos);
                }
            }
        }

        // Ordenar por coordenadas (Y, luego X) para debug
        perimeterFloorTiles = perimeterFloorTiles
            .OrderBy(p => p.y)
            .ThenBy(p => p.x)
            .ToList();

        Debug.Log($"🟫 Total de posiciones de borde detectadas: {perimeterFloorTiles.Count}");

        // Generar el binario de vecinos para cada celda vacía
        foreach (var pos in perimeterFloorTiles)
        {
            string binary = "";
            string detail = $"🟩 Tile {pos}\n";

            foreach (var dir in Direction2D.eightDirectionsList)
            {
                Vector2Int neighbor = pos + dir;
                bool hasFloor = floorPositions.Contains(neighbor);
                binary += hasFloor ? "1" : "0";

                string arrow = "?";
                if (dir == new Vector2Int(0, 1)) arrow = "↑";
                else if (dir == new Vector2Int(1, 1)) arrow = "↗";
                else if (dir == new Vector2Int(1, 0)) arrow = "→";
                else if (dir == new Vector2Int(1, -1)) arrow = "↘";
                else if (dir == new Vector2Int(0, -1)) arrow = "↓";
                else if (dir == new Vector2Int(-1, -1)) arrow = "↙";
                else if (dir == new Vector2Int(-1, 0)) arrow = "←";
                else if (dir == new Vector2Int(-1, 1)) arrow = "↖";

                detail += $"  {arrow}  ({dir.x}, {dir.y}) -> {(hasFloor ? "1" : "0")}  en {neighbor}\n";
            }

            int binaryInt = Convert.ToInt32(binary, 2);
            detail += $"Binario: {binary} (int: {binaryInt})";
            Debug.Log(detail);
        }


        //WallBinaryChecker.CheckCornerWallBinaries(cornerWallPositions, floorPositions);
        //var missingWalls = WallGapFinder.FindMissingWallsWithBinary(floorPositions, tilemapVisualizer.WallTilemap);

        //Debug.Log($"Huecos de muro detectados: {missingWalls.Count}");
        //foreach (var m in missingWalls)
        //{
        //    Debug.Log($"Pos: {m.position} → Bin: {m.binary} → Int: {m.binaryInt}");
        //}


    }

    //private static void CreateCornerWalls(TileMapVisualizer tilemapVisualizer, HashSet<Vector2Int> cornerWallPositions, HashSet<Vector2Int> floorPositions)
    //{
    //    foreach (var position in cornerWallPositions)
    //    {
    //        string neighboursBinaryType = "";
    //        foreach (var direction in Direction2D.eightDirectionsList)
    //        {
    //            var neighbourPosition = position + direction;
    //            neighboursBinaryType += floorPositions.Contains(neighbourPosition) ? "1" : "0";
    //        }

    //        int typeAsInt = Convert.ToInt32(neighboursBinaryType, 2);

    //        // 🔎 Verificamos si el binario pertenece a algún tipo conocido de pared
    //        bool isKnownType =
    //            WallTypesHelper.wallInnerCornerDownLeft.Contains(typeAsInt) ||
    //            WallTypesHelper.wallInnerCornerDownRight.Contains(typeAsInt) ||
    //            WallTypesHelper.wallDiagonalCornerDownLeft.Contains(typeAsInt) ||
    //            WallTypesHelper.wallDiagonalCornerDownRight.Contains(typeAsInt) ||
    //            WallTypesHelper.wallDiagonalCornerUpLeft.Contains(typeAsInt) ||
    //            WallTypesHelper.wallDiagonalCornerUpRight.Contains(typeAsInt) ||
    //            WallTypesHelper.wallFullEightDirections.Contains(typeAsInt) ||
    //            WallTypesHelper.wallBottmEightDirections.Contains(typeAsInt);

    //        if (!isKnownType)
    //        {
    //            Debug.LogWarning($"⚠️ Tile no pintado en {position} → bin: {neighboursBinaryType} (int: {typeAsInt})");
    //        }

    //        // Pinta de todos modos, para mantener coherencia
    //        tilemapVisualizer.PaintSingleCornerWall(position, neighboursBinaryType);
    //    }
    //}


    private static void CreateCornerWalls(TileMapVisualizer tilemapVisualizer, HashSet<Vector2Int> cornerWallPositions, HashSet<Vector2Int> floorPositions)
    {
        foreach (var position in cornerWallPositions)
        {
            string neighboursBinaryType = "";
            foreach (var direction in Direction2D.eightDirectionsList)
            {
                var neighbourPosition = position + direction;
                if (floorPositions.Contains(neighbourPosition))

                {
                    neighboursBinaryType += "1";
                }
                else
                {
                    neighboursBinaryType += "0";
                }
            }
            //🔎 Depuración: muestra posición y binario real
            //Debug.Log($"Wall at {position} => {neighboursBinaryType} ({Convert.ToInt32(neighboursBinaryType, 2)})");
            tilemapVisualizer.PaintSingleCornerWall(position, neighboursBinaryType);
        }
    }

    private static void CreateBasicWalls(TileMapVisualizer tilemapVisualizer, HashSet<Vector2Int> basicWallPositions, HashSet<Vector2Int> floorPositions)
    {
        foreach (var position in basicWallPositions)
        {
            string neighboursBinaryType = "";
            foreach (var direction in Direction2D.cardinalDirectionsList)
            {
                var neighbourPosition = position + direction;
                if (floorPositions.Contains(neighbourPosition))
                {
                    neighboursBinaryType += "1";
                }
                else
                {
                    neighboursBinaryType += "0";
                }
            }
            tilemapVisualizer.PaintSingleBasicWall(position, neighboursBinaryType);
        }
    }

    private static HashSet<Vector2Int> FindWallsInDirections(HashSet<Vector2Int> floorPositions, List<Vector2Int> directionList)
    {
        HashSet<Vector2Int> wallPositions = new HashSet<Vector2Int>();
        foreach (var position in floorPositions)
        {
            foreach (var direction in directionList)
            {
                var neighbourPosition = position + direction;
                if (floorPositions.Contains(neighbourPosition) == false)
                    wallPositions.Add(neighbourPosition);
            }
        }
        return wallPositions;
    }

}

//public static class WallBinaryChecker
//{
//    public static void CheckCornerWallBinaries(
//     HashSet<Vector2Int> cornerWallPositions,
//     HashSet<Vector2Int> floorPositions)
//    {
//        // Diccionario: binario → lista de posiciones que lo generan
//        Dictionary<string, List<Vector2Int>> orphanBinaries = new Dictionary<string, List<Vector2Int>>();

//        foreach (var position in cornerWallPositions)
//        {
//            string neighboursBinaryType = "";
//            foreach (var direction in Direction2D.eightDirectionsList)
//            {
//                var neighbourPosition = position + direction;
//                neighboursBinaryType += floorPositions.Contains(neighbourPosition) ? "1" : "0";
//            }

//            int typeAsInt = Convert.ToInt32(neighboursBinaryType, 2);

//            // Detecta si el binario no pertenece a ninguno conocido
//            bool isKnownType =
//                WallTypesHelper.wallInnerCornerDownLeft.Contains(typeAsInt) ||
//                WallTypesHelper.wallInnerCornerDownRight.Contains(typeAsInt) ||
//                WallTypesHelper.wallInnerCornerUpLeft.Contains(typeAsInt) ||
//                WallTypesHelper.wallInnerCornerUpRight.Contains(typeAsInt) ||
//                WallTypesHelper.wallDiagonalCornerDownLeft.Contains(typeAsInt) ||
//                WallTypesHelper.wallDiagonalCornerDownRight.Contains(typeAsInt) ||
//                WallTypesHelper.wallDiagonalCornerUpLeft.Contains(typeAsInt) ||
//                WallTypesHelper.wallDiagonalCornerUpRight.Contains(typeAsInt) ||
//                WallTypesHelper.wallFullEightDirections.Contains(typeAsInt) ||
//                WallTypesHelper.wallBottmEightDirections.Contains(typeAsInt);

//            if (!isKnownType)
//            {
//                if (!orphanBinaries.ContainsKey(neighboursBinaryType))
//                    orphanBinaries[neighboursBinaryType] = new List<Vector2Int>();

//                orphanBinaries[neighboursBinaryType].Add(position);
//            }
//        }

//        Debug.Log("----- 🧩 BINARIOS HUÉRFANOS DETECTADOS -----");
//        foreach (var kvp in orphanBinaries)
//        {
//            int intValue = Convert.ToInt32(kvp.Key, 2);
//            Debug.Log($"Binario: {kvp.Key} (int: {intValue}) → {kvp.Value.Count} ocurrencias");

//            // Muestra algunas posiciones para inspección visual
//            foreach (var pos in kvp.Value.Take(5))
//            {
//                Debug.Log($"   ↳ Posición: {pos}");
//            }
//        }

//        Debug.Log($"Total de tipos únicos de binarios huérfanos: {orphanBinaries.Count}");
//    }


//}

public class MissingWallInfo
{
    public Vector2Int position;
    public string binary;
    public int binaryInt;

    public MissingWallInfo(Vector2Int pos, string bin)
    {
        position = pos;
        binary = bin;
        binaryInt = Convert.ToInt32(bin, 2);
    }
}

public static class WallGapFinder
{
    // 8 direcciones para binario
    private static readonly Vector2Int[] eightDirections = new Vector2Int[]
    {
        new Vector2Int(0,1), new Vector2Int(1,1), new Vector2Int(1,0), new Vector2Int(1,-1),
        new Vector2Int(0,-1), new Vector2Int(-1,-1), new Vector2Int(-1,0), new Vector2Int(-1,1)
    };

    // 4 direcciones ortogonales para huecos
    private static readonly Vector2Int[] fourDirections = new Vector2Int[]
    {
        Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
    };

    public static List<MissingWallInfo> FindMissingWallsWithBinary(HashSet<Vector2Int> floorPositions, Tilemap wallsTilemap)
    {
        HashSet<Vector2Int> missingPositions = new HashSet<Vector2Int>();

        // Detectar posiciones alrededor del piso que no tienen muro
        foreach (var floorPos in floorPositions)
        {
            foreach (var dir in fourDirections)
            {
                Vector2Int candidate = floorPos + dir;

                // Ya es piso → ignorar
                if (floorPositions.Contains(candidate))
                    continue;

                Vector3Int cellPos = new Vector3Int(candidate.x, candidate.y, 0);

                // Ya tiene muro → ignorar
                if (wallsTilemap.HasTile(cellPos))
                    continue;

                // Solo agregar si no está repetido
                missingPositions.Add(candidate);
            }
        }

        List<MissingWallInfo> result = new List<MissingWallInfo>();

        // Calcular binario de 8 direcciones solo basado en tiles de piso
        foreach (var pos in missingPositions)
        {
            string bin = "";
            foreach (var dir in eightDirections)
            {
                Vector2Int neighbour = pos + dir;
                bin += floorPositions.Contains(neighbour) ? "1" : "0";
            }

            result.Add(new MissingWallInfo(pos, bin));
        }

        return result;
    }
}
