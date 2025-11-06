using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileMapVisualizer : MonoBehaviour
{
    [SerializeField]
    private Tilemap floorTilemap;

    [SerializeField] public Tilemap wallLeftTilemap;
    [SerializeField] public Tilemap wallRightTilemap;
    [SerializeField] public Tilemap wallTopTilemap;
    [SerializeField] public Tilemap wallBottomTilemap;

    [SerializeField]
    private TileBase floorTile, wallTop, wallSideRight, wallSideLeft, wallBottom, wallFull, wallVerticalDouble, wallHorizontalDouble,
        wallInnerCornerDownLeft, wallInnerCornerDownRight, wallDiagonalHorizontalLeft, wallDiagonalHorizontalRight,
        wallDiagonalCornerDownLeft, wallDiagonalCornerDownRight, wallDiagonalCornerUpRight, wallDiagonalCornerUpLeft, wallDiagonalDoubleVerticalUp, wallDiagonalDoubleVerticalDown;
        //wallInnerCornerUpLeft, wallInnerCornerUpRight;

    public void PaintFloorTiles(IEnumerable<Vector2Int> floorPositions)
    {
        PaintTiles(floorPositions, floorTilemap, floorTile);
    }
        
    private void PaintTiles(IEnumerable<Vector2Int> positions, Tilemap tilemap, TileBase tile)
    {
        foreach (var position in positions)
        {
            PaintSingleTile(tilemap, tile, position);
        }
    }


    private void PaintSingleTile(Tilemap tilemap, TileBase tile, Vector2Int position)
    {
        //var tilePosition = tilemap.WorldToCell((Vector3Int)position);
        tilemap.SetTile((Vector3Int)position, tile);
         
    }

    public void Clear()
    {
        floorTilemap.ClearAllTiles();
        wallLeftTilemap.ClearAllTiles();
        wallRightTilemap.ClearAllTiles();
        wallTopTilemap.ClearAllTiles();
        wallBottomTilemap.ClearAllTiles();
    }

    internal void PaintSingleBasicWall(Vector2Int position, string binaryType)
    {
        var typeAsInt = Convert.ToInt32(binaryType, 2);
        Tilemap targetTilemap = null;
        TileBase tile = null;
        Matrix4x4 transformMatrix = Matrix4x4.identity; // Por defecto sin transformación

        if (WallTypesHelper.wallTop.Contains(typeAsInt))
        {
            tile = wallTop;
            var tilePosition = (Vector3Int)position;

            wallTopTilemap.SetTile(tilePosition, tile);

            // Aplicar un pequeño desplazamiento visual solo a estos tiles
            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(0.225f, -0.375f, 0f), // Offset X,Y,Z
                Quaternion.identity,
                Vector3.one
            );
            wallTopTilemap.SetTransformMatrix(tilePosition, matrix);
        }
        else if (WallTypesHelper.wallSideLeft.Contains(typeAsInt))
        {
            tile = wallSideLeft;
            var tilePosition = (Vector3Int)position;
            // Colocar el tile
            wallLeftTilemap.SetTile(tilePosition, tile);

            // Aplicar un pequeño desplazamiento visual solo a estos tiles
            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(0.25f, -0.15f, 0f), // Offset X,Y,Z
                Quaternion.identity,
                Vector3.one
            );
            wallLeftTilemap.SetTransformMatrix(tilePosition, matrix);

        }
        else if (WallTypesHelper.wallSideRight.Contains(typeAsInt))
        {
            tile = wallSideRight;
            var tilePosition = (Vector3Int)position;
            wallRightTilemap.SetTile(tilePosition, tile);

            // Aplicar un pequeño desplazamiento visual solo a estos tiles
            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(-0.25f, -0.375f, 0f), // Offset X,Y,Z
                Quaternion.identity,
                Vector3.one
            );
            wallRightTilemap.SetTransformMatrix(tilePosition, matrix);

        }
        else if (WallTypesHelper.wallBottm.Contains(typeAsInt))
        {
            tile = wallBottom;
            var tilePosition = (Vector3Int)position;

            // Colocar el tile
            wallBottomTilemap.SetTile(tilePosition, tile);

            // Aplicar un pequeño desplazamiento visual solo a estos tiles
            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(-0.225f, -0.15f, 0f), // Offset X,Y,Z
                Quaternion.identity,
                Vector3.one
            );
            wallBottomTilemap.SetTransformMatrix(tilePosition, matrix);
        }

        else if (WallTypesHelper.wallVerticalDouble.Contains(typeAsInt))
            {
            wallTopTilemap.SetTile((Vector3Int)position, wallTop);
            wallBottomTilemap.SetTile((Vector3Int)position, wallBottom);

            // offsets opcionales
            wallTopTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(0.225f, -0.375f, 0f), Quaternion.identity, Vector3.one));

            wallBottomTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(-0.225f, -0.15f, 0f), Quaternion.identity, Vector3.one));
        }

        else if (WallTypesHelper.wallHorizontalDouble.Contains(typeAsInt))
        {
            wallLeftTilemap.SetTile((Vector3Int)position, wallSideLeft);
            wallRightTilemap.SetTile((Vector3Int)position, wallSideRight);

            wallLeftTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(0.25f, -0.15f, 0f), Quaternion.identity, Vector3.one));

            wallRightTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(-0.25f, -0.375f, 0f), Quaternion.identity, Vector3.one));
        }

        else if (WallTypesHelper.wallFull.Contains(typeAsInt))
        {
            tile = wallFull;
        }

        if (tile != null && targetTilemap != null)
        {
            Vector3Int pos = (Vector3Int)position;
            targetTilemap.SetTile(pos, tile);
            targetTilemap.SetTransformMatrix(pos, transformMatrix);
        }
    }
    

internal void PaintSingleCornerWall(Vector2Int position, string binaryType)
{
    int typeAsInt = Convert.ToInt32(binaryType, 2);
    TileBase tile = null;
    Tilemap targetTilemap = null;
    Matrix4x4 matrix = Matrix4x4.identity;

        if (WallTypesHelper.wallInnerCornerDownLeft.Contains(typeAsInt))
    {
        tile = wallInnerCornerDownLeft;

            var tilePosition = (Vector3Int)position;

            // Colocar el tile
            wallBottomTilemap.SetTile(tilePosition, tile);

            // Aplicar un pequeño desplazamiento visual solo a estos tiles
            matrix = Matrix4x4.TRS(
                new Vector3(0f, -0.25f, 0f), // Offset X,Y,Z
                Quaternion.identity,
                Vector3.one
            );
            wallBottomTilemap.SetTransformMatrix(tilePosition, matrix);
        }
    else if (WallTypesHelper.wallFull.Contains(typeAsInt))
    {
        tile = wallFull;
    }

        if (tile != null)
            PaintSingleTile(wallBottomTilemap, tile, position);

        else if (WallTypesHelper.wallInnerCornerDownRight.Contains(typeAsInt))
        {
            tile = wallInnerCornerDownRight;

            var tilePosition = (Vector3Int)position;
            // Colocar el tile
            wallBottomTilemap.SetTile(tilePosition, tile);

            // Aplicar un pequeño desplazamiento visual solo a estos tiles
            matrix = Matrix4x4.TRS(
                new Vector3(0f, -0.25f, 0f), // Offset X,Y,Z
                Quaternion.identity,
                Vector3.one
            );
            wallBottomTilemap.SetTransformMatrix(tilePosition, matrix);
        }

        else if (WallTypesHelper.wallDiagonalCornerDownLeft.Contains(typeAsInt))
        {
            tile = wallDiagonalCornerDownLeft;
            var tilePosition = (Vector3Int)position;

            // Colocar el tile
            wallLeftTilemap.SetTile(tilePosition, tile);

            // Aplicar un pequeño desplazamiento visual solo a estos tiles
            matrix = Matrix4x4.TRS(
                new Vector3(0f, -0.25f, 0f), // Offset X,Y,Z
                Quaternion.identity,
                Vector3.one
            );
            wallLeftTilemap.SetTransformMatrix(tilePosition, matrix);
        }
        else if (WallTypesHelper.wallDiagonalCornerDownRight.Contains(typeAsInt))
        {
            tile = wallDiagonalCornerDownRight;
            var tilePosition = (Vector3Int)position;

            // Colocar el tile
            wallRightTilemap.SetTile(tilePosition, tile);

            // Aplicar un pequeño desplazamiento visual solo a estos tiles
            matrix = Matrix4x4.TRS(
                new Vector3(0f, -0.275f, 0f), // Offset X,Y,Z
                Quaternion.identity,
                Vector3.one
            );
            wallRightTilemap.SetTransformMatrix(tilePosition, matrix);

        }
        else if (WallTypesHelper.wallDiagonalCornerUpRight.Contains(typeAsInt))
        {
            tile = wallDiagonalCornerUpRight;
            var tilePosition = (Vector3Int)position;
            // Colocar el tile
            wallRightTilemap.SetTile(tilePosition, tile);

            // Aplicar un pequeño desplazamiento visual solo a estos tiles
            matrix = Matrix4x4.TRS(
                new Vector3(0f, -0.725f, 0f), // Offset X,Y,Z
                Quaternion.identity,
                Vector3.one
            );
            wallRightTilemap.SetTransformMatrix(tilePosition, matrix);
        }
        //else if (WallTypesHelper.wallDiagonalCornerUpLeft.Contains(typeAsInt))
        //{
        //    tile = wallDiagonalCornerUpLeft;

        //    var tilePosition = (Vector3Int)position;
        //    // Colocar el tile
        //    wallLeftTilemap.SetTile(tilePosition, tile);

        //    // Aplicar un pequeño desplazamiento visual solo a estos tiles
        //    matrix = Matrix4x4.TRS(
        //        new Vector3(0.75f, 0.30f, 0f), // Offset X,Y,Z
        //        Quaternion.identity,
        //        Vector3.one
        //    );
        //    wallLeftTilemap.SetTransformMatrix(tilePosition, matrix);
        //}

        else if (WallTypesHelper.wallDiagonalDoubleVerticalUp.Contains(typeAsInt))
        {
            wallLeftTilemap.SetTile((Vector3Int)position, wallDiagonalCornerDownLeft);
            wallRightTilemap.SetTile((Vector3Int)position, wallDiagonalCornerDownRight);

            wallLeftTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(0f, -0.25f, 0f), Quaternion.identity, Vector3.one));

            wallRightTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(0f, -0.275f, 0f), Quaternion.identity, Vector3.one));

        }

        else if (WallTypesHelper.wallDiagonalDoubleVerticalDown.Contains(typeAsInt))
        {

            wallLeftTilemap.SetTile((Vector3Int)position, wallDiagonalCornerUpLeft);
            wallRightTilemap.SetTile((Vector3Int)position, wallDiagonalCornerUpRight);

            wallLeftTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(0f, -0.25f, 0f), Quaternion.identity, Vector3.one));

            wallRightTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(0f, -0.25f, 0f), Quaternion.identity, Vector3.one));
        }

        else if (WallTypesHelper.wallDiagonalDoubleHorizontalLeft.Contains(typeAsInt))
        {
            wallBottomTilemap.SetTile((Vector3Int)position, wallInnerCornerDownLeft);
            wallRightTilemap.SetTile((Vector3Int)position, wallDiagonalCornerDownRight);

            wallBottomTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(0f, -0.25f, 0f), Quaternion.identity, Vector3.one));

            wallRightTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(0f, -0.275f, 0f), Quaternion.identity, Vector3.one));

        }

        else if (WallTypesHelper.wallDiagonalDoubleHorizontalRight.Contains(typeAsInt))
        {
            wallBottomTilemap.SetTile((Vector3Int)position, wallInnerCornerDownRight);
            wallLeftTilemap.SetTile((Vector3Int)position, wallDiagonalCornerDownLeft);

            wallBottomTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(0f, -0.25f, 0f), Quaternion.identity, Vector3.one));

            wallLeftTilemap.SetTransformMatrix((Vector3Int)position,
            Matrix4x4.TRS(new Vector3(0f, -0.25f, 0f), Quaternion.identity, Vector3.one));

        }

        else if (WallTypesHelper.wallFullEightDirections.Contains(typeAsInt))
        {
            tile = wallFull;
        }
        else if (WallTypesHelper.wallBottmEightDirections.Contains(typeAsInt))
        {
            tile = wallBottom;
        }

        if (tile != null && targetTilemap != null)
        {
            Vector3Int pos = (Vector3Int)position;
            targetTilemap.SetTile(pos, tile);
            targetTilemap.SetTransformMatrix(pos, matrix);
        }
    }

}
