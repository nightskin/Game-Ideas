using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Unity.Mathematics;


public class World : MonoBehaviour
{
    [Header("GENERAL")]
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] Transform player;
    [SerializeField] int drawDistanceInChunks = 20;


    int3 prevPlayerIndex = int3.zero;
    int3 currentPlayerIndex = int3.zero;

    [NonSerialized] public Dictionary<int3,ChunkData> chunkData = new Dictionary<int3, ChunkData>();
    [NonSerialized] public Dictionary<int3,Chunk> renderChunks = new Dictionary<int3, Chunk>();
    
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

        //Create Initial Chunks
        List<int3> chunksToBeMade = GetChunksAroundPlayer();

        foreach(int3 index in chunksToBeMade)
        {
            AddChunk(index);
        }

        //Place Player
        if(!player) player = GameObject.Find("Player").transform;
        Ray ray = new Ray(new Vector3(0,worldSettings.maxHeight,0), Vector3.down);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            player.position = hit.point;
        }
    }

    void OnValidate()
    {
        if(renderChunks.Count > 0)
        {
            foreach(int3 index in renderChunks.Keys)
            {
                renderChunks[index].world = this;
                renderChunks[index].Draw(chunkData[index]);
            }
        }
    }

    void FixedUpdate()
    {
        prevPlayerIndex = currentPlayerIndex;
        currentPlayerIndex = GetPlayerIndex();
        
        if(currentPlayerIndex.x != prevPlayerIndex.x || currentPlayerIndex.z != prevPlayerIndex.z)
        {
            StartCoroutine(UpdateWorld());
        }
    }

    int3 GetPlayerIndex()
    {
        return new int3(Mathf.RoundToInt(player.transform.position.x/worldSettings.chunkSize.x), 0, Mathf.RoundToInt(player.transform.position.z/worldSettings.chunkSize.z));
    }
    
    List<int3> GetChunksAroundPlayer()
    {
        List<int3> indices = new List<int3>();
        
        for(int x = -drawDistanceInChunks; x <= drawDistanceInChunks; x++)
        {
            for(int z = -drawDistanceInChunks; z <= drawDistanceInChunks; z++)
            {
                indices.Add(currentPlayerIndex + new int3(x,0,z));
            }
        }

        return indices.Where(pos => renderChunks.ContainsKey(pos) == false && math.distance(pos, currentPlayerIndex) <= drawDistanceInChunks).OrderBy(pos => math.distance(pos,currentPlayerIndex)).ToList();
    }
    
    List<int3> GetChunksTooFarAway()
    {
        List<int3> indices = renderChunks.Keys.ToList();
        return indices.Where(pos => math.distance(currentPlayerIndex, pos) > drawDistanceInChunks).ToList();
    }

    void AddChunk(int3 index)
    {
        var newChunk = Instantiate(chunkPrefab,Vector3.zero, Quaternion.identity, transform).GetComponent<Chunk>();
        newChunk.transform.position = new Vector3(index.x * (worldSettings.chunkSize.x-1), 0, index.z * (worldSettings.chunkSize.z-1));
        newChunk.name = index.ToString();
        newChunk.worldIndex = index;
        newChunk.world = this;

        renderChunks.TryAdd(index,newChunk);
        chunkData.TryAdd(index, Game.noise.GetTerrainData(index,worldSettings));
        newChunk.Draw(chunkData[index]);
    }
    
    void ReLoadChunk(int3 oldIndex, int3 newIndex)
    {
        if(renderChunks.ContainsKey(oldIndex))
        {
            renderChunks[oldIndex].name = newIndex.ToString();
            renderChunks[oldIndex].worldIndex = newIndex;
            renderChunks[oldIndex].transform.position = new Vector3(newIndex.x * (worldSettings.chunkSize.x-1), 0, newIndex.z * (worldSettings.chunkSize.z-1));
            chunkData.TryAdd(newIndex, Game.noise.GetTerrainData(newIndex,worldSettings));
            renderChunks[oldIndex].Draw(chunkData[newIndex]);

            renderChunks.TryAdd(newIndex, renderChunks[oldIndex]);
            renderChunks.Remove(oldIndex);
        }
    }
    
    IEnumerator UpdateWorld()
    {
        List<int3> chunksToAdd = GetChunksAroundPlayer();
        List<int3> chunksToReplace = GetChunksTooFarAway();

        for(int i = 0; i < chunksToReplace.Count; i++)
        {
            ReLoadChunk(chunksToReplace[i], chunksToAdd[i]);
            yield return null;
        }
    }
}


