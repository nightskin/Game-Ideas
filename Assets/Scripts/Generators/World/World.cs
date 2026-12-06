using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Unity.Mathematics;


public class World : MonoBehaviour
{
    [Header("GENERAL")]
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] Transform player;
    [SerializeField] int drawDistanceInChunks = 5;


    int2 prevPlayerIndex = int2.zero;
    int2 currentPlayerIndex = int2.zero;

    Dictionary<int2,ChunkData> chunkData = new Dictionary<int2, ChunkData>();
    Dictionary<int2,Chunk> renderChunks = new Dictionary<int2, Chunk>();
    
    [Space]
    [Header("SETTINGS")]
    [SerializeField] public WorldSettings worldSettings;
    [SerializeField] public  MeshSettings meshSettings;

    void Start()
    {
        if (worldSettings.seed == string.Empty)
        {
            worldSettings.seed = DateTime.Now.ToString();
        }

        int initAmount = (drawDistanceInChunks * 2 + 1) * (drawDistanceInChunks * 2 + 1) * (drawDistanceInChunks * 2 + 1);
        

        //Create Initial Chunks
        List<int2> chunksToBeMade = GetChunksAroundPlayer();

        foreach(int2 index in chunksToBeMade)
        {
            var newChunk = Instantiate(chunkPrefab,Vector3.zero, Quaternion.identity, transform).GetComponent<Chunk>();
            newChunk.name = index.ToString();
            newChunk.index = index;
            newChunk.meshSettings = meshSettings;
            renderChunks.Add(index,newChunk);
            if(!chunkData.ContainsKey(index)) chunkData.Add(index, Game.noise.GetTerrainData(new int3(index.x, 0, index.y),worldSettings));
            newChunk.Draw(chunkData[index]);
        }

        //Place Player
        if(!player) player = GameObject.Find("Player").transform;
        Ray ray = new Ray(new Vector3(0,worldSettings.maxHeight,0), Vector3.down);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            player.position = hit.point;
        }
    }

    void FixedUpdate()
    {
        prevPlayerIndex = currentPlayerIndex;
        currentPlayerIndex = GetPlayerIndex();
        
        if(currentPlayerIndex.x != prevPlayerIndex.x || currentPlayerIndex.y != prevPlayerIndex.y)
        {
            
        }
    }

    int2 GetPlayerIndex()
    {
        return new int2(Mathf.RoundToInt(player.transform.position.x/worldSettings.chunkSize.x), Mathf.RoundToInt(player.transform.position.z/worldSettings.chunkSize.z));
    }
    
    List<int2> GetChunksAroundPlayer()
    {
        List<int2> indices = new List<int2>();
        
        for(int x = -drawDistanceInChunks; x <= drawDistanceInChunks; x++)
        {
            for(int z = -drawDistanceInChunks; z <= drawDistanceInChunks; z++)
            {
                indices.Add(currentPlayerIndex + new int2(x,z));
            }
        }

        return indices.Where(pos => chunkData.ContainsKey(pos) == false).OrderBy(pos => math.distance(pos,currentPlayerIndex)).ToList();
    }
    
    
}


