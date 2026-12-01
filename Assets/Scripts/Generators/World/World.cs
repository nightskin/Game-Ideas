using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Unity.Mathematics;


public class World : MonoBehaviour
{
    [Header("General Settings")]
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] Transform player;
    [SerializeField] int drawDistanceInChunks = 5;


    int3 prevPlayerIndex = int3.zero;
    int3 currentPlayerIndex = int3.zero;

    Dictionary<int3,float[]> chunkData = new Dictionary<int3,float[]>();
    Dictionary<int3,Mesh> chunkMeshes = new Dictionary<int3,Mesh>();
    Dictionary<int3,Chunk> renderChunks = new Dictionary<int3, Chunk>();
    
    [Space]
    [Header("SETTINGS")]
    [SerializeField] WorldSettings worldSettings;
    [SerializeField] MeshSettings meshSettings;

    void Start()
    {
        if (worldSettings.seed == string.Empty)
        {
            worldSettings.seed = DateTime.Now.ToString();
        }

        //Create Initial Chunks
        List<int3> chunksToBeMade = GetChunksAroundPlayer();

        foreach(int3 index in chunksToBeMade)
        {
            var newChunk = Instantiate(chunkPrefab,Vector3.zero, Quaternion.identity, transform).GetComponent<Chunk>();
            newChunk.name = index.ToString();
            renderChunks.Add(index,newChunk);
            if(!chunkData.ContainsKey(index)) chunkData.Add(index, Game.get.noise.GetWorldData(index, worldSettings));
            if(!chunkMeshes.ContainsKey(index)) chunkMeshes.Add(index, Game.get.noise.MakeMesh(chunkData[index],meshSettings,index, worldSettings.chunkSize));
            newChunk.Draw(chunkMeshes[index]);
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
        
        if(currentPlayerIndex.x != prevPlayerIndex.x || currentPlayerIndex.y != prevPlayerIndex.y || currentPlayerIndex.z != prevPlayerIndex.z)
        {
            MoveWorld();
        }
    }

    int3 GetPlayerIndex()
    {
        return new int3(Mathf.RoundToInt(player.transform.position.x/worldSettings.chunkSize.x), Mathf.RoundToInt(player.transform.position.y/worldSettings.chunkSize.y), Mathf.RoundToInt(player.transform.position.z/worldSettings.chunkSize.z));
    }
    
    List<int3> GetChunksAroundPlayer()
    {
        List<int3> indices = new List<int3>();
        
        for(int x = -drawDistanceInChunks; x <= drawDistanceInChunks; x++)
        {
            for(int y = -drawDistanceInChunks; y <= drawDistanceInChunks; y++)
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
            if(!chunkData.ContainsKey(newPosition)) chunkData.Add(newPosition, Game.get.noise.GetWorldData(newPosition,worldSettings));
            if(!chunkMeshes.ContainsKey(newPosition)) chunkMeshes.Add(newPosition, Game.get.noise.MakeMesh(chunkData[newPosition], meshSettings,newPosition,worldSettings.chunkSize));
            renderChunks[index].name = newPosition.ToString();
            renderChunks[index].Draw(chunkMeshes[newPosition]);
        }
    }
}