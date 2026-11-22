void GetLight_float(float3 WorldPos, out float3 Direction, out float3 color, out float Attenuation)
{
    #if defined(SHADERGRAPH_PREVIEW)
    Direction = half3(0.5,0.5,0);
    color = 1;
    Attenuation = 1;
    #else

    float4 sCoord = TransformWorldToShadowCoord(WorldPos);

    Light mainLight = GetMainLight(sCoord);
    Direction = mainLight.direction;
    color = mainLight.color;
    Attenuation = mainLight.shadowAttenuation;
    #endif
}