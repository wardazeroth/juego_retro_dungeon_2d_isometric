using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemData : ScriptableObject
{
    public Sprite sprite;
    public Vector2Int size = new Vector2Int();
    public PlacementType placementType;
    public bool addOffset;
    public int health = 1;
    public bool nonDestructible;
}
