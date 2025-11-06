using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class TileDebugDrawer : MonoBehaviour
{
    public Tilemap tilemap; // ← referencia al tilemap del dungeon
    public List<Vector2Int> positions = new List<Vector2Int>();
    public Color color = Color.magenta;
    public float size = 0.2f;

    private void OnDrawGizmos()
    {
        if (positions == null || positions.Count == 0)
            return;

        Gizmos.color = color;
        foreach (var pos in positions)
        {
            // Si hay tilemap asignado, convertir coordenadas locales a mundo
            Vector3 worldPos = tilemap != null
                ? tilemap.CellToWorld((Vector3Int)pos) + new Vector3(0.5f, 0.5f, 0)
                : new Vector3(pos.x + 0.5f, pos.y + 0.5f, 0);

            Gizmos.DrawSphere(worldPos, size);
        }
    }
}

