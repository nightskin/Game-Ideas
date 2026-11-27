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
    public World world;

    ComputeBuffer weightsBuffer;


    void CreateBuffers()
    {
        weightsBuffer = new ComputeBuffer(world.chunkSize.x * world.chunkSize.y * world.chunkSize.z, sizeof(float));
    }

    void ReleaseBuffers()
    {
        weightsBuffer.Release();
    }

    public float[] GetNoise(Vector3Int index)
    {
        CreateBuffers();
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
        ReleaseBuffers();
        return weights;
    }
}
