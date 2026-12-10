using Unity.Mathematics;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshCollider))]
public class Chunk : MonoBehaviour
{
    [HideInInspector] public World world;
    [HideInInspector] public Vector2Int worldIndex;

    public void RemoveBlock(RaycastHit hit)
    {
        Vector3 pos = transform.InverseTransformPoint(hit.point - (hit.normal * 0.01f));
        int xi = Mathf.FloorToInt(pos.x);
        int yi = Mathf.FloorToInt(pos.y);
        int zi = Mathf.FloorToInt(pos.z);

        if(world.meshSettings.artStyle == ArtStyle.CHUNKY || world.meshSettings.artStyle == ArtStyle.SMOOTH)
        {
            xi = Mathf.RoundToInt(pos.x);
            yi = Mathf.RoundToInt(pos.y);
            zi = Mathf.RoundToInt(pos.z);
        }

        if(xi == 0)
        {
            Vector2Int nWorldIndex = worldIndex + new Vector2Int(-1,0);
            Vector3Int nVoxelIndex = new Vector3Int(world.settings.chunkSize.x-1, yi,zi);

            world.renderChunks[nWorldIndex].LowerValue(nVoxelIndex);
            world.renderChunks[nWorldIndex].Draw(world.chunkData[nWorldIndex]);    
        }
        else if(xi == world.settings.chunkSize.x - 1)
        {
            Vector2Int nWorldIndex = worldIndex + new Vector2Int(1,0);
            Vector3Int nVoxelIndex = new Vector3Int(0, yi,zi);

            world.renderChunks[nWorldIndex].LowerValue(nVoxelIndex);
            world.renderChunks[nWorldIndex].Draw(world.chunkData[nWorldIndex]);          
        }


        if(zi == 0)
        {
            Vector2Int nWorldIndex = worldIndex + new Vector2Int(0,-1);
            Vector3Int nVoxelIndex = new Vector3Int(xi, yi,world.settings.chunkSize.z-1);

            world.renderChunks[nWorldIndex].LowerValue(nVoxelIndex);
            world.renderChunks[nWorldIndex].Draw(world.chunkData[nWorldIndex]);    
        }
        else if(zi == world.settings.chunkSize.z - 1)
        {
            Vector2Int nWorldIndex = worldIndex + new Vector2Int(0,1);
            Vector3Int nVoxelIndex = new Vector3Int(xi, yi,0);

            world.renderChunks[nWorldIndex].LowerValue(nVoxelIndex);
            world.renderChunks[nWorldIndex].Draw(world.chunkData[nWorldIndex]);          
        }
        
        

        LowerValue(new Vector3Int(xi,yi,zi));
        Draw(world.chunkData[worldIndex]);
    }



    public void LowerValue(Vector3Int voxelIndex)
    {
        int i = VoxelHelper.IndexFromCoordinate(voxelIndex,world.settings.chunkSize);



        if(world.meshSettings.artStyle == ArtStyle.BLOCKY || world.meshSettings.artStyle == ArtStyle.CHUNKY)
        {
            world.chunkData[worldIndex].weights[i] = -1;
        }
        else
        {
            world.chunkData[worldIndex].weights[i] -= 5 * Time.deltaTime;
        }
    }
    
    public void Draw(ChunkData data)
    {
        MeshData meshData = Game.noise.MakeMesh(data,world.meshSettings, world.settings);

        Mesh mesh = new Mesh();
        mesh.vertices = meshData.vertices;
        mesh.triangles = meshData.triangles;
        mesh.uv = meshData.uvs;
        mesh.RecalculateNormals();
        GetComponent<MeshFilter>().mesh = GetComponent<MeshCollider>().sharedMesh = mesh;
    }
}
