using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class DungeonTile : MonoBehaviour
{
    [SerializeField] Dictionary<int2, GameObject> connections;
}
