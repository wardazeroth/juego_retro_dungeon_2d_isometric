using System.Collections.Generic;
using System.Linq;
using Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;

public class RoomContentGenerator : MonoBehaviour
{
    [SerializeField] private RoomGenerator playerRoom;
    [SerializeField] private CinemachineVirtualCamera cinemachineCamera;

    [SerializeField] private Tilemap floorTilemap;

    public Transform itemParent;

    private List<GameObject> spawnedObjects = new List<GameObject>();
    public UnityEvent RegenerateDungeon;

    //private void Awake()
    //{
    //    // Suscribirse al evento lo antes posible, en Awake
    //    var dungeonGenerator = FindObjectOfType<CorridorFirstDungeonGenerator>();
    //    if (dungeonGenerator != null)
    //    {
    //        dungeonGenerator.OnDungeonFloorReady.AddListener(GenerateRoomContent);
    //        Debug.Log("🧩 RoomContentGenerator suscrito al evento OnDungeonFloorReady.");
    //    }
    //    else
    //    {
    //        Debug.LogError("❌ No se encontró CorridorFirstDungeonGenerator en la escena.");
    //    }
    //}

    //private void Start()
    //{
    //    ////⚡ Opcional: forzar la generación después de suscribirse
    //    var dungeon = FindObjectOfType<CorridorFirstDungeonGenerator>();
    //    dungeon?.RegenerateDungeonManually();
    //}

    private void OnDisable()
    {
        var dungeonGenerator = FindObjectOfType<CorridorFirstDungeonGenerator>();
        if (dungeonGenerator != null)
            dungeonGenerator.OnDungeonFloorReady.RemoveListener(GenerateRoomContent);
    }

    private void Update()
    {
        // Regenerar dungeon al presionar Space
        if (Input.GetKeyDown(KeyCode.Space))
        {
            foreach (var item in spawnedObjects)
                Destroy(item);

            RegenerateDungeon?.Invoke();
        }
    }

    private void GenerateRoomContent(DungeonData dungeonData)

    {
        Vector2Int playerSpawnTile = GetSafePlayerSpawnTile(dungeonData);
        // ---------- DEBUG MEJORADO (usa Tilemap de "Floor" y muestra parámetros) ----------
        var grid = FindObjectOfType<Grid>();

        // Buscar explícitamente Tilemap de Floor por nombre (asegúrate que el Tilemap se llama exactamente "Floor")
        var allTilemaps = FindObjectsOfType<UnityEngine.Tilemaps.Tilemap>();
        UnityEngine.Tilemaps.Tilemap floorTilemap = allTilemaps.FirstOrDefault(t => t.gameObject.name.ToLower().Contains("floor"));

        if (floorTilemap == null)
        {
            Debug.LogError("❌ No se encontró Tilemap 'Floor' en la escena. Nombres disponibles: " + string.Join(", ", allTilemaps.Select(t => t.gameObject.name)));
        }
        else
        {
            // info del grid/tilemap
            Debug.Log($"[INFO] Grid.cellSize = {grid.cellSize}, transform.lossyScale = {grid.transform.lossyScale}, cellLayout = {grid.cellLayout}");
            Debug.Log($"[INFO] Floor Tilemap LocalOrigin (cellBounds.min) = {floorTilemap.cellBounds.min}, Floor cellAnchor? (use GetCellCenterWorld)");

            // convertir usando EL Tilemap (método robusto)
            Vector3Int playerCell = (Vector3Int)playerSpawnTile;
            Vector3 worldFromPlayerTile = floorTilemap.GetCellCenterWorld(playerCell);

            // elegir una sala de ejemplo (la aleatoria que usas más abajo)
            int dbgRandomRoomIndex = Random.Range(0, dungeonData.roomsDictionary.Count);
            Vector2Int dbgRoomKey = dungeonData.roomsDictionary.Keys.ElementAt(dbgRandomRoomIndex);
            Vector3Int roomCell = (Vector3Int)dbgRoomKey;
            Vector3 worldFromRoomKey = floorTilemap.GetCellCenterWorld(roomCell);

            Debug.Log($"[DEBUG] playerSpawnTile (tile) = {playerSpawnTile} -> floorTilemap.GetCellCenterWorld = {worldFromPlayerTile}");
            Debug.Log($"[DEBUG] dbgRoomKey (tile) = {dbgRoomKey} -> floorTilemap.GetCellCenterWorld = {worldFromRoomKey}");

            // probar HasTile sobre la misma tilemap
            Debug.Log($"[DEBUG Tilemap] Floor.HasTile(playerCell={playerCell})={floorTilemap.HasTile(playerCell)}, Floor.HasTile(roomCell={roomCell})={floorTilemap.HasTile(roomCell)}");

            // dibujar gizmos visibles
            Debug.DrawRay(worldFromPlayerTile, Vector3.up * 0.5f, Color.green, 10f);
            Debug.DrawRay(worldFromRoomKey, Vector3.up * 0.5f, Color.blue, 10f);
        }
        // ---------- FIN DEBUG MEJORADO ----------


        Debug.Log($"[SpawnTile] elegido: {playerSpawnTile}");


        Debug.Log("🟢 RoomContentGenerator.GenerateRoomContent() llamado.");

        foreach (GameObject item in spawnedObjects)
            DestroyImmediate(item);
        spawnedObjects.Clear();

        SelectPlayerSpawnPoint(dungeonData, playerSpawnTile);

        // Organizar jerarquía
        foreach (GameObject item in spawnedObjects)
            if (item != null)
                item.transform.SetParent(itemParent, false);
    }

    private Vector2Int GetSafePlayerSpawnTile(DungeonData data)
    {
        // Tomar la primera habitación real del diccionario
        var firstRoom = data.roomsDictionary.Values.First();

        // Calcular el centro promedio de la sala
        Vector2Int center = Vector2Int.zero;
        foreach (var pos in firstRoom)
            center += pos;
        center /= firstRoom.Count;

        return center;
    }


    private void SelectPlayerSpawnPoint(DungeonData dungeonData, Vector2Int playerSpawnTile)
    {
        // Seleccionar una sala aleatoria
        int randomRoomIndex = Random.Range(0, dungeonData.roomsDictionary.Count);
        Vector2Int roomKey = dungeonData.roomsDictionary.Keys.ElementAt(randomRoomIndex);

        HashSet<Vector2Int> roomFloor = dungeonData.roomsDictionary[roomKey];
        HashSet<Vector2Int> roomFloorNoCorridors = dungeonData.GetRoomFloorWithoutCorridors(roomKey);

        // -------------------------------
        // 🔥 SPAWN SEGURO DENTRO DE LA SALA
        // -------------------------------
        Vector2Int spawnTile = GetRoomCenter(roomFloor);

        // Si el centro no es piso (muy raro), usar un tile válido al azar
        if (!roomFloor.Contains(spawnTile))
        {
            spawnTile = roomFloor.First();
            Debug.Log("⚠ spawnTile centro no era piso, se usó tile válido de la sala.");
        }

        // Instanciar contenido de la sala y jugador
        List<GameObject> placedPrefabs = playerRoom.ProcessRoom(
            spawnTile,
            roomFloor,
            roomFloorNoCorridors,
            spawnTile
        );

        GameObject playerObj = placedPrefabs.Last();

        // -------------------------------
        // 🟢 POSICIÓN ISOMÉTRICA CORRECTA
        // -------------------------------
        if (floorTilemap == null)
        {
            floorTilemap = FindObjectsOfType<Tilemap>()
                .FirstOrDefault(t => t.name.ToLower().Contains("floor"));

            if (floorTilemap == null)
            {
                Debug.LogError("❌ No se encontró Tilemap con 'Floor' en el nombre.");
                return;
            }
        }

        Vector3 worldSpawnPos = floorTilemap.CellToWorld((Vector3Int)spawnTile);
        // (Opcional: si el pivote del player es el centro y queda hundido/alto, ajusta en Y)
        worldSpawnPos.y += 0.1f; // puedes borrar si no es necesario

        playerObj.transform.position = worldSpawnPos;

        // Cámara sigue al jugador
        FocusCameraOnThePlayer(playerObj.transform);

        // Parentear solo los items
        foreach (GameObject obj in placedPrefabs)
            if (obj != playerObj)
                obj.transform.SetParent(itemParent, false);

        spawnedObjects.AddRange(placedPrefabs);
    }


    private void FocusCameraOnThePlayer(Transform playerTransform)
    {
        if (cinemachineCamera != null)
        {
            cinemachineCamera.LookAt = playerTransform;
            cinemachineCamera.Follow = playerTransform;
        }
    }

    private Vector2Int GetRoomCenter(HashSet<Vector2Int> roomTiles)
    {
        Vector2Int center = Vector2Int.zero;
        foreach (var pos in roomTiles)
            center += pos;
        return center / roomTiles.Count;
    }

}
