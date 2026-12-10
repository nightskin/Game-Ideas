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
    [SerializeField] int drawDistanceInChunks = 5;


    Vector2Int prevPlayerIndex = Vector2Int.zero;
    Vector2Int currentPlayerIndex = Vector2Int.zero;

    [NonSerialized] public Dictionary<Vector2Int,ChunkData> chunkData = new Dictionary<Vector2Int, ChunkData>();
    [NonSerialized] public Dictionary<Vector2Int,Chunk> renderChunks = new Dictionary<Vector2Int, Chunk>();
    
    [Space]
    [Header("SETTINGS")]
    [SerializeField] public WorldSettings settings;
    [SerializeField] public  MeshSettings meshSettings;

    void Start()
    {
        if (settings.seed == string.Empty)
        {
            settings.seed = DateTime.Now.ToString();
        }

        int initAmount = (drawDistanceInChunks * 2 + 1) * (drawDistanceInChunks * 2 + 1) * (drawDistanceInChunks * 2 + 1);
        

        //Create Initial Chunks
        List<Vector2Int> chunksToBeMade = GetChunksAroundPlayer();

        foreach(Vector2Int index in chunksToBeMade)
        {
            AddChunk(index);
        }

        //Place Player
        if(!player) player = GameObject.Find("Player").transform;
        Ray ray = new Ray(new Vector3(0,settings.maxHeight,0), Vector3.down);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            player.position = hit.point;
        }
    }

    void OnValidate()
    {
        if(renderChunks.Count > 0)
        {
            foreach(int2 index in renderChunks.Keys)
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
        
        if(currentPlayerIndex.x != prevPlayerIndex.x || currentPlayerIndex.y != prevPlayerIndex.y)
        {
            StartCoroutine(UpdateWorld());
        }
    }

    int2 GetPlayerIndex()
    {
        return new int2(Mathf.RoundToInt(player.transform.position.x/settings.chunkSize.x), Mathf.RoundToInt(player.transform.position.z/settings.chunkSize.z));
    }
    
    List<Vector2Int> GetChunksAroundPlayer()
    {
        List<Vector2Int> indices = new List<Vector2Int>();
        
        for(int x = -drawDistanceInChunks; x <= drawDistanceInChunks; x++)
        {
            for(int z = -drawDistanceInChunks; z <= drawDistanceInChunks; z++)
            {
                indices.Add(currentPlayerIndex + new Vector2Int(x,z));
            }
        }

        return indices.Where(pos => renderChunks.ContainsKey(pos) == false && Vector2Int.Distance(pos, currentPlayerIndex) <= drawDistanceInChunks).OrderBy(pos => Vector2Int.Distance(pos,currentPlayerIndex)).ToList();
    }
    
    List<Vector2Int> GetChunksTooFarAway()
    {
        List<Vector2Int> indices = renderChunks.Keys.ToList();
        return indices.Where(pos => Vector2Int.Distance(currentPlayerIndex, pos) > drawDistanceInChunks).ToList();
    }

    void AddChunk(Vector2Int index)
    {
        var newChunk = Instantiate(chunkPrefab,Vector3.zero, Quaternion.identity, transform).GetComponent<Chunk>();
        newChunk.transform.position = new Vector3(index.x * (settings.chunkSize.x-1), 0, index.y * (settings.chunkSize.z-1));
        newChunk.name = index.ToString();
        newChunk.worldIndex = index;
        newChunk.world = this;

        renderChunks.TryAdd(index,newChunk);
        chunkData.TryAdd(index, Game.noise.GetTerrainData(new int3(index.x, 0, index.y),settings));
        newChunk.Draw(chunkData[index]);
    }
    
    void ReLoadChunk(Vector2Int oldIndex, Vector2Int newIndex)
    {
        if(renderChunks.ContainsKey(oldIndex))
        {
            renderChunks[oldIndex].name = newIndex.ToString();
            renderChunks[oldIndex].worldIndex = newIndex;
            renderChunks[oldIndex].transform.position = new Vector3(newIndex.x * (settings.chunkSize.x-1), 0, newIndex.y * (settings.chunkSize.z-1));
            chunkData.TryAdd(newIndex, Game.noise.GetTerrainData(new int3(newIndex.x, 0, newIndex.y),settings));
            renderChunks[oldIndex].Draw(chunkData[newIndex]);

            renderChunks.TryAdd(newIndex, renderChunks[oldIndex]);
            renderChunks.Remove(oldIndex);
        }
    }
    
    IEnumerator UpdateWorld()
    {
        List<Vector2Int> chunksToAdd = GetChunksAroundPlayer();
        List<Vector2Int> chunksToReplace = GetChunksTooFarAway();

        for(int i = 0; i < chunksToReplace.Count; i++)
        {
            ReLoadChunk(chunksToReplace[i], chunksToAdd[i]);
            yield return null;
        }
    }
}


