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

public class ChunkData
{
    public float[] valueGrid;
    public int3 index;

    public ChunkData(int3 index)
    {
        this.index = index;
        valueGrid = Game.get.noise.GetNoise(this.index);
    }
}

public class ChunkMesh
{
    ComputeBuffer weightsBuffer;
    ComputeBuffer trianglesBuffer;
    ComputeBuffer triangleCountBuffer;

    public Mesh mesh;

    void CreateBuffers()
    {
        weightsBuffer = new ComputeBuffer(Game.get.world.chunkSize.x * Game.get.world.chunkSize.y * Game.get.world.chunkSize.z, sizeof(float));
        trianglesBuffer = new ComputeBuffer(5 * Game.get.world.chunkSize.x * Game.get.world.chunkSize.y * Game.get.world.chunkSize.z, Triangle.SizeOf, ComputeBufferType.Append);
        if(Game.get.world.style == ArtStyle.BLOCKY) trianglesBuffer = new ComputeBuffer(12 * Game.get.world.chunkSize.x * Game.get.world.chunkSize.y * Game.get.world.chunkSize.z, Triangle.SizeOf, ComputeBufferType.Append);
        triangleCountBuffer = new ComputeBuffer(1, sizeof(int), ComputeBufferType.Raw);
        weightsBuffer = new ComputeBuffer(Game.get.world.chunkSize.x * Game.get.world.chunkSize.y * Game.get.world.chunkSize.z, sizeof(float));
    }
    void ReleaseBuffers()
    {
        trianglesBuffer.Release();
        triangleCountBuffer.Release();
        weightsBuffer.Release();
    }
    int ReadTriangleCount()
    {
        int[] triCount = {0};
        ComputeBuffer.CopyCount(trianglesBuffer, triangleCountBuffer, 0);
        triangleCountBuffer.GetData(triCount);
        return triCount[0];
    }
    Mesh CreateMeshFromTriangles(Triangle[] triangles, ChunkData data,bool insideOut = false)
    {
        Vector3[] vertices = new Vector3[triangles.Length * 3];
        int[] indices = new int[triangles.Length * 3];
        List<Vector2> uvs = new List<Vector2>();
        Vector3 offset = new Vector3(data.index.x * (Game.get.world.chunkSize.x-1), data.index.y * (Game.get.world.chunkSize.y-1), data.index.z *  (Game.get.world.chunkSize.z-1));

        if(insideOut)
        {
            for (int i = 0; i < triangles.Length; i++) 
            {
                int startIndex = i * 3; 
                vertices[startIndex] = triangles[i].a + offset;
                vertices[startIndex + 1] = triangles[i].b + offset;
                vertices[startIndex + 2] = triangles[i].c + offset; 
                indices[startIndex] = startIndex;
                indices[startIndex + 1] = startIndex + 1;
                indices[startIndex + 2] = startIndex + 2;
                uvs.AddRange(VoxelHelper.GetUVs(triangles[i].a, triangles[i].b, triangles[i].c));
            }
        }
        else
        {
            for (int i = 0; i < triangles.Length; i++) 
            {
                int startIndex = i * 3; 
                vertices[startIndex] = triangles[i].c + offset;
                vertices[startIndex + 1] = triangles[i].b + offset;
                vertices[startIndex + 2] = triangles[i].a + offset; 
                indices[startIndex] = startIndex;
                indices[startIndex + 1] = startIndex + 1;
                indices[startIndex + 2] = startIndex + 2;
                uvs.AddRange(VoxelHelper.GetUVs(triangles[i].c, triangles[i].b, triangles[i].a));
            }
        }

        Mesh mesh = new Mesh();
        //mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.triangles = indices;
        mesh.uv = uvs.ToArray();
        mesh.RecalculateNormals();
        return mesh;
    }
    Mesh ConstructMesh(ChunkData data, ComputeShader meshingShader)
    {
        meshingShader.SetBuffer(0,"triangles", trianglesBuffer);
        meshingShader.SetBuffer(0, "weights", weightsBuffer);
        int[] chunkSize = {Game.get.world.chunkSize.x, Game.get.world.chunkSize.y, Game.get.world.chunkSize.z};
        meshingShader.SetInts("chunkSize", chunkSize);
        meshingShader.SetFloat("isoLevel", Game.get.world.isoLevel);
        meshingShader.SetInt("style", (int)Game.get.world.style);
        weightsBuffer.SetData(data.valueGrid);
        trianglesBuffer.SetCounterValue(0);

        meshingShader.Dispatch(0, Game.get.world.chunkSize.x / 8, Game.get.world.chunkSize.y / 8, Game.get.world.chunkSize.z / 8);
        Triangle[] triangles = new Triangle[ReadTriangleCount()];
        
        trianglesBuffer.GetData(triangles);
        return CreateMeshFromTriangles(triangles,data);

    }
    public ChunkMesh(ChunkData data, ComputeShader meshingShader)
    {
        CreateBuffers();
        mesh = ConstructMesh(data, meshingShader);
        ReleaseBuffers();
    }
}