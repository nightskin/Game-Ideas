using UnityEngine;
using Unity.Mathematics;
using UnityEngine.AI;

public enum ArtStyle
{
    BLOCKY,
    CHUNKY,
    SMOOTH,
}
public enum NoiseType
{
    NOISE_OPENSIMPLEX2,
    OPENSIMPLEX2S,
    CELLULAR,
    PERLIN ,
    VALUE_CUBIC,
    VALUE,
}
public enum FractalType
{
    NONE,
    FBM,
    RIDGED,
    PING_PONG,
    DOMAIN_WARP_PROGRESSIVE,
    DOMAIN_WARP_INDEPENDENT,
}
public class NoiseGPU : MonoBehaviour
{
    public ComputeShader meshingShader;
    public ComputeShader terrainNoiseShader;

    const int threadsX = 8;
    const int threadsY = 8;
    const int threadsZ = 8;

    public MeshData MakeMesh(ChunkData data, MeshSettings meshSettings, WorldSettings worldSettings)
    {
        int kernel = meshingShader.FindKernel("March");
        ComputeBuffer weightsBuffer = new ComputeBuffer(worldSettings.chunkSize.x * worldSettings.chunkSize.y * worldSettings.chunkSize.z, sizeof(float));
        ComputeBuffer trianglesBuffer = new ComputeBuffer(5 * worldSettings.chunkSize.x * worldSettings.chunkSize.y * worldSettings.chunkSize.z, Triangle.SizeOf, ComputeBufferType.Append);
        if(meshSettings.artStyle == ArtStyle.BLOCKY) trianglesBuffer = new ComputeBuffer(12 * worldSettings.chunkSize.x * worldSettings.chunkSize.y * worldSettings.chunkSize.z, Triangle.SizeOf, ComputeBufferType.Append);
        ComputeBuffer triangleCountBuffer = new ComputeBuffer(1, sizeof(int), ComputeBufferType.Raw);

        meshingShader.SetBuffer(kernel,"triangles", trianglesBuffer);
        meshingShader.SetBuffer(kernel, "weights", weightsBuffer);
        meshingShader.SetInts("chunkSize", worldSettings.chunkSize.x, worldSettings.chunkSize.y, worldSettings.chunkSize.z);
        meshingShader.SetFloat("isoLevel", meshSettings.isoLevel);
        meshingShader.SetInt("style", (int)meshSettings.artStyle);
        weightsBuffer.SetData(data.weights);
        trianglesBuffer.SetCounterValue(0);

        meshingShader.Dispatch(kernel, worldSettings.chunkSize.x / threadsX, worldSettings.chunkSize.y / threadsY, worldSettings.chunkSize.z / threadsZ);
        int[] triCount = {0};
        ComputeBuffer.CopyCount(trianglesBuffer, triangleCountBuffer, 0);
        triangleCountBuffer.GetData(triCount);
        Triangle[] triangles = new Triangle[triCount[0]];
        
        trianglesBuffer.GetData(triangles);
        

        Vector3[] vertices = new Vector3[triangles.Length * 3];
        int[] indices = new int[triangles.Length * 3];
        Vector2[] uvs = new Vector2[vertices.Length];
        Vector3 offset = Vector3.zero;

        if(meshSettings.insideOut)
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
                var uv = VoxelHelper.GetUVs(triangles[i].a, triangles[i].b, triangles[i].c);
                uvs[startIndex] = uv[0];
                uvs[startIndex + 1] = uv[1];
                uvs[startIndex + 2] = uv[2]; 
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
                var uv = VoxelHelper.GetUVs(triangles[i].c, triangles[i].b, triangles[i].a);
                uvs[startIndex] = uv[0];
                uvs[startIndex + 1] = uv[1];
                uvs[startIndex + 2] = uv[2]; 
            }
        }

        MeshData mesh = new MeshData();
        mesh.vertices = vertices;
        mesh.triangles = indices;
        mesh.uvs = uvs;
        

        trianglesBuffer.Release();
        triangleCountBuffer.Release();
        weightsBuffer.Release();

        return mesh;
    }

    public void EditWeights(Vector3 point, WorldSettings worldSettings, float radius = 2, bool add = false)
    {
        
    }

    public ChunkData GetTerrainData(int3 index, WorldSettings worldSettings)
    {
        ComputeBuffer weightsBuffer = new ComputeBuffer(worldSettings.chunkSize.x * worldSettings.chunkSize.y * worldSettings.chunkSize.z, sizeof(float));
        float[] weights = new float[worldSettings.chunkSize.x * worldSettings.chunkSize.y * worldSettings.chunkSize.z];
        terrainNoiseShader.SetBuffer(0, "weights", weightsBuffer);
        terrainNoiseShader.SetInt("fractalType",(int)worldSettings.fractalType);
        terrainNoiseShader.SetInt("noiseType",(int)worldSettings.noiseType);
        terrainNoiseShader.SetInt("seed",worldSettings.seed.GetHashCode());

        
        terrainNoiseShader.SetFloats("chunkSize",(float)worldSettings.chunkSize.x, (float)worldSettings.chunkSize.y, (float)worldSettings.chunkSize.z);
        terrainNoiseShader.SetFloats("noiseScale",worldSettings.noiseScale.x, worldSettings.noiseScale.y, worldSettings.noiseScale.z);

        terrainNoiseShader.SetFloat("amplitude", worldSettings.amplitude);
        terrainNoiseShader.SetFloat("frequency", worldSettings.frequency);
        terrainNoiseShader.SetInt("octaves", worldSettings.octaves);
        terrainNoiseShader.SetFloat("groundPercent", worldSettings.groundPercent);
        terrainNoiseShader.SetFloat("maxHeight", worldSettings.maxHeight);

        terrainNoiseShader.SetFloats("chunkIndex", (float)index.x, (float)index.y, (float)index.z);

        terrainNoiseShader.Dispatch(0, worldSettings.chunkSize.x / threadsX, worldSettings.chunkSize.y / threadsY, worldSettings.chunkSize.z / threadsZ);
        weightsBuffer.GetData(weights);
        weightsBuffer.Release();

        ChunkData data = new ChunkData();
        data.weights = weights;


        return data;
    }
}
