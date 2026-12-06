using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshCollider))]
public class Room : MonoBehaviour
{
    ChunkData chunkData;

    [SerializeField] public CaveSettings caveSettings;
    [SerializeField] public MeshSettings meshSettings;
    
    public void Generate()
    {
        caveSettings.seed = System.DateTime.Now.ToString();
        Game.noise = GameObject.Find("GameManager").GetComponent<NoiseGPU>();

        chunkData = Game.noise.GetCaveData(caveSettings);
        MeshData meshData = Game.noise.MakeMesh(chunkData, meshSettings, int3.zero, caveSettings.chunkSize);

        Mesh mesh = new Mesh();
        mesh.vertices = meshData.vertices;
        mesh.triangles = meshData.triangles;
        mesh.uv = meshData.uvs;
        mesh.RecalculateNormals();
        
        GetComponent<MeshFilter>().mesh = GetComponent<MeshCollider>().sharedMesh = mesh;
    }
}
