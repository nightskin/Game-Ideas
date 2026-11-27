using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Unity.Mathematics;
using Unity.Jobs;
using UnityEngine.Jobs;
using Unity.Burst;
using UnityEngine.InputSystem;

[BurstCompile]
public class World : MonoBehaviour
{
    public ComputeShader meshingShader;

    [Header("General Settings")]
    public ArtStyle style = ArtStyle.CHUNKY;
    [SerializeField] GameObject chunkPrefab;
    public Transform player;
    public string seed = string.Empty;
    [HideInInspector] public int3 chunkSize = new int3(32,32,32);
    public float isoLevel = 0.5f;


    public int drawDistanceInChunks = 5;
    int3 prevPlayerIndex = int3.zero;
    int3 currentPlayerIndex = int3.zero;

    Dictionary<int3,ChunkData> chunkData = new Dictionary<int3,ChunkData>();
    Dictionary<int3,ChunkMesh> chunkMeshes = new Dictionary<int3,ChunkMesh>();
    Dictionary<int3,Chunk> renderChunks = new Dictionary<int3, Chunk>();
    
    [Space]
    [Header("TERRAIN SETTINGS")]
    public NoiseType noiseType;
    public FractalType fractalType;
    [Range(0,1)] public float groundPercent = 0;
    public float maxHeight = 100;
    public int octaves = 5;
    public float frequency = 0.01f;
    public float amplitude = 50;
    public float noiseScale = 1;

    void Start()
    {
        if (seed == string.Empty)
        {
            seed = DateTime.Now.ToString();
        }

        //Create Initial Chunks
        List<int3> chunksToBeMade = GetChunksAroundPlayer();

        foreach(int3 worldIndex in chunksToBeMade)
        {
            var newChunk = Instantiate(chunkPrefab,Vector3.zero, Quaternion.identity, transform).GetComponent<Chunk>();
            
            if(!chunkData.ContainsKey(worldIndex)) chunkData.Add(worldIndex, new ChunkData(worldIndex));
            if(!chunkMeshes.ContainsKey(worldIndex)) chunkMeshes.Add(worldIndex, new ChunkMesh(chunkData[worldIndex], meshingShader));
            
            newChunk.name = worldIndex.ToString();
            newChunk.Draw(chunkMeshes[worldIndex]);

            renderChunks.Add(worldIndex,newChunk);
        }


        //Place Player
        if(!player) player = GameObject.Find("Player").transform;
        Ray ray = new Ray(new Vector3(0,maxHeight,0), Vector3.down);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            player.position = hit.point;
        }
    }

    void FixedUpdate()
    {
        prevPlayerIndex = currentPlayerIndex;
        currentPlayerIndex = GetPlayerIndex();
        
        if(currentPlayerIndex.x != prevPlayerIndex.x || currentPlayerIndex.y != prevPlayerIndex.y || currentPlayerIndex.z != prevPlayerIndex.z)
        {
            MoveWorld();
        }
    }

    int3 GetPlayerIndex()
    {
        return new int3(Mathf.RoundToInt(player.transform.position.x/chunkSize.x), Mathf.RoundToInt(player.transform.position.y/chunkSize.y), Mathf.RoundToInt(player.transform.position.z/chunkSize.z));
    }
    
    List<int3> GetChunksAroundPlayer()
    {
        List<int3> indices = new List<int3>();
        
        for(int x = -drawDistanceInChunks; x <= drawDistanceInChunks; x++)
        {
            for(int y = -1; y <= 1; y++)
            {
                for(int z = -drawDistanceInChunks; z <= drawDistanceInChunks; z++)
                {
                    indices.Add(currentPlayerIndex + new int3(x,y,z));
                }
            }
        }

        return indices.Where(pos => chunkMeshes.ContainsKey(pos) == false).OrderBy(pos => math.distance(pos,currentPlayerIndex)).ToList();
    }

    void MoveWorld()
    {
        foreach(int3 index in renderChunks.Keys)
        {
            int3 newPosition = index + currentPlayerIndex;
            if(!chunkData.ContainsKey(newPosition)) chunkData.Add(newPosition, new ChunkData(newPosition));
            if(!chunkMeshes.ContainsKey(newPosition)) chunkMeshes.Add(newPosition, new ChunkMesh(chunkData[newPosition], meshingShader));
            renderChunks[index].name = newPosition.ToString();
            renderChunks[index].Draw(chunkMeshes[newPosition]);
        }
    }
    

}