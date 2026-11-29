using System.Collections.Generic;
using UnityEngine;
using Unity.Mathematics;

public struct Triangle 
{
    public Vector3 a;
    public Vector3 b;
    public Vector3 c;
    public static int SizeOf => sizeof(float) * 3 * 3;
}

public enum ArtStyle
{
    BLOCKY,
    CHUNKY,
    SMOOTH,
}


