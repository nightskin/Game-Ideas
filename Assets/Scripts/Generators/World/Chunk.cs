using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshCollider))]
public class Chunk : MonoBehaviour
{
    [HideInInspector] public World world;
    [HideInInspector] public int3 worldIndex;


    public void LowerValue(Vector3Int voxelIndex, float radius)
    {
        int i = VoxelHelper.IndexFromCoordinate(voxelIndex,world.worldSettings.chunkSize);
        
        for(int x = -1; x <=  1; x++)
        {
            for(int z = -1; z <= 1; z++)
            {
                world.chunkData[worldIndex + new int3(x,0,z)].weights[i] -= 5 * Time.deltaTime;
            }
        }
        


    }
    
    public void Draw(ChunkData data)
    {
        MeshData meshData = Game.noise.MakeTerrainMesh(data,world.meshSettings, world.worldSettings);

        Mesh mesh = new Mesh();
        mesh.vertices = meshData.vertices;
        mesh.triangles = meshData.triangles;
        mesh.uv = meshData.uvs;
        mesh.RecalculateNormals();
        GetComponent<MeshFilter>().mesh = GetComponent<MeshCollider>().sharedMesh = mesh;
    }
}
