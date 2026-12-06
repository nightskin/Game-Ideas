using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshCollider))]
public class Chunk : MonoBehaviour
{
    public MeshSettings meshSettings;
    public int2 index;
    public void Draw(ChunkData data)
    {

        MeshData meshData = Game.noise.MakeMesh(data,meshSettings,new int3(index.x, 0, index.y),Game.world.worldSettings.chunkSize);

        Mesh mesh = new Mesh();
        mesh.vertices = meshData.vertices;
        mesh.triangles = meshData.triangles;
        mesh.uv = meshData.uvs;
        mesh.RecalculateNormals();
        GetComponent<MeshFilter>().mesh = GetComponent<MeshCollider>().sharedMesh = mesh;
    }
}
