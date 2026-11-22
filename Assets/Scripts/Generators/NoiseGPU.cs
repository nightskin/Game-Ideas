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
    public ComputeShader noiseShader;
    public WorldGenerator generator;

    ComputeBuffer weightsBuffer;


    void CreateBuffers()
    {
        weightsBuffer = new ComputeBuffer(generator.chunkSize.x * generator.chunkSize.y * generator.chunkSize.z, sizeof(float));
    }

    void ReleaseBuffers()
    {
        weightsBuffer.Release();
    }

    public float[] GetNoise(Vector3Int index)
    {
        CreateBuffers();
        float[] weights = new float[generator.chunkSize.x * generator.chunkSize.y * generator.chunkSize.z];
        noiseShader.SetBuffer(0, "weights", weightsBuffer);
        noiseShader.SetInt("fractalType",(int)generator.fractalType);
        noiseShader.SetInt("noiseType",(int)generator.noiseType);
        noiseShader.SetInt("seed",generator.seed.GetHashCode());
        float[] csize = {generator.chunkSize.x, generator.chunkSize.y, generator.chunkSize.z};
        noiseShader.SetFloats("chunkSize",csize);
        noiseShader.SetFloat("noiseScale",generator.caveNoiseScale);
        noiseShader.SetFloat("amplitude", generator.amplitude);
        noiseShader.SetFloat("frequency", generator.frequency);
        noiseShader.SetInt("octaves", generator.octaves);
        noiseShader.SetFloat("ground", generator.groundLevel);
        noiseShader.SetFloat("maxHeight", generator.maxHeight);
        float[] chunkIndex = {index.x, index.y, index.z};
        noiseShader.SetFloats("chunkIndex", chunkIndex);
        noiseShader.Dispatch(0, generator.chunkSize.x / WorldChunk.numThreads, generator.chunkSize.y / WorldChunk.numThreads, generator.chunkSize.z / WorldChunk.numThreads);
        weightsBuffer.GetData(weights);
        ReleaseBuffers();
        return weights;
    }
}
