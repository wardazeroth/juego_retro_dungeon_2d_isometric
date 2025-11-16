using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerRoom : RoomGenerator
{
    public GameObject player;

    public List<ItemPlacementData> itemData;

    [SerializeField]
    private PrefabPlacer prefabPlacer;

    public override List<GameObject> ProcessRoom(
        Vector2Int roomCenter,
        HashSet<Vector2Int> roomFloor,
        HashSet<Vector2Int> roomFloorNoCorridors,
        Vector2Int playerTile)
    {
        ItemPlacementHelper itemPlacementHelper =
            new ItemPlacementHelper(roomFloor, roomFloorNoCorridors);

        List<GameObject> placedObjects =
            prefabPlacer.PlaceAllItems(itemData, itemPlacementHelper);

        // ===============================
        // 🔥 SPAWN SEGURO 100% DENTRO DE LA SALA (ISOMÉTRICO)
        // ===============================

        if (player == null)
        {
            Debug.LogError("❌ Prefab de jugador no asignado en PlayerRoom!");
            return placedObjects;
        }

        var grid = FindObjectOfType<Grid>();
        Tilemap floorTilemap = grid.GetComponentsInChildren<Tilemap>(true)
            .FirstOrDefault(t => t.name.ToLower().Contains("floor"));

        if (floorTilemap == null)
        {
            Debug.LogError("❌ No se encontró Tilemap llamado 'Floor'.");
            return placedObjects;
        }

        // SPAWN TILE — primero intentamos roomCenter
        Vector3Int spawnCell = (Vector3Int)roomCenter;

        // Si roomCenter no pertenece al piso → corregir automáticamente
        if (!floorTilemap.HasTile(spawnCell))
        {
            spawnCell = (Vector3Int)roomFloor.First(); // primer piso real de la sala
            Debug.Log("⚠ roomCenter no era piso, usando un tile real dentro de la sala.");
        }

        // 🔥 ISOMÉTRICO: esta es la conversión correcta
        Vector3 worldSpawn = floorTilemap.GetCellCenterWorld(spawnCell);

        // Instanciar jugador
        GameObject playerObject = prefabPlacer.CreateObject(player, worldSpawn);
        placedObjects.Add(playerObject);

        Debug.Log($"🎮 Jugador instanciado en {playerObject.transform.position} (tile {spawnCell})");

        return placedObjects;
    }



}

public abstract class PlacementData
{
    [Min(0)]
    public int minQuantity = 0;
    [Min(0)]
    [Tooltip("Max is inclusive")]
    public int maxQuantity = 0;
    public int Quantity
        => UnityEngine.Random.Range(minQuantity, maxQuantity + 1);

}

[Serializable]
public class ItemPlacementData : PlacementData
{
    public ItemData itemData;
}

[Serializable]
public class EnemyPlacementData : ItemPlacementData
{
    public GameObject enemyPrefab;
    public Vector2Int enemySize = Vector2Int.one;
}