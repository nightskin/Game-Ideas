using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshCollider))]
public class Chunk : MonoBehaviour
{
    public void Draw(ChunkMesh chunkMesh)
    {
        GetComponent<MeshFilter>().mesh = GetComponent<MeshCollider>().sharedMesh = chunkMesh.mesh;
    }
}
