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

    public ComputeShader roomNoiseShader;

    const int threadsX = 8;
    const int threadsY = 8;
    const int threadsZ = 8;

    public MeshData MakeMesh(ChunkData data, MeshSettings settings, int3 indexOffset, int3 meshSize)
    {
        ComputeBuffer weightsBuffer = new ComputeBuffer(meshSize.x * meshSize.y * meshSize.z, sizeof(float));
        ComputeBuffer trianglesBuffer = new ComputeBuffer(5 * meshSize.x * meshSize.y * meshSize.z, Triangle.SizeOf, ComputeBufferType.Append);
        if(settings.artStyle == ArtStyle.BLOCKY) trianglesBuffer = new ComputeBuffer(12 * meshSize.x * meshSize.y * meshSize.z, Triangle.SizeOf, ComputeBufferType.Append);
        ComputeBuffer triangleCountBuffer = new ComputeBuffer(1, sizeof(int), ComputeBufferType.Raw);

        meshingShader.SetBuffer(0,"triangles", trianglesBuffer);
        meshingShader.SetBuffer(0, "weights", weightsBuffer);
        int[] sizeChunk = new int[3];
        sizeChunk[0] = meshSize.x;
        sizeChunk[1] = meshSize.y;
        sizeChunk[2] = meshSize.z;
        meshingShader.SetInts("chunkSize", sizeChunk);
        meshingShader.SetFloat("isoLevel", settings.isoLevel);
        meshingShader.SetInt("style", (int)settings.artStyle);
        weightsBuffer.SetData(data.weights);
        trianglesBuffer.SetCounterValue(0);

        meshingShader.Dispatch(0, meshSize.x / threadsX, meshSize.y / threadsY, meshSize.z / threadsZ);
        int[] triCount = {0};
        ComputeBuffer.CopyCount(trianglesBuffer, triangleCountBuffer, 0);
        triangleCountBuffer.GetData(triCount);
        Triangle[] triangles = new Triangle[triCount[0]];
        
        trianglesBuffer.GetData(triangles);
        

        Vector3[] vertices = new Vector3[triangles.Length * 3];
        int[] indices = new int[triangles.Length * 3];
        Vector2[] uvs = new Vector2[vertices.Length];
        Vector3 offset = new Vector3(indexOffset.x * (meshSize.x-1), indexOffset.y * (meshSize.y-1), indexOffset.z *  (meshSize.z-1));

        if(settings.insideOut)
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

    public ChunkData GetCaveData(CaveSettings settings)
    {
        ComputeBuffer weightsBuffer = new ComputeBuffer(settings.chunkSize.x * settings.chunkSize.y * settings.chunkSize.z, sizeof(float));
        float[] weights = new float[settings.chunkSize.x * settings.chunkSize.y * settings.chunkSize.z];
        roomNoiseShader.SetBuffer(0, "weights", weightsBuffer);
        roomNoiseShader.SetInt("fractalType",(int)settings.fractalType);
        roomNoiseShader.SetInt("noiseType",(int)settings.noiseType);
        roomNoiseShader.SetInt("seed",settings.seed.GetHashCode());

        float[] chunkSize = new float[3];
        chunkSize[0] = settings.chunkSize.x;
        chunkSize[1] = settings.chunkSize.y;
        chunkSize[2] = settings.chunkSize.z;
        roomNoiseShader.SetFloats("chunkSize",chunkSize);


        roomNoiseShader.SetFloat("noiseScale",settings.noiseScale);
        roomNoiseShader.SetFloat("squash", settings.squash);
        roomNoiseShader.SetFloat("frequency", settings.frequency);
        roomNoiseShader.SetInt("octaves", settings.octaves);



        roomNoiseShader.Dispatch(0, settings.chunkSize.x / threadsX, settings.chunkSize.y / threadsY, settings.chunkSize.z / threadsZ);
        weightsBuffer.GetData(weights);
        weightsBuffer.Release();

        ChunkData data = new ChunkData();
        data.weights = weights;
        

        return data;
    }

    public ChunkData GetTerrainData(int3 index, WorldSettings settings)
    {
        ComputeBuffer weightsBuffer = new ComputeBuffer(settings.chunkSize.x * settings.chunkSize.y * settings.chunkSize.z, sizeof(float));
        float[] weights = new float[settings.chunkSize.x * settings.chunkSize.y * settings.chunkSize.z];
        terrainNoiseShader.SetBuffer(0, "weights", weightsBuffer);
        terrainNoiseShader.SetInt("fractalType",(int)settings.fractalType);
        terrainNoiseShader.SetInt("noiseType",(int)settings.noiseType);
        terrainNoiseShader.SetInt("seed",settings.seed.GetHashCode());

        float[] csize = new float[3];
        csize[0] = settings.chunkSize.x;
        csize[1] = settings.chunkSize.y;
        csize[2] = settings.chunkSize.z;
        terrainNoiseShader.SetFloats("chunkSize",csize);

        float[] noiseScale = new float[3];
        noiseScale[0] = settings.noiseScale.x;
        noiseScale[1] = settings.noiseScale.y;
        noiseScale[2] = settings.noiseScale.z;
        terrainNoiseShader.SetFloats("noiseScale",noiseScale);
        terrainNoiseShader.SetFloat("amplitude", settings.amplitude);
        terrainNoiseShader.SetFloat("frequency", settings.frequency);
        terrainNoiseShader.SetInt("octaves", settings.octaves);
        terrainNoiseShader.SetFloat("groundPercent", settings.groundPercent);
        terrainNoiseShader.SetFloat("maxHeight", settings.maxHeight);

        float[] chunkIndex = new float[3];
        chunkIndex[0] = index.x;
        chunkIndex[1] = index.y;
        chunkIndex[2] = index.z;
        terrainNoiseShader.SetFloats("chunkIndex", chunkIndex);

        terrainNoiseShader.Dispatch(0, settings.chunkSize.x / threadsX, settings.chunkSize.y / threadsY, settings.chunkSize.z / threadsZ);
        weightsBuffer.GetData(weights);
        weightsBuffer.Release();

        ChunkData data = new ChunkData();
        data.weights = weights;


        return data;
    }
}
