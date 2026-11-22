using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Jobs;
using Unity.Mathematics;
using System.IO.Compression;

public class WorldGenerator : MonoBehaviour
{
    [Header("General Settings")]
    public ArtStyle style = ArtStyle.CHUNKY;
    [SerializeField] GameObject chunkPrefab;
    public Material chunkMaterial;
    public Transform player;
    public string seed = string.Empty;
    [Min(8)]public Vector3Int chunkSize = new Vector3Int(32,32,32);
    public float isoLevel = 0.5f;
    
    [Space]
    [Header("TERRAIN SETTINGS")]
    public NoiseType noiseType;
    public FractalType fractalType;
    [Range(0,1)] public float groundLevel = 0.1f;
    public float maxHeight = 100;
    public int octaves = 5;
    public float frequency = 0.01f;
    public float amplitude = 50;
    public float caveNoiseScale = 1;
    [Min(1)] public Vector3Int startNumberOfChunks = new Vector3Int(8,8,8);
    [Min(1)] public int DrawDistanceInChunks = 8;
    [SerializeField] Vector3Int prevPlayerIndex;
    [SerializeField] Vector3Int currentPlayerIndex;
    Dictionary<Vector3Int,WorldChunk> allChunks = new Dictionary<Vector3Int,WorldChunk>();

    void Start()
    {
        Init();
        PlacePlayer();
    }

    void OnValidate()
    {
        for(int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<WorldChunk>().Generate();
        }
    }

    void Update()
    {
        prevPlayerIndex = currentPlayerIndex;
        currentPlayerIndex = GetPlayerIndex();
        
        if(currentPlayerIndex != prevPlayerIndex)
        {
            for(int x = -DrawDistanceInChunks; x <= DrawDistanceInChunks; x++)
            {
                for(int y = -DrawDistanceInChunks; y <= DrawDistanceInChunks; y++)
                {
                    for(int z = -DrawDistanceInChunks; z <= DrawDistanceInChunks; z++)
                    {
                        AddChunk(currentPlayerIndex + new Vector3Int(x,y,z));
                    }
                }
            }
        }


    }

    void Init()
    {
        if (seed == string.Empty)
        {
            seed = System.DateTime.Now.ToString();
        }

        for(int x = 0; x < startNumberOfChunks.x; x++)
        {
            for(int y = 0; y <= startNumberOfChunks.y; y++)
            {
                for(int z = 0; z < startNumberOfChunks.z; z++)
                {
                    GameObject chunkObject = Instantiate(chunkPrefab, Vector3.zero,Quaternion.identity, transform);
                    WorldChunk chunk = chunkObject.transform.GetComponent<WorldChunk>();
                    chunk.index = new Vector3Int(x,y,z);
                    chunk.name = chunk.index.ToString();
                    chunk.generator = this;
                    if(chunkMaterial) chunk.renderer.material = chunkMaterial;
                    chunk.Generate();
                    allChunks.Add(chunk.index, chunk);
                }
            }
        }
    }

    void AddChunk(Vector3Int indexPosition)
    {
        if(allChunks.ContainsKey(indexPosition)) return;

        GameObject chunkObject = Instantiate(chunkPrefab,Vector3.zero, Quaternion.identity, transform);
        WorldChunk chunk = chunkObject.transform.GetComponent<WorldChunk>();
        chunk.index = indexPosition;
        chunk.name = chunk.index.ToString();
        chunk.generator = this;
        if(chunkMaterial) chunk.renderer.material = chunkMaterial;
        chunk.Generate();
        allChunks.Add(indexPosition,chunk);
    }

    void PlacePlayer()
    {
        //Place Player
        if(!player) player = GameObject.Find("Player").transform;
        
        Ray ray = new Ray(new Vector3(chunkSize.x/2,chunkSize.y,chunkSize.z/2), Vector3.down);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            player.position = hit.point;
        }
    }

    Vector3Int GetPlayerIndex()
    {
        return new Vector3Int(Mathf.RoundToInt(player.transform.position.x/chunkSize.x), Mathf.RoundToInt(player.transform.position.y/chunkSize.y), Mathf.RoundToInt(player.transform.position.z/chunkSize.z));
    }

    
    
    
}