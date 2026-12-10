using UnityEngine;

public static class VoxelHelper
{
    public static int IndexFromCoordinate(Vector3Int index, Vector3Int chunkSize)
    {
        return (index.z * chunkSize.x * chunkSize.y) + (index.y * chunkSize.x) + index.x;
    }

    public static Vector3Int CoordinateFromIndex(int index, Vector3Int chunkSize)
    {
        int z = index / (chunkSize.x * chunkSize.y);
        index -= z * chunkSize.x * chunkSize.y;
        int y = index / chunkSize.x;
        int x = index % chunkSize.x;
        return new Vector3Int(x,y,z);
    }
    
    public static Vector2[] GetUVs(Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 s1 = b - a;
        Vector3 s2 = c - a;
        Vector3 norm = Vector3.Cross(s1, s2).normalized; // the normal

        norm.x = Mathf.Abs(norm.x);
        norm.y = Mathf.Abs(norm.y);
        norm.z = Mathf.Abs(norm.z);

        Vector2[] uvs = new Vector2[3];
        if (norm.x >= norm.z && norm.x >= norm.y) // x plane
        {
            uvs[0] = new Vector2(a.z, a.y);
            uvs[1] = new Vector2(b.z, b.y);
            uvs[2] = new Vector2(c.z, c.y);
        }
        else if (norm.z >= norm.x && norm.z >= norm.y) // z plane
        {
            uvs[0] = new Vector2(a.x, a.y);
            uvs[1] = new Vector2(b.x, b.y);
            uvs[2] = new Vector2(c.x, c.y);
        }
        else if (norm.y >= norm.x && norm.y >= norm.z) // y plane
        {
            uvs[0] = new Vector2(a.x, a.z);
            uvs[1] = new Vector2(b.x, b.z);
            uvs[2] = new Vector2(c.x, c.z);
        }

        return uvs;
    }

    

}