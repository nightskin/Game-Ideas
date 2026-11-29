using System.Linq;
using UnityEngine;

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
    public ComputeShader noiseShader;
    public World world;

    public Mesh MakeMesh(float[] data, Vector3Int index ,bool insideOut = false)
    {
        ComputeBuffer weightsBuffer = new ComputeBuffer(Game.get.world.chunkSize.x * Game.get.world.chunkSize.y * Game.get.world.chunkSize.z, sizeof(float));
        ComputeBuffer trianglesBuffer = new ComputeBuffer(5 * Game.get.world.chunkSize.x * Game.get.world.chunkSize.y * Game.get.world.chunkSize.z, Triangle.SizeOf, ComputeBufferType.Append);
        if(Game.get.world.style == ArtStyle.BLOCKY) trianglesBuffer = new ComputeBuffer(12 * Game.get.world.chunkSize.x * Game.get.world.chunkSize.y * Game.get.world.chunkSize.z, Triangle.SizeOf, ComputeBufferType.Append);
        ComputeBuffer triangleCountBuffer = new ComputeBuffer(1, sizeof(int), ComputeBufferType.Raw);

        meshingShader.SetBuffer(0,"triangles", trianglesBuffer);
        meshingShader.SetBuffer(0, "weights", weightsBuffer);
        int[] chunkSize = {Game.get.world.chunkSize.x, Game.get.world.chunkSize.y, Game.get.world.chunkSize.z};
        meshingShader.SetInts("chunkSize", chunkSize);
        meshingShader.SetFloat("isoLevel", Game.get.world.isoLevel);
        meshingShader.SetInt("style", (int)Game.get.world.style);
        weightsBuffer.SetData(data);
        trianglesBuffer.SetCounterValue(0);

        meshingShader.Dispatch(0, Game.get.world.chunkSize.x / 8, Game.get.world.chunkSize.y / 8, Game.get.world.chunkSize.z / 8);
        int[] triCount = {0};
        ComputeBuffer.CopyCount(trianglesBuffer, triangleCountBuffer, 0);
        triangleCountBuffer.GetData(triCount);
        Triangle[] triangles = new Triangle[triCount[0]];
        
        trianglesBuffer.GetData(triangles);
        

        Vector3[] vertices = new Vector3[triangles.Length * 3];
        int[] indices = new int[triangles.Length * 3];
        Vector2[] uvs = new Vector2[vertices.Length];
        Vector3 offset = new Vector3(index.x * (Game.get.world.chunkSize.x-1), index.y * (Game.get.world.chunkSize.y-1), index.z *  (Game.get.world.chunkSize.z-1));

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

        Mesh mesh = new Mesh();
        //mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.triangles = indices;
        mesh.uv = uvs.ToArray();
        mesh.RecalculateNormals();
        

        trianglesBuffer.Release();
        triangleCountBuffer.Release();
        weightsBuffer.Release();

        return mesh;
    }

    public float[] GetData(Vector3Int index)
    {
        ComputeBuffer weightsBuffer = new ComputeBuffer(world.chunkSize.x * world.chunkSize.y * world.chunkSize.z, sizeof(float));
        float[] weights = new float[world.chunkSize.x * world.chunkSize.y * world.chunkSize.z];
        noiseShader.SetBuffer(0, "weights", weightsBuffer);
        noiseShader.SetInt("fractalType",(int)world.fractalType);
        noiseShader.SetInt("noiseType",(int)world.noiseType);
        noiseShader.SetInt("seed",world.seed.GetHashCode());
        float[] csize = {world.chunkSize.x, world.chunkSize.y, world.chunkSize.z};
        noiseShader.SetFloats("chunkSize",csize);
        noiseShader.SetFloat("noiseScale",world.noiseScale);
        noiseShader.SetFloat("amplitude", world.amplitude);
        noiseShader.SetFloat("frequency", world.frequency);
        noiseShader.SetInt("octaves", world.octaves);
        noiseShader.SetFloat("groundPercent", world.groundPercent);
        noiseShader.SetFloat("maxHeight", world.maxHeight);
        float[] chunkIndex = {index.x, index.y, index.z};
        noiseShader.SetFloats("chunkIndex", chunkIndex);
        noiseShader.Dispatch(0, world.chunkSize.x / 8, world.chunkSize.y / 8, world.chunkSize.z / 8);
        weightsBuffer.GetData(weights);
        weightsBuffer.Release();
        return weights;
    }
}
