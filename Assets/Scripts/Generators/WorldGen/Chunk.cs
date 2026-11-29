using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshCollider))]
public class Chunk : MonoBehaviour
{
    public void Draw(Mesh mesh)
    {
        GetComponent<MeshFilter>().mesh = GetComponent<MeshCollider>().sharedMesh = mesh;
    }
}
