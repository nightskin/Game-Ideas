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


[System.Serializable]
public class WorldSettings
{

    public string seed = string.Empty;
    public NoiseType noiseType = NoiseType.NOISE_OPENSIMPLEX2;
    public FractalType fractalType = FractalType.FBM;
    public int3 chunkSize = new int3(16,256,16);
    [Range(0,1)] public float groundPercent = 0.5f;
    public float maxHeight = 256;
    public int octaves = 5;
    public float frequency = 0.01f;
    public float amplitude = 50;
    public float3 noiseScale = 1;
}

[System.Serializable]
public class MeshSettings
{
    public float isoLevel = 0.5f;
    public ArtStyle artStyle;
    public bool insideOut = false;
}


public struct MeshData
{
    public MeshData(Vector3[] verts, int[] indices, Vector2[] uv)
    {
        vertices = verts;
        triangles = indices;
        uvs = uv;
    }
    public Vector3[] vertices;
    public int[] triangles;
    public Vector2[] uvs; 
}


public struct ChunkData
{
    public float[] weights;

    public  ChunkData(int length)
    {
        weights = new float[length];
    }

}
